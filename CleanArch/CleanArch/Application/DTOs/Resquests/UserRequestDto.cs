using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Resquests
{
    public class UserRequestDto
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string ProfileId { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
