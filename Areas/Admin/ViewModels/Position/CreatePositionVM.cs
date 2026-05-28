using System.ComponentModel.DataAnnotations;

namespace Dewi.Areas.Admin.ViewModels.Position
{
    public record CreatePositionVM
    {
        [Required(ErrorMessage ="Name is required")]
        [
            StringLength(30, ErrorMessage ="Name must be maxsimum 30 characters"),
            MinLength(3, ErrorMessage ="Name must be minimum 3 characters")
        ]
        public string Name { get; set; }
        
    }
}
