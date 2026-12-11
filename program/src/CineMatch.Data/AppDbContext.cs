using CineMatch.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMatch.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Group> Groups => Set<Group>();

        public DbSet<GroupMember> GroupMembers => Set<GroupMember>();

        public DbSet<Movie> Movies => Set<Movie>();

        public DbSet<Vote> Votes => Set<Vote>();

        public DbSet<Match> Matches => Set<Match>();
    }
}
