using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class ItemMst
{
    public int StyleCode { get; set; }

    [Required(ErrorMessage = "Brand is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Brand must be a valid selection")]
    public int? BrandId { get; set; }

    [Required(ErrorMessage = "Category is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Category must be a valid selection")]
    public int? CatId { get; set; }

    [Required(ErrorMessage = "Certification is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Certification must be a valid selection")]
    public int? CertifyId { get; set; }

    [Required(ErrorMessage = "Product is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Product must be a valid selection")]
    public int? ProdId { get; set; }

    [Required(ErrorMessage = "Quantity is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than zero")]
    public decimal? Quantity { get; set; }

    public virtual BrandMst? Brand { get; set; }

    public virtual ICollection<CartMst> CartMsts { get; set; } = new List<CartMst>();

    public virtual CatMst? Cat { get; set; }

    public virtual CertifyMst? Certify { get; set; }

    public virtual ICollection<DiamondMst> DiamondMsts { get; set; } = new List<DiamondMst>();

    public virtual ICollection<GoldMst> GoldMsts { get; set; } = new List<GoldMst>();

    public virtual ICollection<OrderDetailsMst> OrderDetailsMsts { get; set; } = new List<OrderDetailsMst>();

    public virtual ProdMst? Prod { get; set; }

    public virtual ICollection<StoneMst> StoneMsts { get; set; } = new List<StoneMst>();
}
