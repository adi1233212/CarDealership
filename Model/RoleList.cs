using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RoleList : List<Role>
    {

        public RoleList() { }

        public RoleList(IEnumerable<Role> list) : base(list) { }

        public RoleList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Role)items[i]);
            }
        }

    }
}
