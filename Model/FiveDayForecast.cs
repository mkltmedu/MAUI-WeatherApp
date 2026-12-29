using Newtonsoft.Json;

namespace ProjectOne.Model
{
    public class FiveDayForecast
    {
        [JsonProperty("Headline")]
        public Headline Headline { get; set; }

        [JsonProperty("DailyForecasts")]
        public List<DailyForecast> DailyForecasts { get; set; }
    }

    public class Headline
    {
        [JsonProperty("EffectiveDate")]
        public DateTime EffectiveDate { get; set; }

        [JsonProperty("EffectiveEpochDate")]
        public long EffectiveEpochDate { get; set; }

        [JsonProperty("Severity")]
        public int Severity { get; set; }

        [JsonProperty("Text")]
        public string Text { get; set; }

        [JsonProperty("Category")]
        public string Category { get; set; }

        [JsonProperty("EndDate")]
        public DateTime? EndDate { get; set; }

        [JsonProperty("EndEpochDate")]
        public long? EndEpochDate { get; set; }

        [JsonProperty("MobileLink")]
        public string MobileLink { get; set; }

        [JsonProperty("Link")]
        public string Link { get; set; }
    }

    public class DailyForecast
    {
        [JsonProperty("Date")]
        public DateTime Date { get; set; }

        [JsonProperty("EpochDate")]
        public long EpochDate { get; set; }

        [JsonProperty("Sun")]
        public SunMoon Sun { get; set; }

        [JsonProperty("Moon")]
        public Moon Moon { get; set; }

        [JsonProperty("Temperature")]
        public TemperatureRange Temperature { get; set; }

        [JsonProperty("RealFeelTemperature")]
        public RealFeelTemperatureRange RealFeelTemperature { get; set; }

        [JsonProperty("RealFeelTemperatureShade")]
        public RealFeelTemperatureRange RealFeelTemperatureShade { get; set; }

        [JsonProperty("HoursOfSun")]
        public double? HoursOfSun { get; set; }

        [JsonProperty("DegreeDaySummary")]
        public DegreeDaySummary DegreeDaySummary { get; set; }

        [JsonProperty("AirAndPollen")]
        public List<AirAndPollen> AirAndPollen { get; set; }

        [JsonProperty("Day")]
        public DayNightDetails Day { get; set; }

        [JsonProperty("Night")]
        public DayNightDetails Night { get; set; }

        [JsonProperty("Sources")]
        public List<string> Sources { get; set; }

        [JsonProperty("MobileLink")]
        public string MobileLink { get; set; }

        [JsonProperty("Link")]
        public string Link { get; set; }
    }

    public class SunMoon
    {
        [JsonProperty("Rise")]
        public DateTime? Rise { get; set; }

        [JsonProperty("EpochRise")]
        public long? EpochRise { get; set; }

        [JsonProperty("Set")]
        public DateTime? Set { get; set; }

        [JsonProperty("EpochSet")]
        public long? EpochSet { get; set; }
    }

    public class Moon : SunMoon
    {
        [JsonProperty("Phase")]
        public string Phase { get; set; }

        [JsonProperty("Age")]
        public int Age { get; set; }
    }

    public class TemperatureRange
    {
        [JsonProperty("Minimum")]
        public TemperatureValue Minimum { get; set; }

        [JsonProperty("Maximum")]
        public TemperatureValue Maximum { get; set; }
    }

    public class TemperatureValue
    {
        [JsonProperty("Value")]
        public double Value { get; set; }

        [JsonProperty("Unit")]
        public string Unit { get; set; }

        [JsonProperty("UnitType")]
        public int UnitType { get; set; }
    }

    public class RealFeelTemperatureRange
    {
        [JsonProperty("Minimum")]
        public RealFeelTemperatureValue Minimum { get; set; }

        [JsonProperty("Maximum")]
        public RealFeelTemperatureValue Maximum { get; set; }
    }

    public class RealFeelTemperatureValue : TemperatureValue
    {
        [JsonProperty("Phrase")]
        public string Phrase { get; set; }
    }

    public class DegreeDaySummary
    {
        [JsonProperty("Heating")]
        public TemperatureValue Heating { get; set; }

        [JsonProperty("Cooling")]
        public TemperatureValue Cooling { get; set; }
    }

    public class AirAndPollen
    {
        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Value")]
        public int Value { get; set; }

        [JsonProperty("Category")]
        public string Category { get; set; }

        [JsonProperty("CategoryValue")]
        public int CategoryValue { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }
    }

    public class DayNightDetails
    {
        [JsonProperty("Icon")]
        public int Icon { get; set; }

        [JsonProperty("IconPhrase")]
        public string IconPhrase { get; set; }

        [JsonProperty("HasPrecipitation")]
        public bool HasPrecipitation { get; set; }

        [JsonProperty("PrecipitationType")]
        public string PrecipitationType { get; set; }

        [JsonProperty("PrecipitationIntensity")]
        public string PrecipitationIntensity { get; set; }

        [JsonProperty("ShortPhrase")]
        public string ShortPhrase { get; set; }

        [JsonProperty("LongPhrase")]
        public string LongPhrase { get; set; }

        [JsonProperty("PrecipitationProbability")]
        public int? PrecipitationProbability { get; set; }

        [JsonProperty("ThunderstormProbability")]
        public int? ThunderstormProbability { get; set; }

        [JsonProperty("RainProbability")]
        public int? RainProbability { get; set; }

        [JsonProperty("SnowProbability")]
        public int? SnowProbability { get; set; }

        [JsonProperty("IceProbability")]
        public int? IceProbability { get; set; }

        [JsonProperty("Wind")]
        public Wind Wind { get; set; }

        [JsonProperty("WindGust")]
        public Wind WindGust { get; set; }

        [JsonProperty("TotalLiquid")]
        public TemperatureValue TotalLiquid { get; set; }

        [JsonProperty("Rain")]
        public TemperatureValue Rain { get; set; }

        [JsonProperty("Snow")]
        public TemperatureValue Snow { get; set; }

        [JsonProperty("Ice")]
        public TemperatureValue Ice { get; set; }

        [JsonProperty("HoursOfPrecipitation")]
        public double? HoursOfPrecipitation { get; set; }

        [JsonProperty("HoursOfRain")]
        public double? HoursOfRain { get; set; }

        [JsonProperty("HoursOfSnow")]
        public double? HoursOfSnow { get; set; }

        [JsonProperty("HoursOfIce")]
        public double? HoursOfIce { get; set; }

        [JsonProperty("CloudCover")]
        public int CloudCover { get; set; }

        [JsonProperty("Evapotranspiration")]
        public TemperatureValue Evapotranspiration { get; set; }

        [JsonProperty("SolarIrradiance")]
        public TemperatureValue SolarIrradiance { get; set; }

        [JsonProperty("RelativeHumidity")]
        public RelativeHumidity RelativeHumidity { get; set; }

        [JsonProperty("WetBulbTemperature")]
        public WetBulbTemperature WetBulbTemperature { get; set; }

        [JsonProperty("WetBulbGlobeTemperature")]
        public WetBulbTemperature WetBulbGlobeTemperature { get; set; }

        [JsonProperty("UVIndexFloat")]
        public UVIndexFloat UVIndexFloat { get; set; }
    }

    public class Wind
    {
        [JsonProperty("Speed")]
        public TemperatureValue Speed { get; set; }

        [JsonProperty("Direction")]
        public WindDirection Direction { get; set; }
    }

    public class WindDirection
    {
        [JsonProperty("Degrees")]
        public int Degrees { get; set; }

        [JsonProperty("Localized")]
        public string Localized { get; set; }

        [JsonProperty("English")]
        public string English { get; set; }
    }

    public class RelativeHumidity
    {
        [JsonProperty("Minimum")]
        public int Minimum { get; set; }

        [JsonProperty("Maximum")]
        public int Maximum { get; set; }

        [JsonProperty("Average")]
        public int Average { get; set; }
    }

    public class WetBulbTemperature
    {
        [JsonProperty("Minimum")]
        public TemperatureValue Minimum { get; set; }

        [JsonProperty("Maximum")]
        public TemperatureValue Maximum { get; set; }

        [JsonProperty("Average")]
        public TemperatureValue Average { get; set; }
    }

    public class UVIndexFloat
    {
        [JsonProperty("Minimum")]
        public double? Minimum { get; set; }

        [JsonProperty("Maximum")]
        public double? Maximum { get; set; }
    }
}