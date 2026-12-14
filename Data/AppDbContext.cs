using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Models;
using Microsoft.EntityFrameworkCore;

namespace collection_tracker_api.Data
{
    public class AppDbContext : DbContext
    {

        //THIS IS CONSTRUCTOR
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        //THIS IS SETTING THE TABLE
        //each DbSet is ONE table
        public DbSet<Trip> Trips { get; set; }
    }
}