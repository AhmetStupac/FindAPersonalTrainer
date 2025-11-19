using Microsoft.AspNetCore.Identity;

namespace RS2Seminar.Model
{
    public class User : IdentityUser
    {
        public int Id { get; set; }
        public int MyProperty { get; set; }
    }
}
