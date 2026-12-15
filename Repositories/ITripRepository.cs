using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Models;

namespace collection_tracker_api.Repositories
{
    public interface ITripRepository
    {
        Task<List<Trip>> GetAllAsync();
        Task<Trip?> GetByIdAsync(int id);
        Task<Trip> AddAsync (Trip trip);
        Task UpdateAsync (Trip trip);
        Task DeleteAsync (Trip trip);
    }
}