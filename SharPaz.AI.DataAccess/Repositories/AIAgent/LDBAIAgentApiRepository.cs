using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Abstractions.Services;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.DataAccess.Repositories.AIAgent
{
    public class LDBAIAgentApiRepository : LocalLiteDBDataAccess<AIAgentApiEntity>, IAIAgentApiRepository
    {
        
    }
}