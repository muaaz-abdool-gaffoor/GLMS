using GLMS.Web.ApiServices;
using GLMS.Web.Models;
using GLMS.Web.Patterns.Factory;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApiClient _apiClient;
        private readonly FileService _fileService;

        public ContractsController(ApiClient apiClient, FileService fileService)
        {
            _apiClient = apiClient;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var contracts = await _apiClient.GetContractsAsync(startDate, endDate, status);

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));

            return View(contracts);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _apiClient.GetContractAsync(id.Value);
            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Create()
        {
            var clients = await _apiClient.GetClientsAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "Name");
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int clientId, DateTime startDate, DateTime endDate, ServiceLevel serviceLevel)
        {
            if (clientId == 0 || startDate == default || endDate == default)
            {
                ModelState.AddModelError("", "Please fill in all fields.");
                var clients = await _apiClient.GetClientsAsync();
                ViewBag.Clients = new SelectList(clients, "Id", "Name");
                ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
                return View();
            }

            if (endDate <= startDate)
            {
                ModelState.AddModelError("", "End date must be after start date.");
                var clients = await _apiClient.GetClientsAsync();
                ViewBag.Clients = new SelectList(clients, "Id", "Name");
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

            await _apiClient.CreateContractAsync(contract);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _apiClient.GetContractAsync(id.Value);
            if (contract == null) return NotFound();

            var clients = await _apiClient.GetClientsAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "Name", contract.ClientId);
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientId,StartDate,EndDate,Status,ServiceLevel")] Contract contract)
        {
            if (id != contract.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _apiClient.UpdateContractAsync(contract);
                return RedirectToAction(nameof(Index));
            }

            var clients = await _apiClient.GetClientsAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "Name", contract.ClientId);
            ViewBag.ServiceLevels = new SelectList(Enum.GetValues(typeof(ServiceLevel)));
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contract);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _apiClient.GetContractAsync(id.Value);
            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _apiClient.DeleteContractAsync(id);
            if (!success)
                TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Route("Contracts/UploadAgreement/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAgreement(int id, IFormFile agreementFile)
        {
            var contract = await _apiClient.GetContractAsync(id);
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
            await _apiClient.UpdateContractAsync(contract);

            TempData["Success"] = "Agreement uploaded successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _apiClient.GetContractAsync(id);
            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementPath))
                return NotFound();

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", contract.SignedAgreementPath);
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            return File(fileBytes, "application/pdf", Path.GetFileName(fullPath));
        }
    }
}