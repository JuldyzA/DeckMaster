using DeckMaster.Data;
using DeckMaster.Models;
using DeckMaster.Repositories;
using DeckMaster.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RolesDemo.Models;

namespace DeckMaster.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ProductRepo _productRepo;
        private readonly UserManager<IdentityUser> _userManager;

        public ShopController(ApplicationDbContext context, ProductRepo productRepo, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _productRepo = productRepo;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            IEnumerable<ProductVM> products = _productRepo.GetAllProducts();

            return View("Index", products);
        }

        // POST: /Shop/SavePayPalTransaction
        [HttpPost]
        [Authorize]
       
        public async Task<IActionResult> SavePayPalTransaction([FromBody] SavePayPalTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // prevent duplicates (PayPal can retry)
            var existing = await _context.PayPalTransactions
                .FirstOrDefaultAsync(t => t.PayPalCaptureId == dto.PayPalCaptureId);

            if (existing != null)
                return Ok(new { id = existing.Id });

            var userId = _userManager.GetUserId(User);

            var tx = new PayPalTransaction
            {
                PayPalOrderId = dto.PayPalOrderId,
                PayPalCaptureId = dto.PayPalCaptureId,
                Amount = dto.Amount,
                Currency = dto.Currency,
                PayerEmail = dto.PayerEmail,
                PayerName = dto.PayerName,
                PaidAtUtc = dto.PaidAtUtc.HasValue
                            ? DateTime.SpecifyKind(dto.PaidAtUtc.Value, DateTimeKind.Utc)
                            : DateTime.UtcNow,
                MethodOfPayment = string.IsNullOrWhiteSpace(dto.MethodOfPayment) ? "paypal" : dto.MethodOfPayment,
                Status = dto.Status,
                AppUserId = userId
            };

            _context.PayPalTransactions.Add(tx);
            await _context.SaveChangesAsync();

            // Return DB id so JS can redirect to confirmation page
            return Ok(new { id = tx.Id });
        }


        [Authorize]
        public async Task<IActionResult> PayPalConfirmation(int id)
        {
            var tx = await _context.PayPalTransactions.FirstOrDefaultAsync(t => t.Id == id);
            if (tx == null)
            {
                TempData["Message"] = "danger|Transaction not found.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Message"] = "success|Payment completed successfully!";
            return View(tx);
        }


        [Authorize(Roles = "Manager")]
        //public async Task<IActionResult> Transactions()
        //{
        //    var list = await _context.PayPalTransactions
        //        .OrderByDescending(t => t.PaidAtUtc)
        //        .ToListAsync();

        //    return View(list);
        //}

        public async Task<IActionResult> Transactions(string sortOrder, string searchString, int? pageNumber)
        {
            // Determine next sort directions for each column
            ViewBag.DateSortParm = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            ViewBag.AmountSortParm = sortOrder == "amount_asc" ? "amount_desc" : "amount_asc";
            //search
            ViewBag.CurrentFilter = searchString;

            ViewBag.CurrentSort = sortOrder;
            int pageSize = 5;                  
            int currentPage = pageNumber ?? 1;

            var query = _context.PayPalTransactions.AsQueryable();

            // Search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.PayerEmail != null && p.PayerEmail.Contains(searchString));
            }

            switch (sortOrder)
            {
            case "date_asc":
                query = query.OrderBy(t => t.PaidAtUtc);
                break;
            case "date_desc":
                query = query.OrderByDescending(t => t.PaidAtUtc);
                break;
            case "amount_asc":
                query = query.OrderBy(t => (double)t.Amount);
                break;
            case "amount_desc":
                query = query.OrderByDescending(t => (double)t.Amount);
                break;
            default:
                query = query.OrderBy(t => t.PaidAtUtc);
                break;
            }

            // Pagination
            return View(PaginatedList<PayPalTransaction>.Create(
                await query.ToListAsync(), pageNumber ?? 1, pageSize
                        ));
        }
    }
}
