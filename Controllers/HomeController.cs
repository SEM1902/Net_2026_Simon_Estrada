using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Net_2026_Simon_Estrada.Models;
using Net_2026_Simon_Estrada.Services;

namespace Net_2026_Simon_Estrada.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApiService _apiService;

        public HomeController(ILogger<HomeController> logger, IApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var signInRequest = new SignInRequest
                {
                    UserName = "sopscih",
                    Password = "dbfleetsapqa",
                    CompanyName = "SCI TEST",
                    AppTypeDescription = "Web",
                    ReCaptchaToken = null
                };

                var signInResponse = await _apiService.SignInAsync(signInRequest);

                if (signInResponse != null && signInResponse.Success)
                {
                    string token = signInResponse.Data.Token;
                    string companyId = "NQAwADIA"; // From API details

                    var companyResponse = await _apiService.GetCompanyAsync(token, companyId);
                    
                    if (companyResponse != null && companyResponse.Success)
                    {
                        ViewBag.CompanyData = companyResponse.Data;
                        return View();
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "Failed to load company data.";
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Authentication failed.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"An error occurred: {ex.Message}";
                _logger.LogError(ex, "Error fetching company data");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
