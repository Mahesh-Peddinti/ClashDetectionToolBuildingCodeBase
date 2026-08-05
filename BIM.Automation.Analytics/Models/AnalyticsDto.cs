using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIM.Automation.Analytics.Models
{
    public class AnalyticsDto
    {
        public string ElementA { get; set; }
        public string ElementB { get; set; }

        public string CategoryA { get; set; }
        public string CategoryB { get; set; }

        public double Volume { get; set; }

        public string ClashType { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
