using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Data;
using collection_tracker_api.Models;
using Microsoft.EntityFrameworkCore;

namespace collection_tracker_api.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly AppDbContext _db;
        public TripRepository (AppDbContext db)
        {
            _db = db;
        }

        public async Task<Trip> AddAsync(Trip trip)
        {
            _db.Trips.Add(trip);
            await _db.SaveChangesAsync();
            return trip;
        }

        public async Task DeleteAsync(Trip trip)
        {
            _db.Trips.Remove(trip);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Trip>> GetAllAsync()
        {
            return await _db.Trips.ToListAsync();
        }

        public async Task<Trip?> GetByIdAsync(int id)
        {
            return await _db.Trips.FindAsync(id);
        }

        public async Task UpdateAsync(Trip trip)
        {
            _db.Trips.Update(trip);
            await _db.SaveChangesAsync();
        }
    }
}