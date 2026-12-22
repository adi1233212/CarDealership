using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Cars:BaseEntity
    {

        private Companys company;
        private string model;
        private int price;
        private int carYear;
        private string carNumber;
        private string description;
        private string ownerShip;
        private int kilometers;
        private bool isSold;

        public Companys Company
        {
            get { return company; }
            set { company = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        public int Price
        {
            get { return price; }
            set { price = value; }
        }
        public int CarYear
        {
            get { return carYear; }
            set { carYear = value; }
        }
        public string CarNumber
        {
            get { return carNumber; }
            set { carNumber = value; }
        }
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        public string OwnerShip
        {
            get { return ownerShip; }
            set { ownerShip = value; }
        }
        public int Kilometers
        {
            get { return kilometers; }
            set { kilometers = value; }
        }
        public bool IsSold
        {
            get { return isSold; }
            set { isSold = value; }
        }
    }
}
