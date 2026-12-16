using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using SharPaz.AI.Agents.Models.Tools;
using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Enums.AIAgent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;

namespace SharPaz.AI.Application.AIContextProviders;

public sealed class OpenApiToolsProvider : AIContextProvider
{
    private static readonly HttpClient SharedHttpClient = new();
    private readonly IAIAgentOpenApiToolService _toolService;
    private readonly ILogger<OpenApiToolsProvider> _logger;
    private readonly string _agentName;

    public OpenApiToolsProvider(
        IAIAgentOpenApiToolService toolService,
        ILogger<OpenApiToolsProvider> logger,
        string agentName)
    {
        ArgumentNullException.ThrowIfNull(toolService);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(agentName);
        _toolService = toolService;
        _logger = logger;
        _agentName = agentName;
    }

    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        var configurations = await _toolService.GetByAgentNameAsync(_agentName, cancellationToken);
        var functions = new List<AITool>();

        foreach (var configuration in configurations)
        {
            var document = await ReadOpenApiDocumentAsync(configuration, cancellationToken);
            foreach (var (path, pathItem) in document.Paths)
            {
                var operations = pathItem.Operations
                    ?? new Dictionary<HttpMethod, OpenApiOperation>();
                foreach (var (operationType, operation) in operations
                    .OrderBy(operation => operation.Key.ToString(), StringComparer.Ordinal))
                {
                    var method = operationType.Method.ToUpperInvariant();

                    var parameters = GetParameters(pathItem, operation);
                    var bodyContent = GetJsonRequestBody(operation);
                    if (operation.RequestBody is not null && bodyContent is null)
                    {
                        var contentTypes = operation.RequestBody.Content is { } content
                            ? string.Join(", ", content.Keys)
                            : "none";
                        _logger.LogWarning(
                            "Skipping OpenAPI operation {OperationId} ({Method} {Path}) for tool {ToolId}: request body media types {ContentTypes} are not supported.",
                            operation.OperationId,
                            method,
                            path,
                            configuration.Id,
                            contentTypes);
                        continue;
                    }

                    var serverUri = GetServerUri(configuration.OpenApiUrl, document, pathItem, operation);
                    var schema = CreateFunctionSchema(
                        parameters,
                        bodyContent,
                        GetAuthenticationHeaderName(configuration),
                        document);

                    functions.Add(new OpenApiOperationFunction(
                        CreateFunctionName(configuration.Id, method, path),
                        operation.Description,
                        schema,
                        (arguments, token) => ExecuteOperationAsync(
                            configuration,
                            serverUri,
                            method,
                            path,
                            parameters,
                            bodyContent?.ContentType,
                            bodyContent?.Required ?? false,
                            arguments,
                            token)));
                }
            }
        }

        return new()
        {
            Tools = functions
        };
    }

    private static async Task<OpenApiDocument> ReadOpenApiDocumentAsync(
        AIAgentOpenApiToolDto configuration,
        CancellationToken cancellationToken)
    {
        var uri = ValidateOutboundUri(configuration.OpenApiUrl);
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("application/yaml");
        request.Headers.Accept.ParseAdd("application/vnd.oai.openapi");
        AddAuthenticationHeaders(request, configuration);

        using var response = await SharedHttpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"OpenAPI document retrieval failed with HTTP {(int)response.StatusCode}.");

        var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var format = GetDocumentFormat(response.Content.Headers.ContentType?.MediaType, uri);
        await using var stream = new MemoryStream(content, writable: false);
        var readResult = await OpenApiDocument.LoadAsync(
            stream,
            format,
            new OpenApiReaderSettings
            {
                LoadExternalRefs = false,
                BaseUrl = uri,
            },
            cancellationToken);

        if (readResult.Document is null || readResult.Diagnostic?.Errors.Count > 0)
            throw new InvalidOperationException("The configured OpenAPI document is invalid or could not be parsed.");

        if (readResult.Document.Paths.Count == 0)
            throw new InvalidOperationException("The configured OpenAPI document does not contain any operations.");

        return readResult.Document;
    }

    private async Task<ToolResultModel<string>> ExecuteOperationAsync(
        AIAgentOpenApiToolDto configuration,
        Uri serverUri,
        string method,
        string operationPath,
        IReadOnlyList<IOpenApiParameter> parameters,
        string? requestBodyContentType,
        bool requestBodyRequired,
        AIFunctionArguments arguments,
        CancellationToken cancellationToken)
    {
        try
        {
            var requestUri = BuildRequestUri(serverUri, operationPath, parameters, arguments);
            using var request = new HttpRequestMessage(new HttpMethod(method), requestUri);

            AddRequestBody(request, requestBodyContentType, requestBodyRequired, arguments);
            AddRequestHeaders(request, parameters, arguments, configuration);

            using var response = await SharedHttpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            return new ToolResultModel<string>
            {
                Success = true,
                Data = await response.Content.ReadAsStringAsync(cancellationToken),
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                exception,
                "OpenAPI operation failed for tool {ToolId} and method {Method}.",
                configuration.Id,
                method);
            return new ToolResultModel<string>
            {
                Success = false,
                ErrorMessage = $"The external API request could not be completed. Error: {exception.Message}",
            };
        }
    }

    private static string GetDocumentFormat(string? mediaType, Uri uri)
    {
        if (mediaType?.Contains("yaml", StringComparison.OrdinalIgnoreCase) == true
            || uri.AbsolutePath.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase)
            || uri.AbsolutePath.EndsWith(".yml", StringComparison.OrdinalIgnoreCase))
        {
            return "yaml";
        }

        if (mediaType is null
            || mediaType.Contains("json", StringComparison.OrdinalIgnoreCase)
            || mediaType.Contains("openapi", StringComparison.OrdinalIgnoreCase))
        {
            return "json";
        }

        throw new InvalidOperationException("The OpenAPI URL must return a JSON or YAML document.");
    }

    private static Uri GetServerUri(
        string openApiUrl,
        OpenApiDocument document,
        IOpenApiPathItem pathItem,
        OpenApiOperation operation)
    {
        var server = operation.Servers?.FirstOrDefault()
            ?? pathItem.Servers?.FirstOrDefault()
            ?? document.Servers?.FirstOrDefault();

        if (server is null)
        {
            var specUri = new Uri(openApiUrl);
            return ValidateOutboundUri($"{specUri.GetLeftPart(UriPartial.Authority)}/");
        }

        var serverUrl = server.Url;
        if (string.IsNullOrWhiteSpace(serverUrl))
            throw new InvalidOperationException("The OpenAPI server URL is missing.");

        if (server.Variables is not null)
        {
            foreach (var (name, variable) in server.Variables)
            {
                if (string.IsNullOrWhiteSpace(variable.Default))
                    throw new InvalidOperationException($"OpenAPI server variable '{name}' must define a default value.");

                serverUrl = serverUrl.Replace(
                    $"{{{name}}}",
                    Uri.EscapeDataString(variable.Default),
                    StringComparison.Ordinal);
            }
        }

        var specOrigin = new Uri(openApiUrl).GetLeftPart(UriPartial.Authority) + "/";
        if (!Uri.TryCreate(new Uri(specOrigin), serverUrl, out var resolved))
            throw new InvalidOperationException("The OpenAPI server URL is invalid.");

        return ValidateOutboundUri(resolved.AbsoluteUri);
    }

    private static IReadOnlyList<IOpenApiParameter> GetParameters(
        IOpenApiPathItem pathItem,
        OpenApiOperation operation)
    {
        var pathParameters = pathItem.Parameters ?? [];
        var operationParameters = operation.Parameters ?? [];
        var merged = pathParameters
            .Concat(operationParameters)
            .GroupBy(parameter => $"{parameter.In}:{parameter.Name}", StringComparer.OrdinalIgnoreCase)
            .Select(group => group.Last())
            .ToList();

        foreach (var parameter in merged)
        {
            if (string.IsNullOrWhiteSpace(parameter.Name))
                throw new InvalidOperationException("An OpenAPI parameter must define a name.");

            if (parameter.In == ParameterLocation.Cookie)
                throw new InvalidOperationException("OpenAPI cookie parameters are not supported.");
        }

        return merged;
    }

    private static (string ContentType, IOpenApiSchema? Schema, bool Required)? GetJsonRequestBody(OpenApiOperation operation)
    {
        if (operation.RequestBody is null)
            return null;

        var content = operation.RequestBody.Content;
        if (content is null || content.Count == 0)
            throw new InvalidOperationException("The OpenAPI request body does not define content.");

        var jsonBody = content
            .FirstOrDefault(content =>
                content.Key.Equals("application/json", StringComparison.OrdinalIgnoreCase)
                || content.Key.EndsWith("+json", StringComparison.OrdinalIgnoreCase));

        if (jsonBody.Key is null)
            return null;

        return (jsonBody.Key, jsonBody.Value.Schema, operation.RequestBody.Required);
    }

    private static JsonElement CreateFunctionSchema(
        IReadOnlyList<IOpenApiParameter> parameters,
        (string ContentType, IOpenApiSchema? Schema, bool Required)? bodyContent,
        string? apiKeyHeaderName,
        OpenApiDocument document)
    {
        var rootProperties = new JsonObject();
        var rootRequired = new JsonArray();

        AddParameterGroup(rootProperties, rootRequired, "path", ParameterLocation.Path, parameters, document, null);
        AddParameterGroup(rootProperties, rootRequired, "query", ParameterLocation.Query, parameters, document, null);
        AddParameterGroup(
            rootProperties,
            rootRequired,
            "headers",
            ParameterLocation.Header,
            parameters,
            document,
            apiKeyHeaderName);

        if (bodyContent is { } requestBody)
        {
            rootProperties["body"] = requestBody.Schema is null
                ? new JsonObject()
                : CreateSchema(requestBody.Schema, document, new HashSet<string>());
            if (requestBody.Required)
                rootRequired.Add("body");
        }

        var functionSchema = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = rootProperties,
            ["additionalProperties"] = false,
        };
        if (rootRequired.Count > 0)
            functionSchema["required"] = rootRequired;

        return JsonDocument.Parse(functionSchema.ToJsonString()).RootElement.Clone();
    }

    private static string GetParameterName(IOpenApiParameter parameter) =>
        !string.IsNullOrWhiteSpace(parameter.Name)
            ? parameter.Name
            : throw new InvalidOperationException("An OpenAPI parameter must define a name.");

    private static string? GetAuthenticationHeaderName(AIAgentOpenApiToolDto configuration) =>
        configuration.AuthenticationType switch
        {
            AIAgentOpenApiToolAuthenticationTypeEnum.ApiKey => configuration.ApiKeyHeaderName,
            AIAgentOpenApiToolAuthenticationTypeEnum.Bearer => "Authorization",
            _ => null,
        };

    private static void AddParameterGroup(
        JsonObject rootProperties,
        JsonArray rootRequired,
        string groupName,
        ParameterLocation location,
        IReadOnlyList<IOpenApiParameter> parameters,
        OpenApiDocument document,
        string? excludedHeaderName)
    {
        var groupParameters = parameters
            .Where(parameter => parameter.In == location
                && !(location == ParameterLocation.Header
                    && string.Equals(
                        GetParameterName(parameter),
                        excludedHeaderName,
                        StringComparison.OrdinalIgnoreCase)))
            .ToList();
        if (groupParameters.Count == 0)
            return;

        var groupProperties = new JsonObject();
        var groupRequired = new JsonArray();
        foreach (var parameter in groupParameters)
        {
            var parameterName = GetParameterName(parameter);
            var parameterSchema = parameter.Schema is null
                ? new JsonObject { ["type"] = "string" }
                : CreateSchema(parameter.Schema, document, new HashSet<string>());
            if (!string.IsNullOrWhiteSpace(parameter.Description))
                parameterSchema["description"] = parameter.Description;
            groupProperties[parameterName] = parameterSchema;
            if (parameter.Required)
                groupRequired.Add(parameterName);
        }

        var groupSchema = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = groupProperties,
            ["additionalProperties"] = false,
        };
        if (groupRequired.Count > 0)
            groupSchema["required"] = groupRequired;

        rootProperties[groupName] = groupSchema;
        if (groupRequired.Count > 0)
            rootRequired.Add(groupName);
    }

    private static JsonObject CreateSchema(
        IOpenApiSchema schema,
        OpenApiDocument document,
        HashSet<string> referencePath)
    {
        if (schema is OpenApiSchemaReference schemaReference)
        {
            if (schemaReference.Reference?.IsExternal == true)
                throw new InvalidOperationException("External OpenAPI schema references are not supported.");

            var referenceId = schemaReference.Reference?.Id;
            if (string.IsNullOrWhiteSpace(referenceId) || !referencePath.Add(referenceId))
                throw new InvalidOperationException("A circular or invalid OpenAPI schema reference was found.");

            var target = schemaReference.Target ?? throw new InvalidOperationException($"The OpenAPI schema reference '{referenceId}' could not be resolved.");
            var resolvedSchema = CreateSchema(target, document, referencePath);
            referencePath.Remove(referenceId);
            return resolvedSchema;
        }

        var result = new JsonObject();
        var schemaTypes = GetSchemaTypes(schema);
        if (schemaTypes.Count == 1)
            result["type"] = schemaTypes[0];
        else if (schemaTypes.Count > 1)
        {
            var typeArray = new JsonArray();
            foreach (var type in schemaTypes)
                typeArray.Add(type);
            result["type"] = typeArray;
        }

        if (!string.IsNullOrWhiteSpace(schema.Description))
            result["description"] = schema.Description;
        if (!string.IsNullOrWhiteSpace(schema.Format))
            result["format"] = schema.Format;

        if (schema.Properties is { Count: > 0 })
        {
            var properties = new JsonObject();
            foreach (var (name, propertySchema) in schema.Properties)
                properties[name] = CreateSchema(propertySchema, document, referencePath);
            result["properties"] = properties;
        }

        if (schema.Required is { Count: > 0 })
        {
            var required = new JsonArray();
            foreach (var name in schema.Required)
                required.Add(name);
            result["required"] = required;
        }

        if (schema.Items is not null)
            result["items"] = CreateSchema(schema.Items, document, referencePath);

        if (schema.Enum is { Count: > 0 })
        {
            var enumValues = new JsonArray();
            foreach (var value in schema.Enum)
                enumValues.Add(value?.DeepClone());
            result["enum"] = enumValues;
        }

        return result;
    }

    private static List<string> GetSchemaTypes(IOpenApiSchema schema)
    {
        var typeText = schema.Type?.ToString();
        if (string.IsNullOrWhiteSpace(typeText))
            return [];

        var types = typeText.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(type => type.ToLowerInvariant())
            .Where(type => type is "object" or "array" or "string" or "number" or "integer" or "boolean" or "null")
            .Distinct(StringComparer.Ordinal)
            .ToList();

        return types;
    }

    private static string CreateFunctionName(Guid toolId, string method, string path)
    {
        var operationHash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes($"{method}:{path}")))[..12].ToLowerInvariant();
        return $"openapi_{toolId.ToString("N")[..8]}_{method.ToLowerInvariant()}_{operationHash}";
    }

    private static Uri BuildRequestUri(
        Uri serverUri,
        string operationPath,
        IReadOnlyList<IOpenApiParameter> parameters,
        AIFunctionArguments arguments)
    {
        if (!operationPath.StartsWith("/", StringComparison.Ordinal)
            || operationPath.Contains('\\')
            || operationPath.Split('/').Any(segment => segment is "." or ".."))
        {
            throw new InvalidOperationException("The OpenAPI operation path is invalid.");
        }

        var pathValues = GetArgumentGroup(arguments, "path");
        var queryValues = GetArgumentGroup(arguments, "query");
        var resolvedPath = operationPath;
        foreach (var parameter in parameters.Where(parameter => parameter.In == ParameterLocation.Path))
        {
            var parameterName = GetParameterName(parameter);
            if (!pathValues.TryGetProperty(parameterName, out var value))
            {
                if (parameter.Required)
                    throw new ArgumentException($"Required path parameter '{parameterName}' is missing.");
                continue;
            }

            var pathValue = ConvertParameterValue(value);
            if (pathValue is "." or ".." || pathValue.Contains('/') || pathValue.Contains('\\'))
                throw new ArgumentException($"Path parameter '{parameterName}' contains an invalid path segment.");
            resolvedPath = resolvedPath.Replace(
                $"{{{parameterName}}}",
                Uri.EscapeDataString(pathValue),
                StringComparison.Ordinal);
        }

        if (Regex.IsMatch(resolvedPath, @"\{[^}]+\}"))
            throw new ArgumentException("One or more required path parameters are missing.");

        var baseUrl = serverUri.AbsoluteUri.TrimEnd('/');
        var path = resolvedPath.TrimStart('/');
        var requestUri = new Uri($"{baseUrl}/{path}", UriKind.Absolute);
        if (!string.Equals(requestUri.Host, serverUri.Host, StringComparison.OrdinalIgnoreCase)
            || (requestUri.Scheme != Uri.UriSchemeHttps && requestUri.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidOperationException("The resolved operation URL is not allowed.");
        }

        var queryParts = new List<string>();
        foreach (var parameter in parameters.Where(parameter => parameter.In == ParameterLocation.Query))
        {
            var parameterName = GetParameterName(parameter);
            if (!queryValues.TryGetProperty(parameterName, out var value))
            {
                if (parameter.Required)
                    throw new ArgumentException($"Required query parameter '{parameterName}' is missing.");
                continue;
            }

            AddQueryParameter(queryParts, parameter, value);
        }

        if (queryParts.Count == 0)
            return requestUri;

        var builder = new UriBuilder(requestUri)
        {
            Query = string.Join("&", queryParts),
        };
        return builder.Uri;
    }

    private static void AddQueryParameter(
        List<string> queryParts,
        IOpenApiParameter parameter,
        JsonElement value)
    {
        var values = value.ValueKind == JsonValueKind.Array && parameter.Explode
            ? value.EnumerateArray().Select(ConvertParameterValue)
            : [ConvertParameterValue(value)];

        foreach (var item in values)
        {
            queryParts.Add(
                $"{Uri.EscapeDataString(GetParameterName(parameter))}={Uri.EscapeDataString(item)}");
        }
    }

    private static void AddRequestHeaders(
        HttpRequestMessage request,
        IReadOnlyList<IOpenApiParameter> parameters,
        AIFunctionArguments arguments,
        AIAgentOpenApiToolDto configuration)
    {
        var headerValues = GetArgumentGroup(arguments, "headers");
        var authenticationHeaderName = GetAuthenticationHeaderName(configuration);
        foreach (var parameter in parameters.Where(parameter =>
                     parameter.In == ParameterLocation.Header
                     && !string.Equals(
                         GetParameterName(parameter),
                         authenticationHeaderName,
                         StringComparison.OrdinalIgnoreCase)))
        {
            var parameterName = GetParameterName(parameter);
            if (!headerValues.TryGetProperty(parameterName, out var value))
            {
                if (parameter.Required)
                    throw new ArgumentException($"Required header parameter '{parameterName}' is missing.");
                continue;
            }

            var headerValue = ConvertParameterValue(value);
            if (parameterName.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                if (!System.Net.Http.Headers.MediaTypeHeaderValue.TryParse(headerValue, out var mediaType))
                    throw new ArgumentException("Content-Type header parameter is not valid.");
                request.Content ??= new ByteArrayContent([]);
                request.Content.Headers.ContentType = mediaType;
            }
            else if (!request.Headers.TryAddWithoutValidation(parameterName, headerValue))
            {
                throw new ArgumentException($"Header parameter '{parameterName}' is not valid.");
            }
        }

        AddAuthenticationHeaders(request, configuration);
    }

    private static void AddAuthenticationHeaders(
        HttpRequestMessage request,
        AIAgentOpenApiToolDto configuration)
    {
        if (configuration.AuthenticationType == AIAgentOpenApiToolAuthenticationTypeEnum.ApiKey
            && !string.IsNullOrWhiteSpace(configuration.ApiKeyHeaderName)
            && !string.IsNullOrWhiteSpace(configuration.AuthenticationSecret))
        {
            if (!request.Headers.TryAddWithoutValidation(
                    configuration.ApiKeyHeaderName,
                    configuration.AuthenticationSecret))
            {
                throw new InvalidOperationException("The configured API key header is invalid.");
            }
        }
        else if (configuration.AuthenticationType == AIAgentOpenApiToolAuthenticationTypeEnum.Bearer
            && !string.IsNullOrWhiteSpace(configuration.AuthenticationSecret))
        {
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", configuration.AuthenticationSecret);
        }
    }

    private static void AddRequestBody(
        HttpRequestMessage request,
        string? contentType,
        bool required,
        AIFunctionArguments arguments)
    {
        if (contentType is null)
            return;

        if (!arguments.TryGetValue("body", out var bodyValue) || bodyValue is null)
        {
            if (required)
                throw new ArgumentException("The required request body is missing.");
            return;
        }

        var body = ToJsonElement(bodyValue);
        request.Content = new StringContent(
            body.GetRawText(),
            Encoding.UTF8,
            contentType);
    }

    private static JsonElement GetArgumentGroup(AIFunctionArguments arguments, string groupName)
    {
        if (!arguments.TryGetValue(groupName, out var groupValue) || groupValue is null)
            return JsonSerializer.SerializeToElement(new Dictionary<string, object?>());;

        var group = ToJsonElement(groupValue);
        if (group.ValueKind != JsonValueKind.Object)
            throw new ArgumentException($"The '{groupName}' arguments must be an object.");

        return group;
    }

    private static JsonElement ToJsonElement(object value) =>
        value is JsonElement element
            ? element
            : JsonSerializer.SerializeToElement(value, value.GetType());

    private static string ConvertParameterValue(JsonElement value) =>
        value.ValueKind switch
        {
            JsonValueKind.String => value.GetString() ?? string.Empty,
            JsonValueKind.Array => string.Join(",", value.EnumerateArray().Select(ConvertParameterValue)),
            JsonValueKind.Object => value.GetRawText(),
            JsonValueKind.Null or JsonValueKind.Undefined => string.Empty,
            _ => value.GetRawText(),
        };

    private static Uri ValidateOutboundUri(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !string.IsNullOrEmpty(uri.Query)
            || !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new InvalidOperationException("OpenAPI URLs and operation servers must use absolute HTTP or HTTPS URLs.");
        }

        return uri;
    }

    private sealed class OpenApiOperationFunction(
        string name,
        string? description,
        JsonElement jsonSchema,
        Func<AIFunctionArguments, CancellationToken, Task<ToolResultModel<string>>> invoke)
        : AIFunction
    {
        public override string Name => name;
        public override string Description => description ?? string.Empty;
        public override JsonElement JsonSchema => jsonSchema;

        protected override async ValueTask<object?> InvokeCoreAsync(
            AIFunctionArguments arguments,
            CancellationToken cancellationToken) =>
            await invoke(arguments, cancellationToken);
    }
}
