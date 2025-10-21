using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; } = 0;
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string ProfileId { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
