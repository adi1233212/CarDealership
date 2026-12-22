using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersList : List<Users>
    {

        public UsersList() { }

        public UsersList(IEnumerable<Users> list) : base(list) { }

        public UsersList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Users)items[i]);
            }
        }

    }
}
