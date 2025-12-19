using Microsoft.EntityFrameworkCore;
using Precub_Alexandra_Oana_Lab4.Models.History;

namespace Precub_Alexandra_Oana_Lab4.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
 : base(options)
 {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
