using System;
using System.Collections.Generic;

namespace OnlineJewelleryStore.Models;

public partial class CartMst
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public int StyleCode { get; set; }

    public string ProductType { get; set; } = null!;

    public int Quantity { get; set; }

    public DateTime? DateAdded { get; set; }

    public virtual ItemMst StyleCodeNavigation { get; set; } = null!;

    public virtual UserRegMst User { get; set; } = null!;
}
