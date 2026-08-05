using BIM.Automation.Analytics.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using BIM.Automation.Shared.Constants;

namespace BIM.Automation.Analytics.Services
{
    public class PowerBIService
    {
        private readonly string _pushUrl;

        public PowerBIService(string pushUrl)
        {
            _pushUrl = pushUrl;
            var baseUrl = GlobalConstants.PowerBIBaseUrl;
        }

        public async Task PushAsync(List<AnalyticsDto> data)
        {
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(data);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_pushUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to push data to Power BI");
                }
            }

                
        }
    }
}
