using FlexTime.Domain.Entities;

namespace FlexTime.Domain.Repositories
{
    public interface IWorkRecordRepository
    {
        Task<IEnumerable<WorkRecord>> GetAllAsync();
        Task<WorkRecord?> GetByIdAsync(Guid id);
        Task AddAsync(WorkRecord entity);
        Task UpdateAsync(WorkRecord entity);
        Task DeleteAsync(Guid id);
    }
}
