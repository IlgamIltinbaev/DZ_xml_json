using ClientInformationModel;
using ClientRateModel;
namespace ClientModel
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public ClientInformation Information { get; set; }
        public ClientRate Rate { get; set; }
    }
}
