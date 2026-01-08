using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sakanapp.Models;

namespace Sakanapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly Db36834Context _context;

        public BookingsController(Db36834Context context)
        {
            _context = context;
        }

        // 1. إنشاء حجز جديد
        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
        {
            // ... (نفس الكود القديم الخاص بالإنشاء) ...
            // تأكد إن الكود القديم موجود هنا، أنا هختصره عشان المساحة
            var unit = await _context.Units.Include(u => u.Property).FirstOrDefaultAsync(u => u.UnitId == request.UnitID);
            if (unit == null) return NotFound(new { message = "الوحدة غير موجودة" });

            if (unit.Property.OwnerId == request.TenantID) return BadRequest(new { message = "لا يمكن للمالك حجز وحدته" });

            var booking = new TbBooking
            {
                UnitId = request.UnitID,
                TenantId = request.TenantID,
                CheckInDate = DateTime.Now.AddDays(1),
                CheckOutDate = DateTime.Now.AddMonths(1),
                TotalPrice = unit.BasePrice,
                ServiceFee = unit.BasePrice * 0.10m,
                Status = "Pending", // الحالة المبدئية
                PaymentStatus = "Unpaid",
                CreatedAt = DateTime.Now,
                CancellationReason = ""
            };

            _context.TbBookings.Add(booking);
            await _context.SaveChangesAsync();
            return Ok(new { message = "تم إرسال الطلب", bookingId = booking.BookingId });
        }

        // 2. عرض الحجوزات
        [HttpGet("my-bookings/{userId}")]
        public async Task<IActionResult> GetMyBookings(int userId, string type)
        {
            if (type == "Owner")
            {
                var bookings = await _context.TbBookings
                    .Include(b => b.Unit).ThenInclude(u => u.Property)
                    .Include(b => b.Tenant)
                    .Where(b => b.Unit.Property.OwnerId == userId)
                    .OrderByDescending(b => b.CreatedAt)
                    .Select(b => new
                    {
                        b.BookingId,
                        PropertyName = b.Unit.Property.Title,
                        UnitType = b.Unit.UnitType,
                        TenantName = b.Tenant.FullName,
                        Price = b.TotalPrice,
                        Status = b.Status, // الحالة مهمة هنا
                        Date = b.CreatedAt
                    }).ToListAsync();
                return Ok(bookings);
            }
            else
            {
                var bookings = await _context.TbBookings
                    .Include(b => b.Unit).ThenInclude(u => u.Property)
                    .Where(b => b.TenantId == userId)
                    .OrderByDescending(b => b.CreatedAt)
                    .Select(b => new
                    {
                        b.BookingId,
                        PropertyName = b.Unit.Property.Title,
                        UnitType = b.Unit.UnitType,
                        Price = b.TotalPrice,
                        Status = b.Status,
                        Date = b.CreatedAt
                    }).ToListAsync();
                return Ok(bookings);
            }
        }

        // 3. تحديث حالة الحجز (الدالة الجديدة 🆕)
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusDto request)
        {
            var booking = await _context.TbBookings.FindAsync(request.BookingId);
            if (booking == null) return NotFound(new { message = "الحجز غير موجود" });

            // تحديث الحالة
            booking.Status = request.NewStatus; // Confirmed أو Rejected

            await _context.SaveChangesAsync();
            return Ok(new { message = "تم تغيير حالة الحجز بنجاح" });
        }
    }

    // DTOs
    public class BookingRequest
    {
        public int UnitID { get; set; }
        public int TenantID { get; set; }
    }

    public class UpdateStatusDto
    {
        public int BookingId { get; set; }
        public string NewStatus { get; set; }
    }
}