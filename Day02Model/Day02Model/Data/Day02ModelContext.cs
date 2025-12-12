using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Day02Model.Models;

namespace Day02Model.Data
{
    public class Day02ModelContext : DbContext
    {
        public Day02ModelContext (DbContextOptions<Day02ModelContext> options)
            : base(options)
        {
        }

        public DbSet<Day02Model.Models.People> People { get; set; } = default!;
    }
}
