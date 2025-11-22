using FlexTime.Domain.Enums;

namespace FlexTime.Application.DTOs
{
    public class WorkRecordDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public WorkRecordMode Mode { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
