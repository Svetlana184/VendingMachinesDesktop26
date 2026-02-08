using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachinesDesktop26.Model
{
    public partial class User
    {
        public string IdUser { get; set; } = null!;

        public string? Image { get; set; }

        public string FullName { get; set; } = null!;

        public bool IsManager { get; set; }

        public bool IsEngineer { get; set; }

        public string Phone { get; set; } = null!;

        public bool IsOperator { get; set; }

        public string Role { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Password { get; set; }

        public string? Login { get; set; }
    }
}
