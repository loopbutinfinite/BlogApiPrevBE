using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogApiPrev.Models.DTOS
{
    public class PasswordDTO //DTOs allow us to manipulate data from our frontend and use it to our needs. In this case, getting the salt and hash of our user's password and their id number from the user.
    {
        public string Salt {get; set;}
        public string Hash {get; set;}
    }
}