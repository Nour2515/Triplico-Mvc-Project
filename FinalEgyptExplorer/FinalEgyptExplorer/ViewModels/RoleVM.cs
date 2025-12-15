using System.ComponentModel.DataAnnotations;

namespace FinalEgyptExplorer.ViewModels
{
    public class RoleVM
    {
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }
    }
}
