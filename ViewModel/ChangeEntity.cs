using Model;

namespace ViewModel
{
    // זוכרים באיזו טבלה לטפל ואיזה עצם לשמור.
    public class ChangeEntity
    {
        public BaseDB Database { get; }
        public BaseEntity Entity { get; }

        public ChangeEntity(BaseDB database, BaseEntity entity)
        {
            Database = database;
            Entity = entity;
        }
    }
}
