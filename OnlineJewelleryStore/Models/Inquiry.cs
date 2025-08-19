using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class Inquiry
{
    public int InquiryId { get; set; }

    public int? UserId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Subject is required")]
    [StringLength(150, ErrorMessage = "Subject cannot be longer than 150 characters")]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [StringLength(1000, ErrorMessage = "Message cannot be longer than 1000 characters")]
    public string? Message { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual UserRegMst? User { get; set; }
}
