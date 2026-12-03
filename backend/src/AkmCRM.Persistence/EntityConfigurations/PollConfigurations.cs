using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class PollConfiguration : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> builder)
    {
        builder.ToTable("Polls");
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.Property(x => x.Question).HasMaxLength(200);
        builder.Property(x => x.Explanation).HasMaxLength(500);
        builder.Property(x => x.EndDate).IsDate();
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
        builder.HasOne(x => x.UpdateUser).WithMany().HasForeignKey(x => x.UpdateUserId);
    }
}

public class PollOptionConfiguration : IEntityTypeConfiguration<PollOption>
{
    public void Configure(EntityTypeBuilder<PollOption> builder)
    {
        builder.ToTable("PollOptions");
        builder.Property(x => x.Text).HasMaxLength(200);
        builder.HasOne(x => x.Poll).WithMany(x => x.Options).HasForeignKey(x => x.PollId);
    }
}

public class PollVoteConfiguration : IEntityTypeConfiguration<PollVote>
{
    public void Configure(EntityTypeBuilder<PollVote> builder)
    {
        builder.ToTable("PollVotes");
        // Aynı seçeneğe aynı kullanıcı iki kez oy veremez (eşzamanlı istekler dahil).
        builder.HasIndex(x => new { x.PollOptionId, x.UserId }).IsUnique().HasFilter("[DeletedDate] IS NULL");
        builder.HasIndex(x => new { x.PollId, x.UserId }).HasFilter("[DeletedDate] IS NULL");
        builder.HasOne(x => x.Poll).WithMany(x => x.Votes).HasForeignKey(x => x.PollId);
        builder.HasOne(x => x.Option).WithMany(x => x.Votes).HasForeignKey(x => x.PollOptionId);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}
