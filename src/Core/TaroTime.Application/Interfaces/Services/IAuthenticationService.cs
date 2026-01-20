using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaroTime.Application.DTOs.AppUsers;

namespace TaroTime.Application.Interfaces.Services
{
    public interface IAuthenticationService
    {
        
        Task RegisterAsync(RegisterDto userDto);
        Task<string> LoginAsync(LoginDto userDto);
    }
}
