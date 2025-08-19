using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class OrderMst
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime? OrderDate { get; set; }

    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(100, ErrorMessage = "Full Name cannot be longer than 100 characters")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters")]
    public string Address { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [StringLength(50, ErrorMessage = "City cannot be longer than 50 characters")]
    public string City { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public virtual ICollection<OrderDetailsMst> OrderDetailsMsts { get; set; } = new List<OrderDetailsMst>();

    public virtual UserRegMst User { get; set; } = null!;
}
