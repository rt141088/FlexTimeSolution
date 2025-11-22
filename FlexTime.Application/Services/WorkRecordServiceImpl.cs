using FlexTime.Application.DTOs;
using FlexTime.Application.Interfaces;
using FlexTime.Domain.Entities;
using FlexTime.Domain.Repositories;

namespace FlexTime.Application.Services
{
    public class WorkRecordServiceImpl : IWorkRecordService
    {
        private readonly IWorkRecordRepository _repo;

        public WorkRecordServiceImpl(IWorkRecordRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<WorkRecordDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(x => MapToDto(x));
        }

        public async Task<WorkRecordDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<WorkRecordDto> CreateAsync(WorkRecordDto dto)
        {
            var entity = MapToEntity(dto);
            await _repo.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateAsync(WorkRecordDto dto)
        {
            var entity = MapToEntity(dto);
            await _repo.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
            => await _repo.DeleteAsync(id);

        // ---------------------- MAPPERS ----------------------

        private WorkRecord MapToEntity(WorkRecordDto dto)
            => new()
            {
                Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
                UserId = dto.UserId,
                Date = dto.Date,
                Mode = dto.Mode,
                Notes = dto.Notes
            };

        private WorkRecordDto MapToDto(WorkRecord entity)
            => new()
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Date = entity.Date,
                Mode = entity.Mode,
                Notes = entity.Notes
            };
    }
}
