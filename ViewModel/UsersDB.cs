using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Accounts;
using Model;
using System.Data.OleDb;

namespace ViewModel
{
    public class UsersDB : BaseDB
    {
        public UsersList SelectAll()
        {
                command.CommandText = $"SELECT * FROM Users";
                UsersList userList = new UsersList(base.Select());
                return userList;
         }

        public override BaseEntity NewEntity()
        {
            return new Users();
        }


        public static Users? SelectById(int id)
        {
            UsersDB userDB = new UsersDB();
            UsersList list = userDB.SelectAll();

            for (int index = 0; index < list.Count; index++)
            {
                if (list[index].Id == id) return list[index];
            }
            return null;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            Users u = entity as Users;
            u.Name = reader["Name"].ToString();
            u.Email = reader["Email"].ToString();
            // פרטי גישה נקראים רק בשירות ההתחברות ולא ברשימות משתמשים.
            u.Pass = "";
            u.RoleID = RoleDB.SelectById((int)reader["RoleID"]);
            u.IsActive =bool.Parse(reader["IsActive"].ToString());
            base.CreateModel(entity);
            return u;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Users u = entity as Users;
            if (u != null)
            {
                string sqlStr = $"UPDATE Users SET IsActive ={false}  WHERE ID=@ID ";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@ID", u.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Users u = entity as Users;
            if (u != null)
            {
                string sqlStr = $"Insert INTO Users (Name,Email,Pass,RoleID,IsActive)" +
                    $" VALUES (@Name,@Email,@Pass,@RoleID,@IsActive)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@Name", u.Name));
                cmd.Parameters.Add(new OleDbParameter("@Email", u.Email));
                cmd.Parameters.Add(new OleDbParameter("@Pass", CheckedHash(u)));
                cmd.Parameters.Add(new OleDbParameter("@RoleID", u.RoleID.Id));
                cmd.Parameters.Add(new OleDbParameter("@IsActive", u.IsActive));

            }

        }

        private string CheckedHash(Users user)
        {
            PasswordCheck check = new PasswordCheck(user.Pass, user.Pass, user.Name, user.Email);
            if (check.Error.Length > 0) throw new ArgumentException(check.Error);
            return PasswordStorage.Hash(user.Email, user.Pass);
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Users u = entity as Users;

            if (u != null)
            {
                // כשעורכים רק פרטים אישיים לא נוגעים בסיסמה השמורה.
                bool changePassword = !string.IsNullOrEmpty(u.Pass);
                string sqlStr = "UPDATE [Users] SET [Name] = ?, [Email] = ?, ";
                if (changePassword) sqlStr = sqlStr + "[Pass] = ?, ";
                sqlStr = sqlStr + "[RoleID] = ?, [IsActive] = ? WHERE [ID] = ?";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Add(new OleDbParameter("@Name", u.Name));
                cmd.Parameters.Add(new OleDbParameter("@Email", u.Email));
                if (changePassword) cmd.Parameters.Add(new OleDbParameter("@Pass", CheckedHash(u)));
                cmd.Parameters.Add(new OleDbParameter("@RoleID", u.RoleID.Id));
                cmd.Parameters.Add(new OleDbParameter("@IsActive", u.IsActive));
                cmd.Parameters.Add(new OleDbParameter("@ID", u.Id));
            }
        }
    }
}
