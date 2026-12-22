using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CarImages:BaseEntity
    {

        private Cars carID;
        private string imageURL;

        public Cars CarID
        {
            get { return carID; }
            set { carID = value; }
        }
        public string ImageURL
        {
            get { return imageURL; }
            set { imageURL = value; }
        }
    }
}
