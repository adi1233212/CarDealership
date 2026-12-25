using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.Data.OleDb;

namespace ViewModel
{
    public class ElectricCarsDB : CarsDB
    {
        public new ElectricCarsList SelectAll()
        {
            command.CommandText = $"SELECT Cars.Id, Cars.Company, Cars.Model, Cars.Price," +
                $" Cars.CarYear, Cars.CarNumber, Cars.Description, Cars.Ownership, " +
                $"Cars.Kilometers, Cars.IsSold, ElectricCars.BatteryCapacity," +
                $" ElectricCars.Range,ElectricCars.[ChargingTime] " +
                $"FROM (Cars INNER JOIN ElectricCars ON Cars.Id = ElectricCars.Id)";

            ElectricCarsList ecars = new ElectricCarsList(base.Select());
            return ecars;
        }

        public override BaseEntity NewEntity()
        {
            return new ElectricCars();
        }


        protected override BaseEntity CreateModel(BaseEntity entity)

        {
            ElectricCars ec = entity as ElectricCars;

            ec.BatteryCapacity = int.Parse(reader["BatteryCapacity"].ToString());
            ec.Range = int.Parse(reader["Range"].ToString());
            ec.ChargingTime = reader["ChargingTime"].ToString();
            base.CreateModel(entity);
            return ec;
        }
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ElectricCars ec = entity as ElectricCars;
            if (ec != null)
            {
                string sqlStr = $"UPDATE ElectricCars SET BatteryCapacity = @BatteryCapacity , [Range] = @Range , ChargingTime = @ChargingTime WHERE ID=@ID";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@BatteryCapacity", ec.BatteryCapacity));
                cmd.Parameters.Add(new OleDbParameter("@Range", ec.Range));
                cmd.Parameters.Add(new OleDbParameter("@ChargingTime", ec.ChargingTime));
                cmd.Parameters.Add(new OleDbParameter("@ID", ec.Id));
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
            ElectricCars ec = entity as ElectricCars;
            if (ec != null)
            {
                string sqlStr = @"INSERT INTO ElectricCars
            (ID, BatteryCapacity, [Range], [ChargingTime])
            VALUES (?, ?, ?, ?)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Clear();

                cmd.Parameters.Add(new OleDbParameter("@ID", ec.Id));
                cmd.Parameters.Add(new OleDbParameter("@BatteryCapacity", ec.BatteryCapacity));
                cmd.Parameters.Add(new OleDbParameter("@Range", ec.Range));
                cmd.Parameters.Add(new OleDbParameter("@ChargingTime", ec.ChargingTime));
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
            ElectricCars ec = entity as ElectricCars;
            if (ec != null)
            {
                string sqlStr = $"DELETE FROM ElectricCars where id=@ecid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@ecid", ec.Id));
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
