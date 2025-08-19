using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class CatMst
{
    public int CatId { get; set; }

    [Required(ErrorMessage = "Category is required")]
    [StringLength(100, ErrorMessage = "Category cannot be longer than 50 characters")]
    public string CatName { get; set; } = null!;

    public virtual ICollection<ItemMst> ItemMsts { get; set; } = new List<ItemMst>();
}
