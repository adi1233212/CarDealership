using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CompanysList : List<Companys>
    {

        public CompanysList() { }

        public CompanysList(IEnumerable<Companys> list) : base(list) { }

        public CompanysList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Companys)items[i]);
            }
        }

    }
}
