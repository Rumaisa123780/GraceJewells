using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class GoldMst
{
    public int GoldId { get; set; }

    [Required(ErrorMessage = "Style Code is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Style Code must be a positive number")]
    public int? StyleCode { get; set; }

    [Required(ErrorMessage = "Gold Name is required")]
    [StringLength(100, ErrorMessage = "Gold Name cannot be longer than 100 characters")]
    public string? GoldName { get; set; }

    [Required(ErrorMessage = "Gold Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
    public string? GoldDescription { get; set; }

    [Required(ErrorMessage = "Gold Carat is required")]
    [StringLength(50, ErrorMessage = "Gold Carat info cannot be longer than 50 characters")]
    public string? GoldCarat { get; set; }

    [Required(ErrorMessage = "Gold Weight is required")]
    [StringLength(50, ErrorMessage = "Gold Weight info cannot be longer than 50 characters")]
    public string? GoldWeight { get; set; }

    [Required(ErrorMessage = "Gold Purity is required")]
    [StringLength(50, ErrorMessage = "Gold Purity info cannot be longer than 50 characters")]
    public string? GoldPurity { get; set; }

    [Required(ErrorMessage = "Gold Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
    public decimal? GoldAmt { get; set; }

    public string? GoldImg { get; set; }

    public virtual ItemMst? StyleCodeNavigation { get; set; }
}
