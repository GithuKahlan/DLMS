using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using DLMS_Common;// I used the Even Log I studied in course 20


namespace DLMS_DataAccess
{
    public class clsTestTypesData
    {

        public static bool GetTestTypeInfoByID(int TestTypeID, ref string TestTypeTitle,ref string TestTypeDescription,ref float TestFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *From TestTypes where TestTypeID=@TestTypeID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader=command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;

                    TestTypeTitle = (string)reader["TestTypeTitle"];
                    TestTypeDescription=(string)reader["TestTypeDescription"];
                    TestFees = Convert.ToSingle(reader["TestTypeFees"]);

                }

                else
                {
                    isFound = false;
                }

                reader.Close();
            }

            catch(Exception ex)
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



        public static DataTable GetAllTestTypes()
        {
            DataTable dt=new DataTable();

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *from TestTypes order by TestTypeID";

            SqlCommand command=new SqlCommand(query, connection);

            try
            {

                connection.Open();
                SqlDataReader reader=command.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);

                }
                reader.Close() ;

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

        public static int AddNewTestType(string Title,string Description,float Fees)
        {

            int TestTypeID = -1;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into TestTypes(TestTypeTitle,TestTypeDescription,TestTypeFees) Values(@Title,@Description,@Fees)
                          select SCOPE_IDENTITY();";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Fees", Fees);

            try
            {
                connection.Open();
                object result=command.ExecuteScalar();

                if (result!=null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TestTypeID = insertedID;
                    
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

            return TestTypeID;
        }


        public static bool UpdateTestType(int TestTypeID,string Title,string Description,float Fees)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Update TestTypes 
                           set TestTypeTitle=@Title,TestTypeDescription=@Description,TestTypeFees=@Fees where TestTypeID=@TestTypeID";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Fees", Fees);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                return false;
            }
            finally
            {
                connection.Close();
            }
            return(rowsAffected > 0);

        }

    }
}
