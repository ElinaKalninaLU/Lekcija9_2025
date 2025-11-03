using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace Geometry
{
    public class GeometryContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string cs = ConfigurationManager.ConnectionStrings
["GeometryDB"].ConnectionString;
            optionsBuilder.UseSqlServer(cs);
        }

        public DbSet<Rectangle> Rectangles { get; set; }

    }
}
