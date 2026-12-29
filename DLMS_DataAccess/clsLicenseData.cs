using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DLMS_Common;// I used the Even Log I studied in course 20

namespace DLMS_DataAccess
{
    public class clsLicenseData
    {
        public static bool GetLicenseInfoByID(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass,
                                               ref DateTime IssueDate, ref DateTime ExpirationDate, ref string Notes, ref float PaidFees, ref bool IsActive, ref byte IssueReason, ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select * from Licenses where LicenseID=@LicenseID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClass = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];

                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";

                    else
                        Notes = (string)reader["Notes"];


                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    IsActive = (bool)reader["IsActive"];
                    IssueReason = (byte)reader["IssueReason"];
                    CreatedByUserID = (int) reader["CreatedByUserID"];
                        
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

                Console.WriteLine("Error: " + ex.Message);
                IsFound = false;
            }


            finally
            {
                connection.Close();
            }

            return IsFound;



        }


        public static DataTable GetAllLicenses()
        {
            DataTable dt=new DataTable();

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from Licenses";

            SqlCommand command=new SqlCommand(query, connection);

            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                Console.WriteLine(ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;  

        }



        public static DataTable GetDriverLicenses(int DriverID)
        {

            DataTable dt=new DataTable();   

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select Licenses.LicenseID, ApplicationID,LicenseClasses.ClassName,Licenses.IssueDate,Licenses.ExpirationDate,Licenses.IsActive
                             from Licenses inner join LicenseClasses on Licenses.LicenseClass=LicenseClasses.LicenseClassID 
                                 where DriverID=@DriverID order by IsActive Desc, ExpirationDate Desc";
            

                                   
             SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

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

                Console.WriteLine(ex.Message);
            }

            finally 
            { connection.Close(); }

            return dt;
        }


        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into Licenses (ApplicationID,DriverID,LicenseClass,IssueDate,ExpirationDate,Notes,PaidFees,IsActive,IssueReason,CreatedByUserID)
                           values (@ApplicationID,@DriverID,@LicenseClass,@IssueDate,@ExpirationDate,@Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUserID);

                           select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);

            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            if(string.IsNullOrEmpty(Notes))
            command.Parameters.AddWithValue("@Notes",DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);


            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    LicenseID = InsertedID;
                }


            }
            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                Console.WriteLine(ex.Message);
            }

            finally
            { connection.Close(); }

            return LicenseID;
        }




        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, float PaidFees, bool IsActive, byte IssueReason, int CreatedByUserID)
        {

            int rowsAffected = 0;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Licenses set ApplicationID=@ApplicationID, DriverID=@DriverID, LicenseClass=@LicenseClass,
                             IssueDate=@IssueDate,ExpirationDate=@ExpirationDate,
                             Notes=@Notes,PaidFees=@PaidFees,IsActive=@IsActive,IssueReason=@IssueReason,CreatedByUserID=@CreatedByUserID where LicenseID=@LicenseID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);

            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            if (string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);



            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();


                rowsAffected = command.ExecuteNonQuery();


            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }



        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {


            int LicenseID = -1;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select Licenses.LicenseID from Licenses inner join Drivers on Licenses.DriverID=Drivers.DriverID
                             where Licenses.LicenseClass=@LicenseClass and Drivers.PersonID=@PersonID
                              And IsActive=1;";


            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClassID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(),out int insertedID))
                {
                    LicenseID = insertedID;
                }


            }
            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }

            return LicenseID;

        }


        public static bool DeactivateLicense(int LicenseID)
        {

            int rowsAffected = 0;


            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Licenses set IsActive=0 where LicenseID=@LicenseID";

            SqlCommand command=new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

                Console.WriteLine(ex.Message ); 
            }
            
            finally { connection.Close(); }
            
            return (rowsAffected > 0);
        }

    }
}
