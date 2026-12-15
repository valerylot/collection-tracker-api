using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace collection_tracker_api.Dtos
{
    public class ReadTripDto
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int Days { get; set; }
        public bool HasVisited { get; set; }        
    }
}