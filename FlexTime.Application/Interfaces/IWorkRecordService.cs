using FlexTime.Application.DTOs;

namespace FlexTime.Application.Interfaces
{
    public interface IWorkRecordService
    {
        Task<IEnumerable<WorkRecordDto>> GetAllAsync();
        Task<WorkRecordDto?> GetByIdAsync(Guid id);
        Task<WorkRecordDto> CreateAsync(WorkRecordDto dto);
        Task UpdateAsync(WorkRecordDto dto);
        Task DeleteAsync(Guid id);
    }
}
