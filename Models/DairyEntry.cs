using System.ComponentModel.DataAnnotations;

namespace DairyApp.Models
{
    public class DairyEntry
    {
        //[Key]- if u use id as a then u dont need key notations.
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter a Title!")]
        [StringLength(100, MinimumLength =3, ErrorMessage ="The Minimum lenght should be 3 and maximum 100.")]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty;
        [Required]
        public DateTime Created { get; set; } = DateTime.Now; 
    }
}
