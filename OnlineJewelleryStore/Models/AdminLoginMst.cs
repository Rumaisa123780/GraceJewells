using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineJewelleryStore.Models
{
    public partial class AdminLoginMst
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        [StringLength(50, ErrorMessage = "User Name cannot be longer than 50 characters")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = null!;

        public string? ProfileImage { get; set; }
    }
}
