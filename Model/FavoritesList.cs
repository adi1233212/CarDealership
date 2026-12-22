using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FavoritesList : List<Favorites>
    {

        public FavoritesList() { }

        public FavoritesList(IEnumerable<Favorites> list) : base(list) { }

        public FavoritesList(IEnumerable<BaseEntity> list)
        {
            // כל שורה שחזרה מהמסד הופכת לפריט ברשימה המתאימה.
            List<BaseEntity> items = new List<BaseEntity>(list);
            for (int i = 0; i < items.Count; i++)
            {
                Add((Favorites)items[i]);
            }
        }

    }
}
