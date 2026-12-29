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
    public class clsTestData
    {

        public static bool GetTestInfoByID(int TestID, ref int TestAppointmentID, ref bool TestResult,ref string Notes, ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *From Tests where TestID=@TestID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", TestID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {


                    IsFound = true;

                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];

                    if (reader["Notes"] == DBNull.Value)

                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];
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


        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID, int LicenseClassID, int TestTypeID,ref int TestID, ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {

            bool IsFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select Top 1 Tests.TestID, Tests.TestAppointmentID,Tests.TestResult, Tests.Notes, Tests.CreatedByUserID,Applications.ApplicantPersonID
                           from LocalDrivingLicenseApplications inner join Tests inner join TestAppointments on Tests.TestAppointmentID=TestAppointments.TestAppointmentID
                              on LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID
                                 inner join Applications on LocalDrivingLicenseApplications.ApplicationID=Applications.ApplicationID
                                  where (Applications.ApplicantPersonID=@PersonID) And (LocalDrivingLicenseApplications.LicenseClassID=@LicenseClassID) And(TestAppointments.TestTypeID=@TestTypeID)
                                     Order by Tests.TestAppointmentID Desc";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID",PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    IsFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";

                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];
                            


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


        public static DataTable GetAllTests()
        {

            DataTable dt = new DataTable();

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from Tests order by TestID";

            SqlCommand command=new SqlCommand(query, connection);


            try
            {
                connection.Open();
                SqlDataReader reader= command.ExecuteReader();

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


        public static int AddNewTest(int TestAppointmentID,bool TestResult,string Notes,int CreatedByUserID)
        {

            int TestID = -1;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into Tests(TestAppointmentID,TestResult,Notes,CreatedByUserID) Values(@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
                                Update TestAppointments set IsLocked=1 where TestAppointmentID=@TestAppointmentID;

                                 select SCOPE_IDENTITY();";

            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID",TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            if(Notes!=""&& Notes!=null)
            command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);

            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {

                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    TestID = InsertedID;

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

            return TestID; 


        }


        public static bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult,string Notes,int CreatedByUserID)
        {

            int rowsAffected = 0;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update Tests set TestAppointmentID=@TestAppointmentID, TestResult=@TestResult, Notes=@Notes,CreatedByUserID=@CreatedByUserID where TestID=@TestID;";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestID", TestID);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            if (Notes != "" && Notes != null)
                command.Parameters.AddWithValue("@Notes", Notes);
            else
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);

            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch(Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20


            }
            finally
            {
                connection.Close(); 
            }
            
            return (rowsAffected>0);

        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            byte PassedTestCount=0;
 
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select PassedTestCount=count(TestTypeID) from Tests inner join TestAppointments on Tests.TestAppointmentID=TestAppointments.TestAppointmentID
                             where TestAppointments.LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID And TestResult=1";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if(result!=null && byte.TryParse(result.ToString(),out byte ptCount))
                {
                    PassedTestCount = ptCount;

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
            return PassedTestCount;

        }


    }
}
