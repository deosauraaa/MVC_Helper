using Microsoft.EntityFrameworkCore;
using MVC_Codefirst_MultiplePages.DAL.Entitys;

namespace MVC_Codefirst_MultiplePages.DAL
{
    public class ApplicationDdContext : DbContext
    {
        public ApplicationDdContext(DbContextOptions<ApplicationDdContext> options): base(options)
        {
            
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<Subjects> Subjects { get; set; }
        public DbSet<UDC> UDC { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //One-To-Many foreegnkey relation
            modelBuilder.Entity<Student>()
                .HasOne(d => d.School).WithMany(x => x.Student).HasForeignKey(x => x.ScoolId).OnDelete(DeleteBehavior.Cascade);

            //Many-To-Many foreegnkey relation
            modelBuilder.Entity<Subjects>().HasOne(x => x.Student).WithMany(x => x.Subjects).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Subjects>().HasOne(x => x.UDC).WithMany(x => x.Subjects).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Cascade);
                

            //One-To-Many foreegnkey relation within same class
            modelBuilder.Entity<UDC>().HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
