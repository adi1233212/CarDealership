using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.OleDb;

namespace ViewModel
{
    public class RoleDB : BaseDB
    {
        public RoleList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Role";
            RoleList roleLst = new RoleList(base.Select());
            return roleLst;
        }

        public override BaseEntity NewEntity()
        {
            return new Role();
        }


        public static Role? SelectById(int id)
        {
            RoleDB roleDB = new RoleDB();
            RoleList list = roleDB.SelectAll();

            for (int index = 0; index < list.Count; index++)
            {
                if (list[index].Id == id) return list[index];
            }
            return null;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            Role r = entity as Role;
            r.RoleName = reader["RoleName"].ToString();
            base.CreateModel(entity);
            return r;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"Delete FROM Role where id=@rid";

                cmd.CommandText = sqlStr ;
                cmd.Parameters.Add(new OleDbParameter("@rid", r.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"Insert INTO Role (RoleName) VALUES (@rName)";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@rName", r.RoleName));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"UPDATE Role SET RoleName = @RoleName WHERE ID=@ID ";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@UserID", r.RoleName));
                cmd.Parameters.Add(new OleDbParameter("@ID", r.Id));
            }
        }
    }
}
