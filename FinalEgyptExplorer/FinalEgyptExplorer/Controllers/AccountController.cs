using FinalEgyptExplorer.Entities;
using FinalEgyptExplorer.IRepo;
using FinalEgyptExplorer.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinalEgyptExplorer.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IUserRepo userRepo;

        public AccountController
            (UserManager<User> userManager, SignInManager<User> signInManager, RoleManager<IdentityRole<int>> roleManager, IUserRepo userRepo)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            _roleManager = roleManager;
            this.userRepo = userRepo;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegisterVm registerVm)
        {
            if (ModelState.IsValid)
            {
                User user = new User();
                user.Email = registerVm.Email;
                user.UserName = registerVm.UserName;
                user.F_Name = registerVm.FirstName;
                user.L_Name = registerVm.LastName;



                IdentityResult result =
                    await userManager.CreateAsync(user, registerVm.Password);
                if (result.Succeeded)
                {
                    //await userManager.AddToRoleAsync(user, "Admin");
                    List<User> users = userRepo.GetAll().ToList();
                    if (users.Count == 1)
                    {
                        IdentityRole<int> identityRole = new IdentityRole<int>();
                        identityRole.Name = "Admin";
                        await _roleManager.CreateAsync(identityRole);
                        await userManager.AddToRoleAsync(user, "Admin");

                    }
                    await userManager.AddClaimAsync(user, new Claim("FirstName", user.F_Name));
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View("Register", registerVm);
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LoginAsync(loginVM loginVM)
        {
            if (ModelState.IsValid == true)
            {
                //check found 
                User user =
                    await userManager.FindByNameAsync(loginVM.UserName);
                if (user != null)
                {
                    bool found =
                         await userManager.CheckPasswordAsync(user, loginVM.Password);
                    if (found == true)
                    {
                        await signInManager.SignInAsync(user, loginVM.RememberMe);
                       
                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Invalid username or password.");
            }
            return View(loginVM);
        }

        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");

        }

    }
}
