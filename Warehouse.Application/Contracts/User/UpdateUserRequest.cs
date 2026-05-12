using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.User
{
    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? UserNmame { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public byte? Activation { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
