using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Favorites:BaseEntity
    {

        private Users userID;
        private Cars carID;

        public Users UserID
        {
            get { return userID; }
            set { userID = value; }
        }
        public Cars CarID
        {
            get { return carID; }
            set { carID = value; }
        }
    }
}
