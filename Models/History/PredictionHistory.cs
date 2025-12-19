//namespace Precub_Alexandra_Oana_Lab4.Models.History
//{
//    public class PredictionHistory
//    {
//        public float PassengerCount { get; set; }
//        public float TripTimeInSecs { get; set; }
//        public float TripDistance { get; set; }
//        public string PaymentType { get; set; } = string.Empty;
//        public float PredictedPrice { get; set; }
//        public DateTime CreatedAt { get; set; }
//    }
//}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Precub_Alexandra_Oana_Lab4.Models.History
{
    public class PredictionHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public float PassengerCount { get; set; }
        public float TripTimeInSecs { get; set; }
        public float TripDistance { get; set; }
        public string Payment_type { get; set; } = string.Empty;
        public float PredictedPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}