using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Users:BaseEntity
    {

        private string name;
        private string email;
        private string pass;
        private Role roleID;
        private bool isActive;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Pass
        {
            get { return pass; }
            set { pass = value; }
        }
        public Role RoleID
        {
            get { return roleID; }
            set { roleID = value; }
        }
        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }
    }
}
