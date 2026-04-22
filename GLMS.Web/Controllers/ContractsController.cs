using GLMS.Web.Data;
using GLMS.Web.Models;
using GLMS.Web.Patterns.Factory;
using GLMS.Web.Patterns.Observer;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ContractStatusNotifier _notifier;
        private readonly LoggingObserver _loggingObserver;
        private readonly ExpiryAlertObserver _expiryAlertObserver;
        private readonly FileService _fileService;

        public ContractsController(
            ApplicationDbContext context,
            ContractStatusNotifier notifier,
            LoggingObserver loggingObserver,
            ExpiryAlertObserver expiryAlertObserver,
            FileService fileService)
        {
            _context = context;
            _notifier = notifier;
            _loggingObserver = loggingObserver;
            _expiryAlertObserver = expiryAlertObserver;
            _fileService = fileService;

            _notifier.Subscribe(_loggingObserver);
            _notifier.Subscribe(_expiryAlertObserver);
        }

        // GET: Contracts
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));

            return View(await query.ToListAsync());
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null) return NotFound();

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name");
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int clientId, DateTime startDate, DateTime endDate, ServiceLevel serviceLevel)
        {
            if (clientId == 0 || startDate == default || endDate == default)
            {
                ModelState.AddModelError("", "Please fill in all fields.");
                ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name");
                ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
                return View();
            }

            if (endDate <= startDate)
            {
                ModelState.AddModelError("", "End date must be after start date.");
                ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name");
                ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
                return View();
            }

            IContractFactory factory = serviceLevel switch
            {
                ServiceLevel.Premium => new PremiumContractFactory(),
                ServiceLevel.Express => new ExpressContractFactory(),
                _ => new StandardContractFactory()
            };

            var contract = factory.CreateContract(clientId, startDate, endDate);
            contract.ServiceLevel = serviceLevel;

            _context.Add(contract);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return NotFound();

            ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientId,StartDate,EndDate,Status,ServiceLevel")] Contract contract)
        {
            if (id != contract.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Contracts.FindAsync(id);
                    if (existing == null) return NotFound();

                    var oldStatus = existing.Status;

                    existing.ClientId = contract.ClientId;
                    existing.StartDate = contract.StartDate;
                    existing.EndDate = contract.EndDate;
                    existing.ServiceLevel = contract.ServiceLevel;
                    existing.Status = contract.Status;

                    await _context.SaveChangesAsync();

                    if (oldStatus != contract.Status)
                        _notifier.Notify(existing, oldStatus, contract.Status);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Contracts.Any(e => e.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null) return NotFound();

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract != null)
            {
                if (contract.ServiceRequests.Any())
                {
                    TempData["Error"] = "Cannot delete this contract because it has service requests linked to it.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Contracts/UploadAgreement
        [HttpPost]
        [Route("Contracts/UploadAgreement/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAgreement(int id, IFormFile agreementFile)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return NotFound();

            var (isValid, errorMessage) = _fileService.ValidateFile(agreementFile);
            if (!isValid)
            {
                TempData["Error"] = errorMessage;
                return RedirectToAction(nameof(Details), new { id });
            }

            if (!string.IsNullOrEmpty(contract.SignedAgreementPath))
                _fileService.DeleteFile(contract.SignedAgreementPath);

            contract.SignedAgreementPath = await _fileService.SaveFileAsync(agreementFile);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Agreement uploaded successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Contracts/DownloadAgreement/5
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementPath))
                return NotFound();

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", contract.SignedAgreementPath);
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return File(fileBytes, "application/pdf", Path.GetFileName(fullPath));
        }
    }
}