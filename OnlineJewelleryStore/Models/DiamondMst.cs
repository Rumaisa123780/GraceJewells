using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class DiamondMst
{
    public int DimId { get; set; }

    [Required(ErrorMessage = "Style Code is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Style Code must be a positive number")]
    public int? StyleCode { get; set; }

    [Required(ErrorMessage = "Diamond Name is required")]
    [StringLength(100, ErrorMessage = "Diamond Name cannot be longer than 100 characters")]
    public string? DimName { get; set; }

    [Required(ErrorMessage = "Diamond Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
    public string? DimDescription { get; set; }

    [Required(ErrorMessage = "Diamond Carat is required")]
    [StringLength(50, ErrorMessage = "Diamond Carat info cannot be longer than 50 characters")]
    public string? DimCrt { get; set; }

    [Required(ErrorMessage = "Diamond Size is required")]
    [StringLength(50, ErrorMessage = "Diamond Size info cannot be longer than 50 characters")]
    public string? DimSize { get; set; }

    [Required(ErrorMessage = "Diamond Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
    public decimal? DimAmt { get; set; }

    [Required(ErrorMessage = "Diamond Quality is required")]
    [StringLength(50, ErrorMessage = "Diamond Quality cannot be longer than 50 characters")]
    public string? DimQlty { get; set; }

    [Required(ErrorMessage = "Diamond Type is required")]
    [StringLength(50, ErrorMessage = "Diamond Type cannot be longer than 50 characters")]
    public string? DimType { get; set; }

    [Required(ErrorMessage = "Diamond Sub-Type is required")]
    [StringLength(50, ErrorMessage = "Diamond Sub-Type cannot be longer than 50 characters")]
    public string? DimSubType { get; set; }

    [Required(ErrorMessage = "Diamond Weight is required")]
    [StringLength(50, ErrorMessage = "Diamond Weight info cannot be longer than 50 characters")]
    public string? DimWeight { get; set; }

    public string? DimImg { get; set; }

    public virtual ItemMst? StyleCodeNavigation { get; set; }
}
