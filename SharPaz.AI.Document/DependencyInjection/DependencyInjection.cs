using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Document.Abstractions;
using SharPaz.AI.Document.Configurations;
using SharPaz.AI.Document.Registries;
using SharPaz.AI.Document.Services;
using SharPaz.AI.Document.Providers;

namespace SharPaz.AI.Document.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAIDocument(this IServiceCollection services)
        {
            services.AddSingleton<PaddleOcrRegistry>();

            services.AddKeyedScoped<IOcrProvider, PaddleOcrProvider>(AIDocumentApiType.LocalPaddleOCR.ServiceKey);

            services.AddScoped<IOcrService, ImageOcrService>();
            services.AddScoped<IOcrService, PdfOcrService>();
            services.AddScoped<IOcrService, ExcelOcrService>();

            services.AddScoped<IDocumentProcessorClient, DocumentProcessorClient>();

            return services;
        }
    }
}