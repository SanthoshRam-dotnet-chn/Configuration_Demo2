//Inject Via IOptions<AppSettings>:
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;

namespace Configuration_Demo2.Controllers
{
    public class ConfigDemoController : Controller
    {
        private readonly AppSettings _settings;
        public ConfigDemoController(IOptions<AppSettings> options)
        {
            _settings = options.Value;
        }
        [HttpGet("settings")]
        public IActionResult GetSettings()
        {
            return Ok(_settings);
        }
    }
}
