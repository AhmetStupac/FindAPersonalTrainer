using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RS2Seminar.Domain.Entities
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public override string Email { get; set; }
        public override string PasswordHash { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public int GenderId { get; set; }
        public Gender Gender { get; set; }

    }
}
