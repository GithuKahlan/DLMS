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
     public class clsApplicationTypesData
    {

        public static bool GetApplicationTypesInfoByID(int ApplicationTypeID,ref string ApplicationTypeTitle, ref float ApplicationFees)
        {

            bool isFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from ApplicationTypes where ApplicationTypeID=@ApplicationTypeID";
            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = Convert.ToSingle(reader["ApplicationFees"]);
                }

                else
                {
                    isFound = false;
                }
                    reader.Close();

            }

            catch (Exception ex)
            {
                
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static DataTable GetAllApplicationTypes()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *From ApplicationTypes order by ApplicationTypeTitle";

            SqlCommand command=new SqlCommand(query,connection);

            try
            {
                connection.Open();

                SqlDataReader reader=command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);

                }
                reader.Close();
            }

            catch(Exception ex) 
            {

                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

            }

            finally
            {
                connection.Close();
            }

            return dt;


        }


        public static int AddNewApplicationType(string Title,float Fees)
        {
            int ApplicationTypeID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into ApplicationTypes(ApplicationTypeTitle,ApplicationFees) Values(@Title,@Fees)
                    select Scope_IDentity();";      

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Fees", Fees);

            
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result!=null&& int.TryParse(result.ToString(),out int insertedID))
                    {

                      ApplicationTypeID = insertedID;
                        
                    }
            }

            catch(Exception ex)
            {

                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20
            }

            finally
            {
                connection.Close();
            }

            return ApplicationTypeID;

        }
        public static bool UpdateApplicationTypes(int ApplicationTypeID,string Title,float Fees)
        {

            int RowsAffected = 0;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Update ApplicationTypes set ApplicationTypeTitle=@Title, ApplicationFees=@Fees where ApplicationTypeID=@ApplicationTypeID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Fees", Fees);

            
            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();

            }
            catch(Exception ex)
            {

                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20
                return false;
                
            }

            finally
            {
                connection.Close();
            }

            return (RowsAffected > 0);


        }


    }
}
