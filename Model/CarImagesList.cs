using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CarImagesList : List<CarImages>
    {
        public CarImagesList() { }

        public CarImagesList(IEnumerable<CarImages> list) : base(list) { }

        public CarImagesList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((CarImages)items[i]);
            }
        }


    }
}
