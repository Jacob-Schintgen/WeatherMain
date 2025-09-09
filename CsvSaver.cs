using System;
using System.IO;
using System.Text;

namespace WeatherWinForms
{
    public static class CsvSaver
    {
        public static void SaveToCsv(WeatherData data, string filename = "weather.csv")
        {
            var sb = new StringBuilder();
            sb.AppendLine("Query,Country,Timezone ID,Observation Time,Temperature,Weather Description,Feels Like,UV Index");
            // Note: Timezone ID not available in this simple mapping; leaving blank
            var tz = "";
            var obsTime = data.LocalTime ?? "";
            var line = $"\"{data.Query}\",{Escape(data.Country)},{tz},{Escape(obsTime)},{data.Temperature},{Escape(data.WeatherDescription)},{data.FeelsLike},{data.UvIndex}";
            sb.AppendLine(line);
            File.WriteAllText(filename, sb.ToString(), Encoding.UTF8);
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\"", "\"\"");
        }
    }
}
