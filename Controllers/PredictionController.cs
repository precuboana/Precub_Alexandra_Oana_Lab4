//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.ML;
//using Precub_Alexandra_Oana_Lab4.Data;
//using Precub_Alexandra_Oana_Lab4.Models;
//using Precub_Alexandra_Oana_Lab4.Models.History;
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
//        public async Task<IActionResult> Dashboard()
//        {
//            // 1. Numărul total de predicții
//            var totalPredictions = await _context.PredictionHistories.CountAsync();
//            // 2. Preț mediu per tip de plată + număr de predicții per tip
//            var paymentTypeStats = await _context.PredictionHistories
//            .GroupBy(p => p.Payment_type)
//            .Select(g => new PaymentTypeStat
//            {
//                PaymentType = g.Key,
//                AveragePrice = g.Average(x => x.PredictedPrice),
//                Count = g.Count()
//            })
//            .ToListAsync();
//            // 3. Distribuția prețurilor pe intervale (buckets)
//            // Definim intervalele: 0-10, 10-20, 20-30, 30-50, >50 (exemplu)
//            var allPredictions = await _context.PredictionHistories
//            .Select(p => p.PredictedPrice)
//            .ToListAsync();
//            var buckets = new List<PriceBucketStat>
// {
// new PriceBucketStat { Label = "0 - 10" },
// new PriceBucketStat { Label = "10 - 20" },
// new PriceBucketStat { Label = "20 - 30" },
// new PriceBucketStat { Label = "30 - 50" },
// new PriceBucketStat { Label = "> 50" }
// };
//            foreach (var price in allPredictions)
//            {
//                if (price < 10)
//                    buckets[0].Count++;
//                else if (price < 20)
//                    buckets[1].Count++;
//                else if (price < 30)
//                    buckets[2].Count++;
//                else if (price < 50)
//                    buckets[3].Count++;
//                else
//                    buckets[4].Count++;
//            }
//            // 4. Construim ViewModel-ul
//            var vm = new DashboardViewModel
//            {
//                TotalPredictions = totalPredictions,
//                PaymentTypeStats = paymentTypeStats,
//                PriceBuckets = buckets
//            };
//            return View(vm);
//        }

//        // GET: Prediction/History
//        [HttpGet]
//        public async Task<IActionResult> History(
//            string? paymentType,
//            float? minPrice,
//            float? maxPrice,
//            DateTime? startDate,
//            DateTime? endDate,
//            string? sortOrder)
//        {
//            var query = _context.PredictionHistories.AsQueryable();

//            // Filtrare după tip plată
//            if (!string.IsNullOrEmpty(paymentType))
//            {
//                query = query.Where(p => p.Payment_type == paymentType);
//            }

//            // Filtrare după preț
//            if (minPrice.HasValue)
//            {
//                query = query.Where(p => p.PredictedPrice >= minPrice.Value);
//            }
//            if (maxPrice.HasValue)
//            {
//                query = query.Where(p => p.PredictedPrice <= maxPrice.Value);
//            }

//            // Filtrare după interval de date
//            if (startDate.HasValue)
//            {
//                query = query.Where(p => p.CreatedAt >= startDate.Value);
//            }
//            if (endDate.HasValue)
//            {
//                // Include toată ziua de final adăugând 1 zi și comparând cu <
//                var endDateInclusive = endDate.Value.Date.AddDays(1);
//                query = query.Where(p => p.CreatedAt < endDateInclusive);
//            }

//            // Sortare
//            query = sortOrder switch
//            {
//                "price_asc" => query.OrderBy(p => p.PredictedPrice),
//                "price_desc" => query.OrderByDescending(p => p.PredictedPrice),
//                "date_asc" => query.OrderBy(p => p.CreatedAt),
//                "date_desc" => query.OrderByDescending(p => p.CreatedAt),
//                _ => query.OrderByDescending(p => p.CreatedAt) // sortare default: cele mai recente primele
//            };

//            // Păstrează valorile curente în ViewBag pentru a le afișa în formular
//            ViewBag.CurrentPaymentType = paymentType;
//            ViewBag.CurrentMinPrice = minPrice;
//            ViewBag.CurrentMaxPrice = maxPrice;
//            ViewBag.CurrentStartDate = startDate?.ToString("yyyy-MM-dd");
//            ViewBag.CurrentEndDate = endDate?.ToString("yyyy-MM-dd");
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
using Precub_Alexandra_Oana_Lab4.Data;
using Precub_Alexandra_Oana_Lab4.Models;
using Precub_Alexandra_Oana_Lab4.Models.History;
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

        [HttpGet]
        public async Task<IActionResult> Dashboard(DateTime? fromDate, DateTime? toDate)
        {
            // base query filtered by optional dates
            var query = _context.PredictionHistories.AsQueryable();

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                query = query.Where(p => p.CreatedAt >= start);
            }

            if (toDate.HasValue)
            {
                // include the whole 'to' day by comparing with next day start
                var endExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(p => p.CreatedAt < endExclusive);
            }

            // 1. Numărul total de predicții (folosind query filtrat)
            var totalPredictions = await query.CountAsync();

            // 2. Preț mediu per tip de plată + număr de predicții per tip (folosind query)
            var paymentTypeStats = await query
                .GroupBy(p => p.Payment_type)
                .Select(g => new PaymentTypeStat
                {
                    PaymentType = g.Key,
                    AveragePrice = g.Average(x => x.PredictedPrice),
                    Count = g.Count()
                })
                .ToListAsync();

            // 3. Distribuția prețurilor pe intervale (buckets) - folosim lista de prețuri din query
            var allPredictions = await query
                .Select(p => p.PredictedPrice)
                .ToListAsync();

            var buckets = new List<PriceBucketStat>
            {
                new PriceBucketStat { Label = "0 - 10" },
                new PriceBucketStat { Label = "10 - 20" },
                new PriceBucketStat { Label = "20 - 30" },
                new PriceBucketStat { Label = "30 - 50" },
                new PriceBucketStat { Label = "> 50" }
            };

            foreach (var price in allPredictions)
            {
                if (price < 10)
                    buckets[0].Count++;
                else if (price < 20)
                    buckets[1].Count++;
                else if (price < 30)
                    buckets[2].Count++;
                else if (price < 50)
                    buckets[3].Count++;
                else
                    buckets[4].Count++;
            }

            // 4. Construim ViewModel-ul și setăm intervalul curent
            var vm = new DashboardViewModel
            {
                TotalPredictions = totalPredictions,
                PaymentTypeStats = paymentTypeStats,
                PriceBuckets = buckets,
                FromDate = fromDate,
                ToDate = toDate
            };

            return View(vm);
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