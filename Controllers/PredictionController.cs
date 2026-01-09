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
//        [HttpGet]
//        public IActionResult Price()
//        {
//            return View();
//        }

//        [HttpPost]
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
//                Payment_type = input.Payment_type,
//                PredictedPrice = result.Score,
//                CreatedAt = DateTime.Now
//            };

//            _context.PredictionHistories.Add(history);
//            await _context.SaveChangesAsync();

//            return View(input);
//        }


//        [HttpGet]
//        public async Task<IActionResult> History(
//        string? paymentType,
//        float? minPrice,
//        float? maxPrice,
//        string? sortOrder)
//        {
//            var query = _context.PredictionHistories.AsQueryable();
//            if (!string.IsNullOrEmpty(paymentType))
//            {
//                query = query.Where(p => p.Payment_type == paymentType);
//            }
//            if (minPrice.HasValue)
//            {
//                query = query.Where(p => p.PredictedPrice >= minPrice.Value);
//            }
//            if (maxPrice.HasValue)
//            {
//                query = query.Where(p => p.PredictedPrice <= maxPrice.Value);
//            }
//            query = sortOrder switch
//            {
//                "price_asc" => query.OrderBy(p => p.PredictedPrice),
//                "price_desc" => query.OrderByDescending(p => p.PredictedPrice),
//                _ => query.OrderBy(p => p.PredictedPrice) //sortare default
//            };

//            ViewBag.CurrentPaymentType = paymentType;
//            ViewBag.CurrentMinPrice = minPrice;
//            ViewBag.CurrentMaxPrice = maxPrice;
//            ViewBag.CurrentSortOrder = sortOrder;
//            var result = await query.ToListAsync();
//            return View(result);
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
//}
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
        public async Task<IActionResult> History(
            string? paymentType,
            float? minPrice,
            float? maxPrice,
            DateTime? startDate,
            DateTime? endDate,
            string? sortOrder)
        {
            var query = _context.PredictionHistories.AsQueryable();

            // Filtrare după tip plată
            if (!string.IsNullOrEmpty(paymentType))
            {
                query = query.Where(p => p.Payment_type == paymentType);
            }

            // Filtrare după preț
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice <= maxPrice.Value);
            }

            // Filtrare după interval de date
            if (startDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                // Include toată ziua de final adăugând 1 zi și comparând cu <
                var endDateInclusive = endDate.Value.Date.AddDays(1);
                query = query.Where(p => p.CreatedAt < endDateInclusive);
            }

            // Sortare
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.PredictedPrice),
                "price_desc" => query.OrderByDescending(p => p.PredictedPrice),
                "date_asc" => query.OrderBy(p => p.CreatedAt),
                "date_desc" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt) // sortare default: cele mai recente primele
            };

            // Păstrează valorile curente în ViewBag pentru a le afișa în formular
            ViewBag.CurrentPaymentType = paymentType;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;
            ViewBag.CurrentStartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentEndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.CurrentSortOrder = sortOrder;

            var result = await query.ToListAsync();
            return View(result);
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