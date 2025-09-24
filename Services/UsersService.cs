using Microsoft.EntityFrameworkCore;
using System;
using TSVNET.Configs;
using TSVNET.Models;

namespace TSVNET.Services
{
    public interface IUsersService
    {
        Task<List<User>> GetAllUsers(string? companyCode, int? pageNumber, int? pageSize);
        Task<User> CreateUser(User user);
    }

    public class UsersService: IUsersService
    {

        private readonly TsvDbContext _context;

        public UsersService(TsvDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsers(string? companyCode, int? pageNumber, int? pageSize)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(companyCode))
            {
                query = query.Where(u => u.CompanyCode == companyCode);
            }

            if (pageNumber.HasValue && pageSize.HasValue && pageNumber > 0 && pageSize > 0)
            {
                query = query
                    .Skip(((int)pageNumber - 1) * (int)pageSize)
                    .Take((int)pageSize);
            }

            return await query.ToListAsync();
        }

        public async Task<User> CreateUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}
