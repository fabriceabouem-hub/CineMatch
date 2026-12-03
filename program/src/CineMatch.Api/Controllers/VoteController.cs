using CineMatch.Api.DTOs;
using CineMatch.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoteController : ControllerBase
{
    private readonly VoteService _voteService;

    public VoteController(
        VoteService voteService)
    {
        _voteService = voteService;
    }

    [HttpPost]
    public async Task<IActionResult> Vote(
        VoteRequest request)
    {
        var vote =
            await _voteService.CreateVoteAsync(
                request);

        return Ok(vote);
    }
}