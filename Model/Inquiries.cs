using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Inquiries:BaseEntity
    {

        private Users userID;
        private Cars carID;
        private string message;
        private DateTime inquiriesdate;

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
        public string Message
        {
            get { return message; }
            set { message = value; }
        }
        public DateTime Inquiriesdate
        {
            get { return inquiriesdate; }
            set { inquiriesdate = value; }
        }
    }
}
