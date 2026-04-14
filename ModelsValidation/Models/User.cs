using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ModelsValidation.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        // Validation Annotations
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100,MinimumLength =3,ErrorMessage = "Name Should be betwwen 3 to 100 Charcter Only")]
        public string Name { get; set; }

        //[MaxLength(50,ErrorMessage ="Title Cannot be Exced More than 50 Charter")]
        //public string Tilte { get; set; }

        //[Range(18,60,ErrorMessage ="Age must be between 18 to 60")]
        //public int Age {  get; set; }

        //[RegularExpression(@"^[a-zA-Z\s]*$",ErrorMessage = "Only alphabetic characters are allowed.")]
        //public string FullName { get; set; }

        //[EmailAddress(ErrorMessage ="Invalid Email address format")]
        //public string Email { get; set; }

        //[Url(ErrorMessage ="Invalid URL Format")]
        //public string WebsiteUrl { get; set; }

        //public string Password { get; set; }

        //[Compare("Password", ErrorMessage = "Passwords do not match.")]
        //public string ComparePassword { get; set; }

        //[Phone(ErrorMessage ="Invalid Phone Number")]
        //public string PhoneNumber { get; set; }

        //[CreditCard(ErrorMessage ="Invalid Credit Card Number")]
        //public string CreditCardNumber { get; set; }

        //// Formatting Annotations

        //[DataType(DataType.Date)]
        //public DateTime DateOfBirth { get; set; }

        //[DataType(DataType.Currency)]
        //public decimal Fees { get; set; }

        //// Display and Metadata Annotations

        //[Display(Name = "Full Name")]
        //public string Name1 { get; set; }

        //[DisplayName("Student Name")]
        //public string StudentName { get; set; }

        //[ScaffoldColumn(false)]
        //public string PasswordNew { get; set; }
    }
}
