using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class StoneMst
{
    public int StoneId { get; set; }

    [Required(ErrorMessage = "Style Code is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Style Code")]
    public int? StyleCode { get; set; }

    [Required(ErrorMessage = "Stone Name is required")]
    [StringLength(100, ErrorMessage = "Stone Name cannot be longer than 100 characters")]
    public string? StoneName { get; set; }

    [Required(ErrorMessage = "Stone Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
    public string? StoneDescription { get; set; }

    [Required(ErrorMessage = "Stone Quality is required")]
    public string? StoneQuality { get; set; }

    [Required(ErrorMessage = "Stone Weight is required")]
    public string? StoneWeight { get; set; }

    [Required(ErrorMessage = "Stone Size is required")]
    public string? StoneSize { get; set; }

    [Required(ErrorMessage = "Stone Coloe is required")]
    public string? StoneColor { get; set; }

    [Required(ErrorMessage = "Stone Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Stone Price must be greater than zero")]
    public decimal? StoneAmt { get; set; }

    public string? StoneImg { get; set; }

    public virtual ItemMst? StyleCodeNavigation { get; set; }
}
