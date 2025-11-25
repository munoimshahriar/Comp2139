using COMP2139_ICE.Models;
using COMP2139_ICE;
using COMP2139_ICE.Areas.ProjectManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace COMP2139_ICE.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }
    public DbSet<ProjectComment> ProjectComments { get; set; }
    
    //Week6
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Define One-to-Many Relationship: One Project has Many ProjectTasks
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Tasks) // One Project has many ProjectTasks
            .WithOne(t => t.Project) // Each ProjectTask belongs to one Project
            .HasForeignKey(t => t.ProjectId) // Foreign key in ProjectTask table
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete ProjectTasks when a Project is deleted
        
        // Seeding Projects
        modelBuilder.Entity<Project>().HasData(
            new Project { ProjectId = 11, Name = "Assignment-11", Description = "COMP2139 Assignment-1" },
            new Project { ProjectId = 22, Name = "Assignment-22", Description = "COMP2139 Assignment-2" }
            
     
        );
    }
}