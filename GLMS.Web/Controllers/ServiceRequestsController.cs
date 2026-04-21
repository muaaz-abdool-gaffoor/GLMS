using GLMS.Web.Data;
using GLMS.Web.Models;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ContractValidationService _validationService;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(
            ApplicationDbContext context,
            ContractValidationService validationService,
            CurrencyService currencyService)
        {
            _context = context;
            _validationService = validationService;
            _currencyService = currencyService;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .ToListAsync();

            return View(requests);
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c!.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        public async Task<IActionResult> Create(int? contractId)
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            ViewBag.ExchangeRate = rate;
            ViewBag.Contracts = new SelectList(
                _context.Contracts.Include(c => c.Client),
                "Id", "Id", contractId);
            ViewBag.SelectedContractId = contractId;
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ContractId,Description,CostUSD")] ServiceRequest serviceRequest,
            decimal exchangeRate)
        {
            // Load contract to validate
            var contract = await _context.Contracts.FindAsync(serviceRequest.ContractId);
            if (contract == null)
            {
                ModelState.AddModelError("", "Contract not found.");
                await RepopulateViewBag(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            // Strategy pattern validation
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);
            if (!isValid)
            {
                ModelState.AddModelError("", errorMessage);
                await RepopulateViewBag(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            if (ModelState.IsValid)
            {
                serviceRequest.ExchangeRateUsed = exchangeRate;
                serviceRequest.CostZAR = _currencyService.ConvertUsdToZar(
                    serviceRequest.CostUSD, exchangeRate);
                serviceRequest.CreatedAt = DateTime.UtcNow;

                _context.Add(serviceRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await RepopulateViewBag(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest == null) return NotFound();

            ViewBag.Contracts = new SelectList(
                _context.Contracts.Include(c => c.Client),
                "Id", "Id", serviceRequest.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(RequestStatus)));
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,ContractId,Description,CostUSD,CostZAR,ExchangeRateUsed,Status,CreatedAt")] ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ServiceRequests.Any(e => e.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Contracts = new SelectList(
                _context.Contracts, "Id", "Id", serviceRequest.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(RequestStatus)));
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest != null)
            {
                _context.ServiceRequests.Remove(serviceRequest);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/GetRate
        public async Task<IActionResult> GetRate()
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            return Json(new { rate });
        }

        private async Task RepopulateViewBag(int contractId)
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            ViewBag.ExchangeRate = rate;
            ViewBag.Contracts = new SelectList(
                _context.Contracts.Include(c => c.Client),
                "Id", "Id", contractId);
        }
    }
}