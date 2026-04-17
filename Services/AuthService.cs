using CustomerManagement.DTOs;
using CustomerManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CustomerManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        public AuthService(AppDbContext context, IConfiguration configuration, IMemoryCache cache)
        {
            _context = context;
            _configuration = configuration;
            _cache = cache;
        }
        public async Task<string> LoginAsync(LoginDto loginDto)
        {
            // 1. Tìm user theo username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginDto.Username);

            // 2. Kiểm tra: Nếu không tìm thấy User HOẶC Mật khẩu không khớp
            // Dùng BCrypt.Verify để so sánh mật khẩu nhập vào và Hash trong DB
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
            {
                return null;
            }

            // --- GIỮ NGUYÊN LOGIC CŨ ---

            // 3. Requirement: Cache customers ngay khi Login
            var customers = await _context.Customers.Where(c => c.Username == user.Username).ToListAsync();
            _cache.Set($"customers_{user.Username}", customers, TimeSpan.FromSeconds(30));

            // 4. Tạo Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            // 1. Check user tồn tại
            if (await _context.Users.AnyAsync(u => u.Username == registerDto.Username))
                return false; // Username đã tồn tại

            // 2. Hash Password (Mã hóa)
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // 3. Tạo User mới
            var user = new User
            {
                Username = registerDto.Username,
                Password = passwordHash, // Lưu hash, KHÔNG lưu plain text
                FullName = registerDto.FullName,
                DateOfBirth = registerDto.DateOfBirth
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
