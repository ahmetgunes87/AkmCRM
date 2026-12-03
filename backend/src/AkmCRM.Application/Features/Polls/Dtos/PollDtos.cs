namespace AkmCRM.Application.Features.Polls;

public record PollListItemDto(
    int Id,
    string Question,
    bool MultipleChoice,
    bool IsActive,
    DateTime? EndDate,
    bool IsOpen,
    int VoterCount,
    bool HasVoted,
    string CreateUserFullName,
    DateTime CreatedDate
);

/// <summary>Sonuçlar gizliyse (anket açık ve kullanıcı henüz oy vermemişse) VoteCount boş gelir.</summary>
public record PollOptionDto(int Id, string Text, int? VoteCount);

public record PollDto(
    int Id,
    string Question,
    string? Explanation,
    bool MultipleChoice,
    bool IsActive,
    DateTime? EndDate,
    bool IsOpen,
    int? VoterCount,
    bool ResultsVisible,
    List<int> MyOptionIds,
    List<PollOptionDto> Options,
    string CreateUserFullName,
    DateTime CreatedDate,
    string? UpdateUserFullName,
    DateTime? UpdatedDate,
    DateTime? Version
);

public record PollVoterDto(int UserId, string FullName, string? ProfilePhoto, List<int> OptionIds, DateTime Date);

public record PollNonVoterDto(int UserId, string FullName, string? ProfilePhoto);

public record PollVotesDto(List<PollVoterDto> Voters, List<PollNonVoterDto> NonVoters);
