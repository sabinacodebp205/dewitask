using System.ComponentModel.DataAnnotations;

namespace Dewi.Areas.Admin.ViewModels.Employee
{
    public record UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [
            StringLength(20, ErrorMessage = "Name must be maxsimum 20 characters"),
            MinLength(3, ErrorMessage = "Name must be minimum 3 characters")
        ]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        [
           StringLength(20, ErrorMessage = "Surname must be maxsimum 20 characters"),
           MinLength(3, ErrorMessage = "Surname must be minimum 3 characters")
       ]
        public string Surname { get; set; }


        public int PositionID { get; set; }
        public string ImageUrl { get; set; }

        public IFormFile ImageFile { get; set; }
    }
}
