using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models;

public partial class CertifyMst
{
    public int CertifyId { get; set; }

    [Required(ErrorMessage = "Certificate is required")]
    [StringLength(100, ErrorMessage = "Certificate cannot be longer than 50 characters")]
    public string CertifyType { get; set; } = null!;

    public virtual ICollection<ItemMst> ItemMsts { get; set; } = new List<ItemMst>();
}
