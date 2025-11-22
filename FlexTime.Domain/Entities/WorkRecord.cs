using FlexTime.Domain.Enums;

namespace FlexTime.Domain.Entities
{
    public class WorkRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public WorkRecordMode Mode { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
