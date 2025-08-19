using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class UserRegMst
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    [StringLength(50, ErrorMessage = "First Name cannot be longer than 50 characters")]
    public string Fname { get; set; } = null!;

    [Required(ErrorMessage = "Last Name is required")]
    [StringLength(50, ErrorMessage = "Last Name cannot be longer than 50 characters")]
    public string Lname { get; set; } = null!;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Mobile Number is required")]
    [RegularExpression(@"^\d{10,15}$", ErrorMessage = "Mobile Number must be between 10 to 15 digits")]
    public string? MobileNo { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(50, ErrorMessage = "City cannot be longer than 50 characters")]
    public string? City { get; set; }

    [Required(ErrorMessage = "State is required")]
    [StringLength(50, ErrorMessage = "State cannot be longer than 50 characters")]
    public string? State { get; set; }

    public string? ProfileImage { get; set; }

    public string? Role { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual ICollection<CartMst> CartMsts { get; set; } = new List<CartMst>();

    public virtual ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();

    public virtual ICollection<OrderMst> OrderMsts { get; set; } = new List<OrderMst>();
}
