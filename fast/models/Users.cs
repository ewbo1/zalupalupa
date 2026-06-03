using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fast.models
{
    public class Users
    {
        public string role {  get; set; }
        public string surname { get; set; }
        public string fName { get; set; }
        public string lName { get; set; }

        public Users (string role, string surname, string fName, string lName)
        {
            this.role = role;
            this.surname = surname;
            this.fName = fName;
            this.lName = lName;
        }
    }
}
