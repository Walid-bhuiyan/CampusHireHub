using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusHireHub.DAL.EF.Configurations;

public class TaskApplicationConfiguration : IEntityTypeConfiguration<TaskApplication>
{
    public void Configure(EntityTypeBuilder<TaskApplication> builder)
    {
        builder.Property(a => a.ProposedPrice).HasPrecision(10, 2);

        builder.HasAlternateKey(a => new { a.Id, a.TaskId, a.ApplicantId })
            .HasName("AK_TaskApplication");

        builder.HasIndex(a => a.TaskId, "UX_TaskApplications_AcceptedPerTask")
            .IsUnique()
            .HasFilter("[Status] = 'Accepted'");

        builder.HasIndex(a => new { a.TaskId, a.ApplicantId }, "UX_TaskApplications_ActivePerApplicant")
            .IsUnique()
            .HasFilter("[Status] IN ('Pending','Accepted')");

        builder.HasOne(a => a.Applicant)
            .WithMany(u => u.Applications)
            .HasForeignKey(a => a.ApplicantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TaskApplications_ProposedPrice", "[ProposedPrice] >= 0");
            t.HasCheckConstraint("CK_TaskApplications_EstimatedDays",
                "[EstimatedDays] IS NULL OR [EstimatedDays] BETWEEN 1 AND 365");
            t.HasCheckConstraint("CK_TaskApplications_Status",
                "[Status] IN ('Pending','Accepted','Rejected','Withdrawn','Abandoned')");
        });
    }
}
