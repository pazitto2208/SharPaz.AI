namespace SharPaz.AI.Application.Dtos.AISearch
{
    public class AISearchResultDto<T>
    {
        public required double Score { get; set; }
        public required T Document { get; set; }
    }
}