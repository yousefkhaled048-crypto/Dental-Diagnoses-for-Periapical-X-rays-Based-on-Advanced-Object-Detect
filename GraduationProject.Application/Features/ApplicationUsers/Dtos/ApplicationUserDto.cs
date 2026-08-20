using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.ApplicationUsers.Dtos
{

    public class ApplicationUserDto
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }
        public string ImageUrl { get; set; }

        public string? PhoneNumber { get; set; }

       

        //public IList<string> Roles { get; set; }
    }
}
