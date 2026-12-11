using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMatch.Core.Models;

public class Vote
{
    public int Id { get; set; }

    public int GroupId { get; set; }

    public int UserId { get; set; }

    public int MovieId { get; set; }

    public bool IsLike { get; set; }

}
