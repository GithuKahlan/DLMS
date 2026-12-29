using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using DLMS_Common;// I used the Even Log I studied in course 20





namespace DLMS_DataAccess
{
    public class clsUserData
    {


        public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password,ref bool isActive)
        {

            bool isFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select * from Users where UserID=@UserID";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@UserID",UserID);


            try
            {
                connection.Open();

                SqlDataReader reader=command.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName=(string)reader["UserName"];
                    Password =(string)reader["Password"];
                    isActive = (bool)reader["isActive"];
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




        public static bool GetUserInfoByPersonID(int PersonID,ref int UserID,ref string UserName,ref string Password,ref bool isActive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select *from Users where PersonID=@PersonID";
            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@PersonID",PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if(reader.Read())
                {
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    UserName=(string)reader["UserName"];
                    Password=(string)reader["Password"];
                    isActive = (bool)reader["IsActive"];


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



        public static bool GetUserInfoByUserNameAndPassword(string UserName,string Password,ref int UserID,ref int PersonID,ref bool isActive)
        {

            bool isFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "select *from Users where UserName=@UserName and Password=@Password";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password",Password);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    isActive = (bool)reader["IsActive"];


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



        public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {

            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Insert into Users(PersonID,UserName,Password,IsActive)Values(@PersonID,@UserName,@Password,@IsActive);Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedUserID))
                {

                    UserID = insertedUserID;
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

            return UserID;
        }


        public static bool UpdateUser(int UserID,int PersonID,string UserName,string Password,bool IsActive)
        {

            int rowsAffected = 0;


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"Update Users set PersonID=@PersonID,UserName=@UserName,Password=@Password,IsActive=@IsActive where UserID=@UserID";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue ("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection .Open();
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



        public  static bool DeleteUser(int UserID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete From Users where UserID=@UserID";

            SqlCommand command=new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@UserID",UserID);

            try
            {

                connection.Open();
                rowsAffected=command.ExecuteNonQuery();
            }
            catch(Exception ex) 
            {


                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20

            }

            finally
            {

                connection.Close();
            }

            return (rowsAffected > 0);

        }


        public static DataTable GetAllUsers()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select Users.UserID, Users.PersonID,FullName=People.FirstName+' '+People.SecondName+' '+IsNull(People.ThirdName,'')+' '+People.LastName,Users.UserName,
                                 Case when Users.IsActive=1 then 'Active' Else 'not Active' end as IsActive 
                                  from Users inner join People on Users.PersonID=People.PersonID";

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

                Console.WriteLine("Error: "+ ex.Message);
            }

            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool IsUserExist(int UserID)
        {
            bool isFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found = 1 from Users where UserID=@UserID";

            SqlCommand command=new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {

                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                isFound = reader.HasRows;

                reader.Close ();

            }
            catch(Exception ex)
            {
                clsLogger.LogException(ex); // I applied the Event logger lesson we studied in Course 20


            }


            finally
            {
                connection.Close();
            }

            return isFound;

        }


        public static bool IsUserExist(string UserName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found=1 from Users where UserName=@UserName";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName",UserName);

            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;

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

            return isFound;

        }

        public static bool IsUserExistForPersonID(int PersonID)
        {

           bool isFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select Found=1 from Users where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID",PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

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

            return isFound;

        }


        public static bool ChangePassword(int UserID,string NewPassword)
        {
            int rowsAffected = 0;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"Update Users
                            set Password=@NewPassword where UserID=@UserID";

           SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@NewPassword", NewPassword);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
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

            return (rowsAffected>0);

        }

    }


}
