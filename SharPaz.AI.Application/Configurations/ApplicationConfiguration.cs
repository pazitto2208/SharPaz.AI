using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.Storage.Configurations;

namespace SharPaz.AI.Application.Configurations;

public class ApplicationConfiguration
{
    public required DatabasesConfiguration DatabasesConfiguration { get; set; }
    public required StoragesConfiguration StoragesConfiguration { get; set; }
}

public class DatabasesConfiguration
{
    public required DatabaseConfiguration ConversationDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AIAgentInstructionsDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AIAgentOpenApiToolDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AIAgentApiDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AIAgentConfigurationDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AISearchApiDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AISearchDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AISearchIndexingDatabaseConfiguration { get; set; }
    public required DatabaseConfiguration AIDocumentApiDatabaseConfiguration { get; set; }
}

public class StoragesConfiguration
{
    public required StorageConfiguration ConversationStorageConfiguration { get; set; }
}

public class StorageConfiguration
{
    public required string ContainerName { get; set; }
    public required StorageApiConfiguration ApiConfiguration { get; set; }
}