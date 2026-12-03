using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMatch.Core.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<int> MemberIds { get; } = new();
    public List<Vote> Votes { get; } = new();

    public void AddMember(int userId)
    {
        if (!MemberIds.Contains(userId))
            MemberIds.Add(userId);
    }

    public void AddVote(Vote vote)
    {
        Votes.RemoveAll(v => v.UserId == vote.UserId && v.MovieId == vote.MovieId);
        Votes.Add(vote);
    }

    // Filme, die alle Mitglieder geliked haben
    public IEnumerable<int> GetMatchingMovieIds()
    {
        return Votes
            .Where(v => v.IsLike)
            .GroupBy(v => v.MovieId)
            .Where(g => g.Select(v => v.UserId).Distinct().Count() == MemberIds.Count)
            .Select(g => g.Key);
    }
}
