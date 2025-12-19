////using Microsoft.AspNetCore.Mvc;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.ML;
////using Precub_Alexandra_Oana_Lab4.Models.History;
////using static Precub_Alexandra_Oana_Lab4.PricePredictionModel;


////namespace Precub_Alexandra_Oana_Lab4.Controllers
////{
////    public class PredictionController : Controller
////    {
////        public IActionResult Price(ModelInput input)
////        {
////            // Load the model
////            MLContext mlContext = new MLContext();
////            // Create predection engine related to the loaded train model
////            ITransformer mlModel =
////           mlContext.Model.Load(@"PricePredictionModel.mlnet", out var modelInputSchema);
////            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,
////           ModelOutput>(mlModel);
////            // Try model on sample data to predict fair price
////            ModelOutput result = predEngine.Predict(input);
////            ViewBag.Price = result.Score;

////            return View(input);
////        }





////        // GET: Prediction/Time
////        [HttpGet]
////        public IActionResult Time()
////        {
////            // Return an empty form model. Only the fields used by the UI are important:
////            return View(new TimePredictionModel.ModelInput());
////        }

////        // POST: Prediction/Time
////        [HttpPost]
////        [ValidateAntiForgeryToken]
////        public IActionResult Time(TimePredictionModel.ModelInput input)
////        {
////            if (!ModelState.IsValid)
////                return View(input);

////            // Ensure vendor id string is not null (model expects a string)
////            input.Vendor_id = input.Vendor_id ?? string.Empty;

////            // Rate_code, Passenger_count and Trip_distance are numeric and will bind to the float properties.
////            // Clear fields that are not used so they won't accidentally contain values (optional)
////           // input.Payment_type = input.Payment_type ?? string.Empty;
////           // input.Fare_amount = 0f;
////            //input.Trip_time_in_secs = 0f;

////            // Predict using the generated TimePredictionModel helper
////            var result = TimePredictionModel.Predict(input);
////            ViewBag.Duration = result.Score;

////            return View(input);
////        }

////    }
////}

//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.ML;
//using Precub_Alexandra_Oana_Lab4.Models.History;
//using Precub_Alexandra_Oana_Lab4.Data;
//using static Precub_Alexandra_Oana_Lab4.PricePredictionModel;

//namespace Precub_Alexandra_Oana_Lab4.Controllers
//{
//    public class PredictionController : Controller
//    {
//        private readonly AppDbContext _context;

//        // Inject the DbContext so _context is defined and usable
//        public PredictionController(AppDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<IActionResult> Price(ModelInput input)
//        {
//            // Load the model
//            MLContext mlContext = new MLContext();
//            // Create prediction engine related to the loaded trained model
//            ITransformer mlModel =
//               mlContext.Model.Load(@"PricePredictionModel.mlnet", out var modelInputSchema);
//            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,
//               ModelOutput>(mlModel);
//            // Try model on sample data to predict fair price
//            ModelOutput result = predEngine.Predict(input);
//            ViewBag.Price = result.Score;

//            var history = new PredictionHistory
//            {
//                PassengerCount = input.Passenger_count,
//                TripTimeInSecs = input.Trip_time_in_secs,
//                TripDistance = input.Trip_distance,
//                PaymentType = input.Payment_type,
//                PredictedPrice = result.Score,
//                CreatedAt = DateTime.Now
//            };

//            _context.PredictionHistories.Add(history);
//            await _context.SaveChangesAsync();

//            return View(input);
//        }

//        // GET: Prediction/Time
//        [HttpGet]
//        public IActionResult Time()
//        {
//            // Return an empty form model. Only the fields used by the UI are important:
//            return View(new TimePredictionModel.ModelInput());
//        }

//        // POST: Prediction/Time
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Time(TimePredictionModel.ModelInput input)
//        {
//            if (!ModelState.IsValid)
//                return View(input);

//            // Ensure vendor id string is not null (model expects a string)
//            input.Vendor_id = input.Vendor_id ?? string.Empty;

//            // Predict using the generated TimePredictionModel helper
//            var result = TimePredictionModel.Predict(input);
//            ViewBag.Duration = result.Score;

//            return View(input);
//        }
//    }
//
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Precub_Alexandra_Oana_Lab4.Models.History;
using Precub_Alexandra_Oana_Lab4.Data;
using static Precub_Alexandra_Oana_Lab4.PricePredictionModel;

namespace Precub_Alexandra_Oana_Lab4.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        // Inject the DbContext so _context is defined and usable
        public PredictionController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Price()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Price(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create prediction engine related to the loaded trained model
            ITransformer mlModel =
               mlContext.Model.Load(@"PricePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput,
               ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score;

            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                Payment_type = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }

        // GET: Prediction/History
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(history);
        }

        // GET: Prediction/Time
        [HttpGet]
        public IActionResult Time()
        {
            // Return an empty form model. Only the fields used by the UI are important:
            return View(new TimePredictionModel.ModelInput());
        }

        // POST: Prediction/Time
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Time(TimePredictionModel.ModelInput input)
        {
            if (!ModelState.IsValid)
                return View(input);

            // Ensure vendor id string is not null (model expects a string)
            input.Vendor_id = input.Vendor_id ?? string.Empty;

            // Predict using the generated TimePredictionModel helper
            var result = TimePredictionModel.Predict(input);
            ViewBag.Duration = result.Score;

            return View(input);
        }
    }
}