using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DLMS_Common;// I used the Even Log I studied in course 20


namespace DLMS_DataAccess
{
    public class clsDriverData
    {
        public static bool GetDriverInfoByDriverID(int DriverID,ref int PersonID, ref int CreatedByUserID,ref DateTime CreatedDate)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from Drivers where DriverID=@DriverID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID",DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {

                    IsFound = true;

                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];

                }


                else
                {
                    IsFound = false;
                }


                reader.Close();

            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                IsFound = false;
            }

            finally
            {
                connection.Close();
            }


            return IsFound;

        }



        public static bool GetDriverInfoByPersonID(int PersonID, ref int DriverID, ref int CreatedByUserID,ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = "select *from Drivers where PersonID=@PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];

                }


                else
                {
                    IsFound = false;
                }


                reader.Close();

            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                IsFound = false;
            }

            finally
            {
                connection.Close();
            }


            return IsFound;
        }

        

        public static DataTable GetAllDrivers()
        {

            DataTable dt = new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from Drivers_View order by FullName";


            SqlCommand command=new SqlCommand(query, connection);

           
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);

                }

                reader.Close();
            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20


            }

            finally
            {
                connection.Close(); 
            }

            return dt;
        }


        public static int AddNewDriver(int PersonID,int CreatedByUserID)
        {

            int DriverID = -1;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Drivers (PersonID,CreatedByUserID,CreatedDate) 

                             values (@PersonID,@CreatedByUserID,@CreatedDate)
                                    select SCOPE_IDENTITY();";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@PersonID",PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate",DateTime.Now);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(),out int InsertedID))
                {

                    DriverID = InsertedID;

                }      
            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20


            }

            finally
            {
                connection.Close();
            }

            return DriverID;


        }



        public static bool UpdateDriver(int DriverID, int PersonID,int CreatedByUserID)
        {

            int rowsAffected = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Drivers set PersonID=@PersonID, CreatedByUserID=@CreatedByUserID where DriverID=@DriverID";


            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected>0);


        }




    }
}
