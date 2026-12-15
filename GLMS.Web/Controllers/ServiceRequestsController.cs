using GLMS.Web.ApiServices;
using GLMS.Web.Models;
using GLMS.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApiClient _apiClient;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(ApiClient apiClient, CurrencyService currencyService)
        {
            _apiClient = apiClient;
            _currencyService = currencyService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _apiClient.GetServiceRequestsAsync();
            return View(requests);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var request = await _apiClient.GetServiceRequestAsync(id.Value);
            if (request == null) return NotFound();
            return View(request);
        }

        public async Task<IActionResult> Create(int? contractId)
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            var contracts = await _apiClient.GetContractsAsync();
            ViewBag.ExchangeRate = rate;
            ViewBag.Contracts = new SelectList(contracts, "Id", "Id", contractId);
            ViewBag.SelectedContractId = contractId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ContractId,Description,CostUSD")] ServiceRequest serviceRequest,
            decimal exchangeRate)
        {
            if (ModelState.IsValid)
            {
                serviceRequest.ExchangeRateUsed = exchangeRate;
                serviceRequest.CostZAR = _currencyService.ConvertUsdToZar(
                    serviceRequest.CostUSD, exchangeRate);
                serviceRequest.CreatedAt = DateTime.UtcNow;

                var (success, error) = await _apiClient.CreateServiceRequestAsync(serviceRequest);
                if (!success)
                {
                    ModelState.AddModelError("", error);
                    await RepopulateViewBag(serviceRequest.ContractId);
                    return View(serviceRequest);
                }
                return RedirectToAction(nameof(Index));
            }

            await RepopulateViewBag(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var request = await _apiClient.GetServiceRequestAsync(id.Value);
            if (request == null) return NotFound();

            var contracts = await _apiClient.GetContractsAsync();
            ViewBag.Contracts = new SelectList(contracts, "Id", "Id", request.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(RequestStatus)));
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,ContractId,Description,CostUSD,CostZAR,ExchangeRateUsed,Status,CreatedAt")] ServiceRequest request)
        {
            if (id != request.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _apiClient.UpdateServiceRequestAsync(request);
                return RedirectToAction(nameof(Index));
            }

            var contracts = await _apiClient.GetContractsAsync();
            ViewBag.Contracts = new SelectList(contracts, "Id", "Id", request.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(RequestStatus)));
            return View(request);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var request = await _apiClient.GetServiceRequestAsync(id.Value);
            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _apiClient.DeleteServiceRequestAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetRate()
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            return Json(new { rate });
        }

        private async Task RepopulateViewBag(int contractId)
        {
            var rate = await _currencyService.GetUsdToZarRateAsync();
            var contracts = await _apiClient.GetContractsAsync();
            ViewBag.ExchangeRate = rate;
            ViewBag.Contracts = new SelectList(contracts, "Id", "Id", contractId);
        }
    }
}