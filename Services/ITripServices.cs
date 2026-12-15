using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Dtos;

namespace collection_tracker_api.Services
{
    public interface ITripServices
    {
        Task<List<ReadTripDto>> GetAllAsync();
        Task<ReadTripDto?> GetByIdAsync(int id);
        Task<ReadTripDto> CreateAsync(CreateTripDto dto);
        Task<ReadTripDto?> UpdateAsync(int id, UpdateTripDto dto);
        Task<bool> DeleteAsync(int id);
    }
}