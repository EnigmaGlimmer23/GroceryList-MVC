using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCgrocerylist.Models;

namespace MVCgrocerylist.Data
{
    public class MVCgrocerylistContext : DbContext
    {
        public MVCgrocerylistContext (DbContextOptions<MVCgrocerylistContext> options)
            : base(options)
        {
        }

        public DbSet<MVCgrocerylist.Models.grocery> grocery { get; set; } = default!;
    }
}
