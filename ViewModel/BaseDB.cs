using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public abstract class BaseDB
    {

        // גם השרת וגם תוכנית הבדיקות ניגשים לאותו קובץ מתוך תיקיית ההרצה.
        protected static string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
            System.IO.Path.GetFullPath(System.IO.Path.Combine(AppContext.BaseDirectory,
                "../../../../ViewModel/CarDealershipDataBase.accdb"));

        protected static OleDbConnection connection;
        protected OleDbCommand command;
        protected OleDbDataReader reader;

        public BaseDB()
        {

            if (connection == null)
            {
                connection = new OleDbConnection(connectionString);
            }
            command = new OleDbCommand();
            command.Connection = connection;
        }

        public abstract BaseEntity NewEntity();

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {

                throw new Exception(
                    e.Message + "\nSQL:" + command.CommandText);
            }
            finally
            {
                if (reader != null) reader.Close();
                //   if (connection.State == ConnectionState.Open) connection.Close();
            }
            return list;
        }

        protected virtual BaseEntity CreateModel(BaseEntity entity)
        {
            entity.Id = (int)reader["id"];
            return entity;
        }

        // Insert, Update, Delete
        protected abstract void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd);
        public static List<ChangeEntity> deleted = new List<ChangeEntity>();


        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(this, entity));
            }
        }

        protected abstract void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd);
        public static List<ChangeEntity> inserted = new List<ChangeEntity>();


        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(this, entity));
            }
        }

        protected abstract void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd);
        public static List<ChangeEntity> updated = new List<ChangeEntity>();


        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                updated.Add(new ChangeEntity(this, entity));
            }
        }


        public int SaveChanges()
        {
            OleDbTransaction? trans = null;
            int records_affected = 0;

            try
            {
                command.Connection = connection;

                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                trans = connection.BeginTransaction();
                command.Transaction = trans;

                for (int i = 0; i < inserted.Count; i++)
                {
                    ChangeEntity change = inserted[i];
                    command.Parameters.Clear();
                    change.Database.CreateInsertdSQL(change.Entity, command);
                    records_affected = records_affected + command.ExecuteNonQuery();

                    // בטבלת ההמשך שומרים את המספר שכבר התקבל מטבלת הרכבים.
                    if (!(change.Database is ElectricCarsDB) && !(change.Database is SalesDB))
                    {
                        command.CommandText = "Select @@Identity";
                        change.Entity.Id = (int)command.ExecuteScalar();
                    }
                }

                for (int i = 0; i < updated.Count; i++)
                {
                    ChangeEntity change = updated[i];
                    command.Parameters.Clear();
                    change.Database.CreateUpdatedSQL(change.Entity, command);
                    records_affected = records_affected + command.ExecuteNonQuery();
                }

                for (int i = 0; i < deleted.Count; i++)
                {
                    ChangeEntity change = deleted[i];
                    command.Parameters.Clear();
                    change.Database.CreateDeletedSQL(change.Entity, command);

                    records_affected = records_affected + command.ExecuteNonQuery();
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                if (trans != null) trans.Rollback();
                throw new Exception(ex.Message + "\n SQL:" + command.CommandText);
            }
            finally
            {
                inserted.Clear();

                updated.Clear();

                deleted.Clear();

                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return records_affected;
        }

    }
}
