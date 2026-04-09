using RateConstituentModel;
using RatePriceModel;
using RateTypeEnum;
namespace RateModel
{
    public class Rate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public RateType RateType { get; set; }
        public RateConstituent Constituent { get; set; }
        public RatePrice Price { get; set; }
    }
}
