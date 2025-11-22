using FlexTime.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<WorkRecord> WorkRecords { get; set; }
    }
}
