using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Companys:BaseEntity
    {

        private string companyName;

        public string CompanyName
        {
            get { return companyName; }
            set { companyName = value; }
        }

        public override string ToString()
        {
            return this.companyName + " " + this.Id;
        }
    }
}
