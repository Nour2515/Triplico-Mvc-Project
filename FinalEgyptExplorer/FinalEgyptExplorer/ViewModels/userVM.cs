using System.ComponentModel.DataAnnotations;

namespace FinalEgyptExplorer.ViewModels
{
    public class userVM
    {
        
        public int Id { get; set; }
        [Required]
        public string F_Name { get; set; }
        [Required]
        public string L_Name { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
