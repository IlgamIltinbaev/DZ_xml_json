using OperatorClientInfoModel;
using OperatorInfoModel;
namespace OperatorModel
{
    public class Operator
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public OperatorClientInfo ClientInfo { get; set; }
        public OperatorInfo Info { get; set; }
    }
}
