namespace ApiWatch.Domain.Entities
{
   public class MonitorExecution
    {
        public const int ErrorMessageMaxLength = 1000;
        public Guid Id { get; set; }
        public Guid MonitorId { get; set; }
        public DateTimeOffset StartedAt { get; set; }
        public int DurationMs {  get; set; }
        public int? StatusCode { get; set; }
        public bool IsSuccess {  get; set; }
        public string? ErrorMessage {  get; set; }

    }
}
