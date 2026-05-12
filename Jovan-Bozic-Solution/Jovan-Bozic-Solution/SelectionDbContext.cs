using Jovan_Bozic_Solution.Domain;
using Microsoft.EntityFrameworkCore;

namespace Jovan_Bozic_Solution
{
    public class SelectionDbContext : DbContext
    {
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }

        public SelectionDbContext(DbContextOptions<SelectionDbContext> options) : base(options)
        {

        }
    }
}
