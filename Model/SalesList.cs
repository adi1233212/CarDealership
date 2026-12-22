using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SalesList : List<Sales>
    {

        public SalesList() { }

        public SalesList(IEnumerable<Sales> list) : base(list) { }

        public SalesList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Sales)items[i]);
            }
        }

    }
}
