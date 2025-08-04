using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<User>, int)> GetUsersAsync(int pageNumber, int pageSize, string? sortBy, bool descending, string? filter)
        {
            
            IQueryable<User> query = _context.Users;

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query = query.Where(u => u.Name.ToLower().Contains(filter.ToLower()) || u.Email.ToLower().Contains(filter.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(sortBy) && (sortBy.ToLower() == "id" || sortBy.ToLower() == "name"))
            {
 
                switch (sortBy.ToLower())
                {
                    case "id":
                        query = descending ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id);
                        break;
                    case "name":
                        query = descending ? query.OrderByDescending(u => u.Name) : query.OrderBy(u => u.Name);
                        break;
                }
            }

            int total = await query.CountAsync();
            var users = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (users, total);
        }
    }
}
