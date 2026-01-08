using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sakanapp.Models; // تأكد إن الاسم ده Sakanapp زي مشروعك

namespace Sakanapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly Db36834Context _context;

        public HomeController(Db36834Context context)
        {
            _context = context;
        }

        // 1. رسالة ترحيب بسيطة للتأكد إن السيرفر شغال
        // الرابط: GET: api/Home
        [HttpGet]
        public IActionResult GetWelcomeMessage()
        {
            return Ok(new
            {
                Message = "Welcome to Sakan App API",
                Status = "Running Live",
                ServerTime = DateTime.Now
            });
        }

        // 2. إحصائيات سريعة للداشبورد (Dashboard Stats)
        // الرابط: GET: api/Home/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetSystemStats()
        {
            // بنجيب أرقام حقيقية من الداتا بيز اللي لسه عاملينها
            var stats = new
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalProperties = await _context.Properties.CountAsync(),
                TotalUnits = await _context.Units.CountAsync(),
                ActiveBookings = await _context.TbBookings.CountAsync(b => b.Status == "Confirmed"),
                TotalRevenue = await _context.TbTransactions.SumAsync(t => t.Amount) // إجمالي الفلوس
            };

            return Ok(stats);
        }
    }
}