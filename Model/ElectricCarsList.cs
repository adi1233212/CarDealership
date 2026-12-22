using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ElectricCarsList : List<ElectricCars>
    {

        public ElectricCarsList() { }

        public ElectricCarsList(IEnumerable<ElectricCars> list) : base(list) { }

        public ElectricCarsList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((ElectricCars)items[i]);
            }
        }

    }
}
