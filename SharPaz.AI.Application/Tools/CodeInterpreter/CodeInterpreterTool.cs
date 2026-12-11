using SharPaz.AI.Agents.Models.Tools;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace SharPaz.AI.Application.Tools.CodeInterpreter
{
    public class CodeInterpreterTool
    {
        private static readonly string[] _defaultCsharpImports = ["System", "System.Collections.Generic", "System.Threading.Tasks", "System.Text"];
        private readonly ILogger<CodeInterpreterTool> _logger;

        public CodeInterpreterTool
        (
            ILogger<CodeInterpreterTool> logger
        )
        {
            _logger = logger;
        }

        [Description("MANDATORY: Invoke this tool for ANY math calculation, date/time logic, data parsing, or programming task. DO NOT calculate or estimate results mentally; execute C# code to get the exact result.")]
        public async Task<ToolResultModel<string>> ExecuteAsync(
            [Description("""
            Valid C# code (Roslyn script) to be executed. 
            Return the result either with an explicit 'return result;'; do NOT use Console.WriteLine, it is not captured.
            """)]
            string code
                )
        {
            _logger.LogInformation("Executing code: {code}", code);
            try
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(code);

                ScriptOptions scriptOptions = ScriptOptions.Default
                    .AddImports(_defaultCsharpImports);

                var result = await CSharpScript.RunAsync(
                    RemoveCodeFence(code),
                    scriptOptions
                );

                return new ToolResultModel<string>
                {
                    Success = true,
                    Data = FormatResult(result.ReturnValue)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing code: {code}", code);

                return new ToolResultModel<string>
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }


        private static string RemoveCodeFence(string code)
        {
            code = code.Trim();
            if (!code.StartsWith("```", StringComparison.Ordinal) ||
                !code.EndsWith("```", StringComparison.Ordinal))
            {
                return code;
            }

            var firstLineEnd = code.IndexOf('\n');
            if (firstLineEnd < 0)
            {
                return code;
            }

            var language = code[3..firstLineEnd].Trim();
            if (language.Length > 0 &&
                !language.Equals("csharp", StringComparison.OrdinalIgnoreCase) &&
                !language.Equals("cs", StringComparison.OrdinalIgnoreCase))
            {
                return code;
            }

            return code[(firstLineEnd + 1)..^3].Trim();
        }

        private static string FormatResult(object? result) =>
            result switch
            {
                null => string.Empty,
                string text => text,
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty,
                _ => JsonSerializer.Serialize(result, result.GetType())
            };
    }
}