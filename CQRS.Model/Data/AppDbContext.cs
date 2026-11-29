using CQRS.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Model.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions option) : base(option)
        {

        }

        public DbSet<ProductModel> Product { get; set }
    }
}
