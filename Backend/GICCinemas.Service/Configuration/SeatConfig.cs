using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GICCinemas.Service.Configuration
{
    public class SeatConfig
    {
        public int BlockDurationMinutes { get; set; } = 2;
        public int CleanupIntervalMinutes { get; set; } = 5;
    }
}
