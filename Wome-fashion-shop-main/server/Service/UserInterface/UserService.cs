using Microsoft.EntityFrameworkCore;
using server.Models.Entities;
using server.Service.UserInterface;
using System.Threading.Tasks;
using System.Data;
using server.Data;
using server.Models;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;

namespace server.Service
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<User?> GetUserByUsername(string username)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUser(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task UpdateUserDto(int id, UpdateUserDto updateUserDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            if (!string.IsNullOrEmpty(updateUserDto.Fullname))
                user.FullName = updateUserDto.Fullname;

            if (!string.IsNullOrEmpty(updateUserDto.Address))
                user.Address = updateUserDto.Address;

            if (!string.IsNullOrEmpty(updateUserDto.Phone))
                user.Phone = updateUserDto.Phone;

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            if (!PasswordHasher.VerifyPassword(oldPassword, user.Password))
                return false;

            user.Password = PasswordHasher.HashPassword(newPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUserCountByRoleAsync(DateTime? fromDate, 
                                                       DateTime? toDate)
        {
            return await _context.Users
                            .Where(u => u.Role == "User"
                                && u.CreatedAt >= fromDate
                                && u.CreatedAt <= toDate)
                            .CountAsync();
        }
    }
}
