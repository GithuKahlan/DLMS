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
    public class clsLocalDrivingLicenseApplicationData
    {




        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationID,ref int ApplicationID,ref int LicenseClassID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection (clsDataAccessSettings.ConnectionString);

            string query = "select *from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

            SqlCommand command=new SqlCommand (query, connection);


            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;

                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];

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


        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationID,ref int LocalDrivingLicenseApplicationID,ref int LicenseClassID)
        {

            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from LocalDrivingLicenseApplications where ApplicationID=@ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];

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



        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt= new DataTable();

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *from LocalDrivingLicenseApplications_View order by ApplicationDate Desc";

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





        public static int  AddNewLocalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {

            int LocalDrivingLicenseApplicationID = -1;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"insert into LocalDrivingLicenseApplications
                            (ApplicationID, LicenseClassID)
                            Values(@ApplicationID,@LicenseClassID); 
                           select SCOPE_IDENTITY();";


                  SqlCommand Command=new SqlCommand(query, connection);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


            try
            {

                connection.Open();

                object result=Command.ExecuteScalar();  

                if(result!=null && int.TryParse(result.ToString(),out int InsertedID))
                {

                    LocalDrivingLicenseApplicationID = InsertedID;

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


            return LocalDrivingLicenseApplicationID;

        }




       public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,int ApplicationID,int LicenseClassID)
       {

            int rowsAffected = 0;
            SqlConnection connection=new SqlConnection (clsDataAccessSettings.ConnectionString);

            string query = @"Update LocalDrivingLicenseApplications set ApplicationID=@ApplicationID,LicenseClassID=@LicenseClassID where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";


           SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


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

            return (rowsAffected > 0);
       }



        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int rowsAffected =0;

            SqlConnection connection=new SqlConnection (clsDataAccessSettings.ConnectionString);

            string query = "Delete LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";

            SqlCommand command= new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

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

            return (rowsAffected > 0);

        }


        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;

            SqlConnection connection=new SqlConnection (clsDataAccessSettings.ConnectionString);

            string query = @"select top 1 TestResult from LocalDrivingLicenseApplications inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID 
                               inner join Tests on TestAppointments.TestAppointmentID= Tests.TestAppointmentID
                                   where (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID) and (TestAppointments.TestTypeID=@TestTypeID) 
                                               order by TestAppointments.TestAppointmentID desc";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result!=null && bool.TryParse(result.ToString(),out bool returnedResult))
                {
                    Result = returnedResult;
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
            return Result;  
        }


        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID,int TestTypeID)
        {

            bool IsFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select top 1 Found=1 from LocalDrivingLicenseApplications inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID inner join
                               Tests on TestAppointments.TestAppointmentID=Tests.TestAppointmentID
                                where (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID) And (TestAppointments.TestTypeID=@TestTypeID) 
                                               order by TestAppointments.TestAppointmentID desc";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsFound = true;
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
            return IsFound;
        }



        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrialsPerTest = 0;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select TotalTrialsPerTest=count(TestID)from LocalDrivingLicenseApplications inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID
                             inner join Tests on TestAppointments.TestAppointmentID=Tests.TestAppointmentID 
                                where (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID) And (TestAppointments.TestTypeID=@TestTypeID) 
                                               ";


            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(),out byte Trials))
                {

                    TotalTrialsPerTest = Trials;
                          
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

            return TotalTrialsPerTest;
        }


        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @" select top 1 found =1 from LocalDrivingLicenseApplications inner join TestAppointments on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID
                                 where (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID) And (TestAppointments.TestTypeID=@TestTypeID) And isLocked=0
                                    order by TestAppointments.TestAppointmentID desc";



            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    Result = true;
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

            return Result;

        }




    }
}
