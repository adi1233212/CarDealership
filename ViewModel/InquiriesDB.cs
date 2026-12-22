using Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

using System.Data.OleDb;

namespace ViewModel
{
    public class InquiriesDB:BaseDB
    {

        public InquiriesList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Inquiries";
            InquiriesList inquirieslist = new InquiriesList(base.Select());
            return inquirieslist;
        }

        public override BaseEntity NewEntity()
        {
            return new Inquiries();
        }


        public static Inquiries? SelectById(int id)
        {
            InquiriesDB inquiriesDB = new InquiriesDB();
            InquiriesList list = inquiriesDB.SelectAll();

            for (int index = 0; index < list.Count; index++)
            {
                if (list[index].Id == id) return list[index];
            }
            return null;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            Inquiries i = entity as Inquiries;
            i.UserID = UsersDB.SelectById((int)reader["UserID"]);
            i.CarID = CarsDB.SelectById(int.Parse(reader["CarID"].ToString()));
            i.Message = reader["Message"].ToString();
            i.Inquiriesdate =DateTime.Parse(reader["InquiriesDate"].ToString());

            base.CreateModel(entity);
            return i;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Inquiries i = entity as Inquiries;
            if (i != null)
            {
                string sqlStr = $"Delete FROM Inquiries where id=@iid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@iid", i.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Inquiries i = entity as Inquiries;

            if (i != null)
            {

                string sqlStr = $"Insert INTO Inquiries (UserID,CarID,Message,InquiriesDate)" +
                    $" VALUES (@UserID,@CarID,@Message,@InquiriesDate)";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
                cmd.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
                cmd.Parameters.Add(new OleDbParameter("@Message", i.Message));

                OleDbParameter dateParam = new OleDbParameter("@InquiriesDate", OleDbType.Date);
                dateParam.Value = i.Inquiriesdate;
                cmd.Parameters.Add(dateParam);
            }
        }


        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Inquiries i = entity as Inquiries;

            if (i != null)
            {
                string sqlStr = @"UPDATE Inquiries
                          SET UserID = ?, CarID = ?, [Message] = ?, InquiriesDate = ?
                          WHERE ID = ?";

                cmd.CommandText = sqlStr;

                cmd.Parameters.Add(new OleDbParameter("@UserID", i.UserID.Id));
                cmd.Parameters.Add(new OleDbParameter("@CarID", i.CarID.Id));
                cmd.Parameters.Add(new OleDbParameter("@Message", i.Message));

                OleDbParameter dateParam = new OleDbParameter("@InquiriesDate", OleDbType.Date);
                dateParam.Value = i.Inquiriesdate;
                cmd.Parameters.Add(dateParam);

                cmd.Parameters.Add(new OleDbParameter("@ID", i.Id));
            }
        }


    }
}
