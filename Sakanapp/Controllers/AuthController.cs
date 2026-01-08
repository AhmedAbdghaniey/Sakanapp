using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sakanapp.Models;

namespace Sakanapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Db36834Context _context;

        public AuthController(Db36834Context context)
        {
            _context = context;
        }

        // 1. تسجيل الدخول (موجودة من قبل)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.PasswordHash == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "خطأ في الإيميل أو كلمة المرور" });
            }

            return Ok(new
            {
                userId = user.UserId,
                fullName = user.FullName,
                userType = user.UserType,
                email = user.Email
            });
        }

        // 2. إنشاء حساب جديد (الجديدة)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // نتأكد إن الإيميل مش موجود قبل كده
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "هذا البريد الإلكتروني مسجل بالفعل" });
            }

            // إنشاء مستخدم جديد
            var newUser = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = request.Password, // في الواقع المفروض نشفر الباسورد
                PhoneNumber = request.PhoneNumber,
                UserType = request.UserType, // Tenant أو Owner
                CreatedAt = DateTime.Now,
                IsVerified = true // هنفعله مؤقتاً للتسهيل
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم إنشاء الحساب بنجاح", userId = newUser.UserId });
        }
    }

    // Models for Requests
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int PhoneNumber { get; set; }
        public string UserType { get; set; } // "Tenant" or "Owner"
    }
}