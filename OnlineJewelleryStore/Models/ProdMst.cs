using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class ProdMst
{
    public int ProdId { get; set; }

    [Required(ErrorMessage = "Product type is required")]
    [StringLength(100, ErrorMessage = "Product type cannot be longer than 50 characters")]
    public string ProdType { get; set; } = null!;

    public virtual ICollection<ItemMst> ItemMsts { get; set; } = new List<ItemMst>();
}
