using CineMatch.Api.DTOs;
using CineMatch.Core.Models;
using CineMatch.Data;

namespace CineMatch.Api.Services;

public class VoteService
{
    private readonly AppDbContext _context;

    public VoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vote> CreateVoteAsync(
        VoteRequest request)
    {
        var vote = new Vote
        {
            UserId = request.UserId,
            GroupId = request.GroupId,
            MovieId = request.MovieId,
            IsLike = request.IsLike
        };

        _context.Votes.Add(vote);

        await _context.SaveChangesAsync();

        return vote;
    }
}