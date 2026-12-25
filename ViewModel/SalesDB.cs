using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class SalesDB : CarsDB
    {
        public new SalesList SelectAll()
        {
            command.CommandText = $"SELECT Cars.Id, Cars.Company, Cars.Model, Cars.Price," +
                $" Cars.CarYear, Cars.CarNumber, Cars.Description, Cars.Ownership, Cars.Kilometers," +
                $" Cars.IsSold, Sales.SalePrice, Sales.SaleDate"+
                $" FROM(Cars INNER JOIN Sales ON Cars.Id = Sales.Id)";

            SalesList sales = new SalesList(base.Select());
            return sales;
        }

        public override BaseEntity NewEntity()
        {
            return new Sales();
        }


        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            // מחלקת האב קוראת את פרטי הרכב. כאן מוסיפים את פרטי המכירה.
            Sales sale = (Sales)base.CreateModel(entity);
            if (reader["SalePrice"] != DBNull.Value) sale.SalePrice = Convert.ToInt32(reader["SalePrice"]);
            if (reader["SaleDate"] != DBNull.Value) sale.SaleDate = Convert.ToDateTime(reader["SaleDate"]);
            return sale;
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Sales s = entity as Sales;

            if (s != null)
            {
                string sqlStr = "UPDATE Sales SET SalePrice = ?, SaleDate = ? WHERE ID = ?";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@SalePrice", s.SalePrice));

                OleDbParameter dateParam = new OleDbParameter("@SaleDate", OleDbType.Date);
                dateParam.Value = s.SaleDate;
                cmd.Parameters.Add(dateParam);

                cmd.Parameters.Add(new OleDbParameter("@ID", s.Id));
            }
        }

        public override void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                updated.Add(new ChangeEntity(this, entity));
                updated.Add(new ChangeEntity(new CarsDB(), entity));
            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Sales s = entity as Sales;

            if (s != null)
            {
                string sqlStr = "INSERT INTO Sales (ID, SalePrice, SaleDate) VALUES (?, ?, ?)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@ID", s.Id));
                cmd.Parameters.Add(new OleDbParameter("@SalePrice", s.SalePrice));

                OleDbParameter dateParam = new OleDbParameter("@SaleDate", OleDbType.Date);
                dateParam.Value = s.SaleDate;
                cmd.Parameters.Add(dateParam);
            }
        }
        public override void Insert(BaseEntity entity)
        {
            // מוסיפים קודם רכב רגיל ואחר כך את הפרטים המיוחדים עם אותו מזהה.
            if (entity != null && entity.GetType() == NewEntity().GetType())
            {
                inserted.Add(new ChangeEntity(new CarsDB(), entity));
                inserted.Add(new ChangeEntity(this, entity));
            }
        }
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Sales s = entity as Sales;
            if (s != null)
            {
                string sqlStr = $"DELETE FROM Sales where id=@sid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@sid", s.Id));
            }


        }

        public override void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(this, entity));
                deleted.Add(new ChangeEntity(new CarsDB(), entity));
            }
        }

    }
}
