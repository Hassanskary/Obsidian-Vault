namespace DeliverApp.ViewModel
{
    public class SignUpVM
    {
        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [DataType(DataType.Password),Required]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password), Required,Compare("Password")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }

        [Display(Name ="Email Address")]
        [DataType(DataType.EmailAddress), Required]

        public string Email { get; set; }

        [Display(Name = "Address")]
        public string? Address  { get; set; }

        [Display(Name = "Phone Number")]
        public string Phone { get; set; }
    }
}
