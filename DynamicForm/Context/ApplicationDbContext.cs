using DynamicForm.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicForm.Context
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        { }

        public DbSet<Entities.DynamicForm> DynamicForms { get; set; }
        public DbSet<FormField> FormFields { get; set; }
        public DbSet<FormSubmission> FormSubmissions { get; set; }
    }
}
