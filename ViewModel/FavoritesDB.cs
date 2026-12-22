using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.OleDb;

namespace ViewModel
{
    public class FavoritesDB:BaseDB
    {

        public FavoritesList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Favorites";
            FavoritesList favoritesList = new FavoritesList(base.Select());
            return favoritesList;
        }

        public override BaseEntity NewEntity()
        {
            return new Favorites();
        }


        public static Favorites? SelectById(int id)
        {
            FavoritesDB favoritesDB = new FavoritesDB();
            FavoritesList list = favoritesDB.SelectAll();

            for (int index = 0; index < list.Count; index++)
            {
                if (list[index].Id == id) return list[index];
            }
            return null;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            Favorites f = entity as Favorites;
            f.UserID = UsersDB.SelectById((int)reader["UserID"]);
            f.CarID = CarsDB.SelectById(int.Parse(reader["CarID"].ToString()));
            base.CreateModel(entity);
            return f;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Favorites f = entity as Favorites;
            if (f != null)
            {
                string sqlStr = $"Delete FROM Favorites where id=@fid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@fid", f.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Favorites f = entity as Favorites;

            if (f != null)
            {
                string sqlStr = $"Insert INTO Favorites (UserID,CarID)" +
                    $" VALUES (@UserID,@CarID)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@UserID", f.UserID.Id));
                cmd.Parameters.Add(new OleDbParameter("@CarID", f.CarID.Id));
                cmd.Parameters.Add(new OleDbParameter("@ID", f.Id));
            }
        }


        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Favorites f = entity as Favorites;

            if (f != null)
            {
                string sqlStr = "UPDATE Favorites SET UserID = ?, CarID = ? WHERE ID = ?";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@UserID", f.UserID.Id));
                cmd.Parameters.Add(new OleDbParameter("@CarID", f.CarID.Id));
                cmd.Parameters.Add(new OleDbParameter("@ID", f.Id));
            }
        }

    }

}
