using Microsoft.AspNetCore.Mvc;
using QLDetaiNCKH.Models;
using QLDeTaiNCKH.Data;
using QLDeTaiNCKH.Models;
using System.Diagnostics;

namespace QLDeTaiNCKH.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
      
        private readonly AppDbContext _context;

      
        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        
        public IActionResult TestDB()
        {
            try
            {
               
                var count = _context.LinhVucs.Count();
                return Content($"KẾT NỐI THÀNH CÔNG! Có {count} lĩnh vực trong Database.");
            }
            catch (Exception ex)
            {
                
                return Content($"LỖI KẾT NỐI: {ex.Message} \n\n Chi tiết: {ex.InnerException?.Message}");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}