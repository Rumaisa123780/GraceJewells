using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class BrandMst
{
    public int BrandId { get; set; }

    [Required(ErrorMessage = "Brand is required")]
    [StringLength(100, ErrorMessage = "Brand cannot be longer than 50 characters")]
    public string BrandType { get; set; } = null!;

    public virtual ICollection<ItemMst> ItemMsts { get; set; } = new List<ItemMst>();
}
