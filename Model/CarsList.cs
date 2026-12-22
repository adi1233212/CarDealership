using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CarsList : List<Cars>
    {
        public CarsList() { }

        public CarsList(IEnumerable<Cars> list) : base(list) { }

        public CarsList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Cars)items[i]);
            }
        }


    }
}
