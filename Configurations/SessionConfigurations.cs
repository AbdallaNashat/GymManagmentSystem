using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(S => S.CreatedAt).HasColumnName("CreatedAt").HasDefaultValueSql("GETDATE()");

            builder.ToTable(X =>
                {
                    X.HasCheckConstraint("ck_CapacityConstraints", "Capacity Between 1 And 25");
                    X.HasCheckConstraint("ck_StartEndDate", "EndDate > StartDate");
                });

            builder.HasOne(S => S.trainer)
                .WithMany(T => T.Sessions)
                .HasForeignKey(S => S.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
