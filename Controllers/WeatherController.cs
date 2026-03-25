using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WeatherApp.Services;

namespace WeatherApp.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = await _weatherService.GetWeatherAsync("Moscow");
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Refresh()
        {
            var viewModel = await _weatherService.GetWeatherAsync("Moscow");
            return PartialView("_WeatherWidget", viewModel);
        }
    }
}