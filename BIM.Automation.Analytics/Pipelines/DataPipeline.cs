using BIM.Automation.Analytics.Services;
using BIM.Automation.Application.DTOs;
using BIM.Automation.Shared.Constants;
using BIM.Automation.Shared.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIM.Automation.Analytics.Pipelines
{
    public class DataPipeline
    {
        private readonly DataExporter _exporter;
        private readonly PowerBIService _powerBI;

        public DataPipeline(DataExporter exporter, PowerBIService powerBI)
        {
            _exporter = exporter;
            _powerBI = powerBI;
        }

        public async Task RunAsync(List<ClashDto> clashes)
        {
            // Step 1: Transform
            var analyticsData = _exporter.Transform(clashes);

            // ✅ Step 1.5: Logging / Export (FIXED PLACEMENT)
            var json = JsonConvert.SerializeObject(analyticsData);

            var path = Path.Combine(
                GlobalConstants.DefaultExportFolder,
                "clash_report.json"
            );

            FileHelper.WriteText(path, json);

            // Step 2: Push to Power BI
            await _powerBI.PushAsync(analyticsData);
        }

    }
}
