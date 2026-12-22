using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class InquiriesList : List<Inquiries>
    {

        public InquiriesList() { }

        public InquiriesList(IEnumerable<Inquiries> list) : base(list) { }

        public InquiriesList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Inquiries)items[i]);
            }
        }

    }
}
