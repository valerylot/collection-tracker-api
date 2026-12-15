using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Dtos;
using collection_tracker_api.Models;
using collection_tracker_api.Repositories;

namespace collection_tracker_api.Services
{
    public class TripServices : ITripServices
    {
        private readonly ITripRepository _repository;
        public TripServices (ITripRepository repository)
        {
            _repository = repository;
        }

        public async Task<ReadTripDto> CreateAsync(CreateTripDto dto)
        {
            Trip trip = new Trip();
            trip.City = dto.City;
            trip.Country = dto.Country;
            trip.Days = dto.Days;
            trip.HasVisited = dto.HasVisited;

            Trip saved = await _repository.AddAsync(trip);
            return ToDto(saved);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Trip? trip = await _repository.GetByIdAsync(id);

            if(trip is null)
            {
                return false;
            }

            await _repository.DeleteAsync(trip);
            return true;
        }

        public async Task<List<ReadTripDto>> GetAllAsync()
        {
            List<Trip> trips = await _repository.GetAllAsync();
            return trips.Select(ToDto).ToList();
        }

        public async Task<ReadTripDto?> GetByIdAsync(int id)
        {
            Trip? trip = await _repository.GetByIdAsync(id);

            if(trip is null)
            {
                return null;
            }
            return ToDto(trip);
        }

        public async Task<ReadTripDto?> UpdateAsync(int id, UpdateTripDto dto)
        {
            Trip? trip = await _repository.GetByIdAsync(id);
            
            if(trip is null)
            {
                return null;
            }

            trip.City = dto.City;
            trip.Country = dto.Country;
            trip.Days = dto.Days;
            trip.HasVisited = dto.HasVisited;

            await _repository.UpdateAsync(trip);
            return ToDto(trip);

        }

        //HELPER METHOD
        private static ReadTripDto ToDto(Trip trip)
        {
            return new ReadTripDto
            {
                Id = trip.Id,
                City = trip.City,
                Country = trip.Country,
                Days = trip.Days,
                HasVisited = trip.HasVisited
            };
        }
    }
}