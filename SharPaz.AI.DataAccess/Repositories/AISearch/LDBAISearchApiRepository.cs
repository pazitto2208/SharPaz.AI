using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Entities.AISearch;

namespace SharPaz.AI.DataAccess.Repositories.AISearch;

public sealed class LDBAISearchApiRepository : LocalLiteDBDataAccess<AISearchApiEntity>, IAISearchApiRepository
{
    
}
