using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusHireHub.DAL.EF.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(u => u.Email).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("CK_Users_Role", "[Role] IN ('User','Admin')"));
    }
}
