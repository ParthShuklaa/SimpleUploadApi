//Here we will define the ApplicationDbContext class
using Microsoft.EntityFrameworkCore;
using SimpleUploadApi.Model;

namespace SimpleUploadApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<StoredFile> StoredFiles { get; set; }
        //this will create a table for StoredFile in the database
    }
}