using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusHireHub.DAL.EF.Configurations;

public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.HasOne(o => o.User)
            .WithMany(u => u.OtpCodes)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_OtpCodes_AttemptCount", "[AttemptCount] BETWEEN 0 AND 5");
            t.HasCheckConstraint("CK_OtpCodes_Purpose", "[Purpose] IN ('EmailVerify','PasswordReset')");
        });
    }
}
