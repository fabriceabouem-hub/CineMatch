using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMatch.Core.Models
{
    public class Match
    {
        public int Id { get; set; }

        public int GroupId { get; set; }

        public int TmdbId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
