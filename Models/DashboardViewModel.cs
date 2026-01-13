namespace Precub_Alexandra_Oana_Lab4.Models
{
    public class DashboardViewModel
    {

        public int TotalPredictions { get; set; }
        public List<PaymentTypeStat> PaymentTypeStats { get; set; } = new();
        public List<PriceBucketStat> PriceBuckets { get; set; } = new();

        // Current filter interval (nullable)
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
