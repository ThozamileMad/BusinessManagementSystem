using BusinessManagementSystem.Data;
using BusinessManagementSystem.Models;
using BusinessManagementSystem.Models.Entities;
using BusinessManagementSystem.Models.ViewModels.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BusinessManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegistrationFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == vm.Email);
            if (existingUser != null)
            {
                return Conflict();
            }

            var business = new Business
            {
                BusinessName = vm.BusinessName,
                PhoneNumber = vm.PhoneNumber
            };

            var user = new User
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                PasswordHash = vm.Password
            };

            int roleId = await _context.Roles
                            .Where(r => r.Name == "Owner")
                            .Select(r => r.Id)
                            .FirstOrDefaultAsync();

            if (roleId == 0)
            {
                return View(vm);
            }

            var userOrganization = new UserOrganization
            {
                Business = business,
                User = user,
                RoleId = roleId,
            };

            _context.Businesses.Add(business);
            _context.Users.Add(user);
            _context.UserOrganizations.Add(userOrganization);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Login));
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == vm.Email);

            if (user == null)
            {
                return NotFound();
            }

            if (user.PasswordHash != vm.Password)
            {
                return Unauthorized();
            }

            return RedirectToAction(nameof(DashboardController.Index), "Dashboard");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}