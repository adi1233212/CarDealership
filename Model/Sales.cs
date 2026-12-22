using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Sales:Cars
    {

        private int saleprice;
        private DateTime saleDate;

        public int SalePrice
        {
            get { return saleprice; }
            set { saleprice = value; }
        }
        public DateTime SaleDate
        {
            get { return saleDate; }
            set { saleDate = value; }
        }
    }
}
