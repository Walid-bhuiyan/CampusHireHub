using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusHireHub.DAL.EF.Configurations;

public class TaskAssignmentConfiguration : IEntityTypeConfiguration<TaskAssignment>
{
    public void Configure(EntityTypeBuilder<TaskAssignment> builder)
    {
        builder.Property(a => a.AgreedPrice).HasPrecision(10, 2);

        builder.HasIndex(a => a.ApplicationId).IsUnique();
        builder.HasIndex(a => a.WorkerId);
        builder.HasIndex(a => a.TaskId, "UX_TaskAssignments_ActivePerTask")
            .IsUnique()
            .HasFilter("[Status] = 'Active'");

        builder.HasOne(a => a.Worker)
            .WithMany(u => u.Assignments)
            .HasForeignKey(a => a.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Application)
            .WithOne(ap => ap.Assignment)
            .HasForeignKey<TaskAssignment>(a => new { a.ApplicationId, a.TaskId, a.WorkerId })
            .HasPrincipalKey<TaskApplication>(ap => new { ap.Id, ap.TaskId, ap.ApplicantId })
            .HasConstraintName("FK_TaskAssignments_TaskApplications")
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_TaskAssignments_AgreedPrice", "[AgreedPrice] >= 0");
            t.HasCheckConstraint("CK_TaskAssignments_Status",
                "[Status] IN ('Active','Completed','Abandoned','Cancelled')");
            t.HasCheckConstraint("CK_TaskAssignments_EndedAt",
                "([Status] = 'Active' AND [EndedAt] IS NULL) OR ([Status] <> 'Active' AND [EndedAt] IS NOT NULL)");
            t.HasCheckConstraint("CK_TaskAssignments_Dates",
                "[EndedAt] IS NULL OR [EndedAt] >= [StartedAt]");
        });
    }
}
