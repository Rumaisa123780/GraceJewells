using System;
using System.Collections.Generic;

namespace OnlineJewelleryStore.Models;

public partial class OrderDetailsMst
{
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int StyleCode { get; set; }

    public string ProductType { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal SubTotal { get; set; }

    public virtual OrderMst Order { get; set; } = null!;

    public virtual ItemMst StyleCodeNavigation { get; set; } = null!;
}
