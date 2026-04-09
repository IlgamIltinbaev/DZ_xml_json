using RateModel;
using ClientModel;
using OperatorModel;
using System.Collections.Generic;
using System.Xml.Serialization;
namespace DZ_xml_json.Models
{
    [XmlRoot("RateOperatorData")]
    public class RateOperatorData
    {
        [XmlArray("Rates")]
        [XmlArrayItem("Rate")]
        public List<Rate> Rates { get; set; } = new List<Rate>();
        [XmlArray("Clients")]
        [XmlArrayItem("Client")]
        public List<Client> Clients { get; set; } = new List<Client>();
        [XmlArray("Operators")]
        [XmlArrayItem("Operator")]
        public List<Operator> Operators { get; set; } = new List<Operator>();
    }
}
