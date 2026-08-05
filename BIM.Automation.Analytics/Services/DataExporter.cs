using BIM.Automation.Analytics.Models;
using BIM.Automation.Application.DTOs;
using BIM.Automation.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIM.Automation.Analytics.Services
{
    public class DataExporter
    {

        public List<AnalyticsDto> Transform(List<ClashDto> clashes)
        {
            return clashes
                .WhereNotNull() // ✅ FIX: filter nulls before projection
                .Select(c => new AnalyticsDto
                {
                    ElementA = c.ElementAId,
                    ElementB = c.ElementBId,
                    CategoryA = c.CategoryA,
                    CategoryB = c.CategoryB,
                    Volume = c.Volume,
                    ClashType = c.ClashType,
                    Timestamp = DateTime.UtcNow
                })
                .ToList();
        }

    }
}
