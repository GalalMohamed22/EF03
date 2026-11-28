using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF03.Configurations
{
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollments>
    {
        public void Configure(EntityTypeBuilder<Enrollments> builder)
        {
            builder.HasKey(e => new { e.StudentId, e.CourseId });
            
            builder.Property(e => e.ProgressPercentage)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.EnrollmentDate)
                .IsRequired();

            builder.Property(e => e.Status)
                .IsRequired();

            builder.Property(e => e.FinalGrade)
                .HasPrecision(5, 2);

            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(table => table.HasCheckConstraint(
            "Enrollments_ProgressPercentage_Range",
            "[ProgressPercentage] BETWEEN 0 AND 100"));


            builder.ToTable(table => table.HasCheckConstraint(
                "Enrollments_FinalGrade_Completed",
                "[FinalGrade] IS NULL OR [Status] = 1"));



        }
    }
}
