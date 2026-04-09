using Microsoft.EntityFrameworkCore;
using DotNetProject.Api.Config;
using DotNetProject.Api.Models;

namespace DotNetProject.Api.Services
{
    public class UsersService
    {
        private readonly DataContext _context;

        public UsersService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Users>> GetUsers()
        {
            var usersList = await _context.users.ToListAsync();
            return usersList;
        }

        public async Task<Users> CreateUser(Users user)
        {
            _context.users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}