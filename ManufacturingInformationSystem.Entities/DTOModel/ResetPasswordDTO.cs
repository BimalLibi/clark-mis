using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManufacturingInformationSystem.Entities.DTOModel
{
    public class ResetPasswordDTO
    {
        //public Guid Id { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name="New Password")]
        [RegularExpression(@".*[0-9].*", ErrorMessage = "Password should contain a number.")]
        public string NewPassword { get; set; }
        [Required]
        [Compare("NewPassword",ErrorMessage = ("Password do not match"))]
        [Display(Name = "Confirm Password")]
        public string Confirmed { get; set; }
    }
}
