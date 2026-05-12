using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Warehouse.Application.Contracts.User
{
    public class CreateUserRequest
    {
        [Required]
        [StringLength(50)]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string UserNmame { get; set; } = null!;

        [Required]
        [StringLength(50)]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = null!;

        public byte Activation { get; set; } = 1;
        public DateTime? CreatedAt { get; set; }
    }
}
