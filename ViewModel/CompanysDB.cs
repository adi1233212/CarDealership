using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.OleDb;

namespace ViewModel
{
    public class CompanysDB : BaseDB
    {
        public CompanysList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Companys";
            CompanysList companysLst = new CompanysList(base.Select());
            return companysLst;
        }

        public override BaseEntity NewEntity()
        {
            return new Companys();
        }


        public static Companys? SelectById(int id)
        {
            CompanysDB companysDB = new CompanysDB();
            CompanysList list = companysDB.SelectAll();

            for (int index = 0; index < list.Count; index++)
            {
                if (list[index].Id == id) return list[index];
            }
            return null;
        }


        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            Companys c = entity as Companys;
            c.CompanyName = reader["CompanyName"].ToString();
            base.CreateModel(entity);
            return c;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Companys c = entity as Companys;
            if (c != null)
            {
                string sqlStr = $"Delete FROM Companys where id=@cid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@cid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Companys c = entity as Companys;
            if (c != null)
            {
                string sqlStr = $"Insert INTO Companys (CompanyName) VALUES (@cName)";
                cmd.CommandText = sqlStr ;
                cmd.Parameters.Add(new OleDbParameter("@cName", c.CompanyName));
            }


        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Companys c = entity as Companys;
            if (c != null)
            {
                string sqlStr = $"UPDATE Companys SET CompanyName = @CompanyName  WHERE ID=@ID ";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@CompanyName", c.CompanyName));
                cmd.Parameters.Add(new OleDbParameter("@ID", c.Id));
            }
        }
    }
}
