namespace CineMatch.Api.DTOs;

public class VoteRequest
{
    public int UserId { get; set; }

    public int GroupId { get; set; }

    public int MovieId { get; set; }

    public bool IsLike { get; set; }
}
