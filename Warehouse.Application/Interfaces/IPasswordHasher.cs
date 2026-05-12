using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Interfaces
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
