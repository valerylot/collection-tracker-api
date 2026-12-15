using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using collection_tracker_api.Dtos;
using collection_tracker_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace collection_tracker_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TripController : ControllerBase
    {
        private readonly ITripServices _services;
        public TripController (ITripServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<ActionResult<List<ReadTripDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReadTripDto>> GetById(int id)
        {
            ReadTripDto? trip = await _services.GetByIdAsync(id);

            if(trip == null)
            {
                return NotFound($"No trip found with ID {id}");
            }

            return Ok(trip);
        }

        [HttpPost("add")]
        public async Task<ActionResult<ReadTripDto>> AddTrip([FromBody]CreateTripDto dto)
        {
            List<ReadTripDto> trips = await _services.GetAllAsync();

            bool isExisting = trips.Any(t => t.City == dto.City);

            if (isExisting)
            {
                return Conflict($"The trip {dto.City} is already in the database.");
            }

            ReadTripDto trip = await _services.CreateAsync(dto);

           return CreatedAtAction(nameof(GetById), new{id = trip.Id}, trip);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ReadTripDto>> Update(int id, [FromBody] UpdateTripDto dto)
        {
            ReadTripDto? trip = await _services.UpdateAsync(id, dto);

            if(trip is null)
            {
                return NotFound($"No trip found wit ID {id}.");
            }

            return Ok(trip);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound($"No trip found with ID {id}.");
            }

            return NoContent();
        }
    }
}