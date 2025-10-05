using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MMTrips.Core;

namespace MMTrips.Repo
{
    public class AccountRepository : IAccountRepository 
    {
        private readonly TripDBContext _context;

        public AccountRepository(TripDBContext context)
        {
            _context = context;
        }

        public bool Register(AspNetUser user, string password)
        {
            try
            {
                user.Id = Guid.NewGuid().ToString();
                user.UserName = user.Email;
                user.PasswordHash = PasswordHasher.HashPassword(password);

                _context.AspNetUsers.Add(user);
                _context.SaveChanges();

                // Assign default role (make sure RoleId exists in DB!)
                var uRole = new UserRole { UserId = user.Id, RoleId = "3" };
                _context.UserRoles.Add(uRole);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Registration failed: " + ex.InnerException?.Message ?? ex.Message);
                return false;
            }
        }
    }
}
