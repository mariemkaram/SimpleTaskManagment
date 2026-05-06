using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleTaskManagment.BLL.DTOs.Auth
{
    public record RegisterRequest(
    string Name,
    string Email,
    string Password
);

}
