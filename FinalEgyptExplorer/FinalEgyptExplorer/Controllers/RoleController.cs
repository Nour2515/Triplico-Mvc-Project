using FinalEgyptExplorer.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalEgyptExplorer.Controllers
{
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole<int>> roleManager;

        public RoleController(RoleManager<IdentityRole<int>> roleManager)
        {
            this.roleManager = roleManager;
        }

        public IActionResult AddRole()
        { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveRole(RoleVM roleViewModel)
        {
            if (ModelState.IsValid)
            {
                // ✅ استخدم IdentityRole<int> هنا
                IdentityRole<int> role = new IdentityRole<int>();
                role.Name = roleViewModel.RoleName;

                IdentityResult result = await roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    ViewBag.sucess = true;
                    return View("AddRole");
                }

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View("AddRole", roleViewModel);
        }
    }
}
