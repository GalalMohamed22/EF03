using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF03.Configurations
{
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructors>
    {
        public void Configure(EntityTypeBuilder<Instructors> builder)
        {
            builder.HasKey(i => i.InstructorId);

            builder.Property(i => i.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(i => i.ShortBio)
                .HasMaxLength(255);


            builder.Property(i => i.JoinDate)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.HasData
                (
                    new Instructors
                    {
                        InstructorId = 1,
                        FullName = "John Doe",
                        Email = "John.Doe@example.com",
                        ShortBio = "John is a software engineer with 10 years of experience."
                    },
                    new Instructors
                    {
                        InstructorId = 2,
                        FullName = "Galal Mohamed",
                        Email = "galal.mohamed@example.com",
                        ShortBio = "Galal is a data scientist with a passion for machine learning."
                    },
                    new Instructors
                    {
                        InstructorId = 3,
                        FullName = "Ahmed Fawzey",
                        Email = "ahmed.fawzey@example.com",
                        ShortBio = "Ahmed is a web developer with a focus on front-end technologies."
                    }
                );


        }
    }
}
