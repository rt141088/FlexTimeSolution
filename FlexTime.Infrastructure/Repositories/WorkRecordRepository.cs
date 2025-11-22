using FlexTime.Domain.Entities;
using FlexTime.Domain.Repositories;
using FlexTime.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Infrastructure.Repositories
{
    public class WorkRecordRepository : IWorkRecordRepository
    {
        private readonly AppDbContext _context;

        public WorkRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkRecord>> GetAllAsync()
            => await _context.WorkRecords.AsNoTracking().ToListAsync();

        public async Task<WorkRecord?> GetByIdAsync(Guid id)
            => await _context.WorkRecords.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

        public async Task AddAsync(WorkRecord entity)
        {
            _context.WorkRecords.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(WorkRecord entity)
        {
            _context.WorkRecords.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.WorkRecords.FindAsync(id);
            if (entity == null) return;

            _context.WorkRecords.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
