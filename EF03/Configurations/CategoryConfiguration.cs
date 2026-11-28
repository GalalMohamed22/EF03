using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF03.Configurations
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Categories>
    {
        public void Configure(EntityTypeBuilder<Categories> builder)
        {
            
            builder.HasKey(c => c.CategoryId);
            
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description).HasMaxLength(100);

            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Courses)
                .WithOne(c => c.Category)                
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasData(
                new Categories { CategoryId = 1, Name = "Programming", Description = "All programming related courses", ParentCategoryId = null },
                new Categories { CategoryId = 2, Name = "Web Development", Description = "Courses related to web development", ParentCategoryId = 1 },
                new Categories { CategoryId = 3, Name = "Mobile Development", Description = "Courses related to mobile development", ParentCategoryId = 1 },
                new Categories { CategoryId = 4, Name = "Data Science", Description = "Courses related to data science", ParentCategoryId = null },
                new Categories { CategoryId = 5, Name = "Machine Learning", Description = "Courses related to machine learning", ParentCategoryId = 4 }
            );




        }
    }
}
