using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOne.Model
{
    public class Units
    {
        public string Value { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int UnitType { get; set; } = new int();
    }

    public class Temperature
    {
        public Units Metric { get; set; } = new Units();
        public Units Imperial { get; set; } = new Units();
    }

    public class CurrentConditions
    {
        public DateTime LocalObservationDateTime { get; set; } = new DateTime();
        public int EpochTime { get; set; } = new int();
        public string WeatherText { get; set; } = string.Empty;
        public int WeatherIcon { get; set; } = new int();
        public bool HasPrecipitation { get; set; } = new bool();
        public object PrecipitationType { get; set; } = new object();
        public bool IsDayTime { get; set; }
        public Temperature Temperature { get; set; } = new Temperature();
        public string MobileLink { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
    }
}
