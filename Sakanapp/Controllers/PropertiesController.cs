using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sakanapp.Models;

namespace Sakanapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertiesController : ControllerBase
    {
        private readonly Db36834Context _context;

        public PropertiesController(Db36834Context context)
        {
            _context = context;
            // زيادة وقت الانتظار لتجنب Timeout
            _context.Database.SetCommandTimeout(180);
        }

        // 1. جلب كل العقارات
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Property>>> GetProperties()
        {
            return await _context.Properties
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        // 2. جلب عقارات المالك
        [HttpGet("my-properties/{ownerId}")]
        public async Task<ActionResult<IEnumerable<Property>>> GetMyProperties(int ownerId)
        {
            return await _context.Properties
                .Where(p => p.OwnerId == ownerId)
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        // 3. تفاصيل العقار (مهم جداً للشات والحجز)
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProperty(int id)
        {
            var property = await _context.Properties
                .Where(p => p.PropertyId == id)
                .Select(p => new
                {
                    p.PropertyId,
                    p.Title,
                    p.Description,
                    p.Address,
                    p.City,
                    // بنرجع رقم المالك عشان الشات يشتغل
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner != null ? p.Owner.FullName : "غير معروف",
                    // بنرجع الوحدات عشان الحجز يشتغل
                    Units = _context.Units.Where(u => u.PropertyId == id).ToList()
                })
                .FirstOrDefaultAsync();

            if (property == null) return NotFound();
            return property;
        }

        // 4. إضافة عقار (مع الترقيم اليدوي)
        [HttpPost("create")]
        public async Task<ActionResult<Property>> CreateProperty([FromBody] CreatePropertyDto request)
        {
            try
            {
                // أ) حساب ID العقار يدوياً
                int nextPropId = 1;
                if (await _context.Properties.AnyAsync())
                    nextPropId = await _context.Properties.MaxAsync(p => p.PropertyId) + 1;

                // ب) حساب ID الوحدة يدوياً
                int nextUnitId = 1;
                if (await _context.Units.AnyAsync())
                    nextUnitId = await _context.Units.MaxAsync(u => u.UnitId) + 1;

                // ج) تجهيز العقار
                var property = new Property
                {
                    PropertyId = nextPropId,
                    OwnerId = request.OwnerId,
                    Title = request.Title,
                    Description = request.Description,
                    City = request.City,
                    Address = request.Address,
                    PropertyType = "Apartment",
                    CreatedAt = DateTime.Now,
                    IsVerified = true,
                    IsDeleted = false
                };

                // د) تجهيز الوحدة
                var unit = new Unit
                {
                    UnitId = nextUnitId,
                    PropertyId = nextPropId,
                    UnitType = request.UnitType,
                    BasePrice = request.Price,
                    BedCount = request.BedCount,
                    BathroomCount = request.BathroomCount,
                    MaxTenant = request.MaxTenants,
                    IsActive = true,
                    IsDeleted = false
                };

                // هـ) الحفظ في الذاكرة ثم الداتا بيز مرة واحدة
                _context.Properties.Add(property);
                _context.Units.Add(unit);

                await _context.SaveChangesAsync();

                return Ok(new { message = "تم إضافة العقار والوحدة بنجاح", propertyId = property.PropertyId });
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(new { message = "فشل الحفظ: " + msg });
            }
        }
    }

    public class CreatePropertyDto
    {
        public int OwnerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string UnitType { get; set; }
        public int BedCount { get; set; }
        public int BathroomCount { get; set; }
        public int MaxTenants { get; set; }
        public List<int> AmenityIds { get; set; }
    }
}