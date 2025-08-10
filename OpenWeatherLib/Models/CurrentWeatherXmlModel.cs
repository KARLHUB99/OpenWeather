using System.Xml.Serialization;

namespace OpenWeatherLib.Models
{
    [XmlRoot("current")]
    public class CurrentWeatherXmlModel
    {
        [XmlElement("city")]
        public City? City { get; set; }

        [XmlElement("temperature")]
        public Temperature? Temperature { get; set; }

        [XmlElement("weather")]
        public Weather? Weather { get; set; }
    }

    public class City
    {
        [XmlAttribute("name")]
        public string? Name { get; set; }
    }

    public class Temperature
    {
        [XmlAttribute("value")]
        public double Value { get; set; }
    }

    public class Weather
    {
        [XmlAttribute("value")]
        public string? Value { get; set; }
    }
}
