

using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Old Password")]
        public string OldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [NotEqualTo("OldPassword", ErrorMessage = "Your new password cannot be the same as your old password.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password does not meet requirements.")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Retype Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords don't match.")]
        public string RetypePassword { get; set; }
    }


    public class NotEqualToAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public NotEqualToAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Get the property info of the comparison property (e.g., OldPassword)
            var property = validationContext.ObjectType.GetProperty(_comparisonProperty);

            if (property == null)
                throw new ArgumentException("Property with this name not found");

            var comparisonValue = property.GetValue(validationContext.ObjectInstance);

            // Check if the values are equal
            if (value != null && value.Equals(comparisonValue))
            {
                return new ValidationResult(ErrorMessage ?? $"The value cannot be the same as {_comparisonProperty}.");
            }

            return ValidationResult.Success;
        }
    }
}
