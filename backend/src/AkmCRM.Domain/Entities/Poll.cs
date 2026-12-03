using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Anket. Tüm kullanıcılar görür; açıkken (IsActive ve bitiş tarihi geçmemiş) oy verebilir.</summary>
public class Poll : Entity<int>
{
    public string Question { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public bool MultipleChoice { get; set; }

    /// <summary>Oylamaya açık mı. Yönetici kapatırsa sonuçlar görünmeye devam eder.</summary>
    public bool IsActive { get; set; }

    /// <summary>Bu günün sonuna kadar oy verilebilir. Boşsa süresiz.</summary>
    public DateTime? EndDate { get; set; }

    public int CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }

    public User CreateUser { get; set; } = null!;
    public User? UpdateUser { get; set; }
    public ICollection<PollOption> Options { get; set; } = [];
    public ICollection<PollVote> Votes { get; set; } = [];
}

public class PollOption : Entity<int>
{
    public int PollId { get; set; }
    public string Text { get; set; } = string.Empty;
    public byte Order { get; set; }

    public Poll Poll { get; set; } = null!;
    public ICollection<PollVote> Votes { get; set; } = [];
}

/// <summary>Bir kullanıcının seçtiği tek seçenek. Çoklu seçimli ankette kullanıcı başına birden fazla satır olur.</summary>
public class PollVote : Entity<int>
{
    public int PollId { get; set; }
    public int PollOptionId { get; set; }
    public int UserId { get; set; }

    public Poll Poll { get; set; } = null!;
    public PollOption Option { get; set; } = null!;
    public User User { get; set; } = null!;
}
