using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using DLMS_Common;// I used the Even Log I studied in course 20


namespace DLMS_DataAccess
{
    public  class clsPersonData
    {

      

        public static bool GetPersonByID(int PersonID,ref string FirstName,ref string SecondName,ref string ThirdName, ref string LastName,ref string NationalNo,ref DateTime DateOfBirth,ref short Gendor,ref string Address,ref string Phone,ref string Email,ref int NationalityCountryID,ref string ImagePath)
        {

            bool isFound = false;
            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *From People where  PersonID=@PersonID";

            SqlCommand command= new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                    LastName = (string)reader["LastName"];
                    NationalNo = (string)reader["NationalNo"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = Convert.ToInt16(reader["Gendor"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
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



        public static bool GetPersonByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref short Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {

            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "Select *From People where  NationalNo=@NationalNo";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = Convert.ToInt16(reader["Gendor"]);
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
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



        public static int AddNewPerson(string FirstName,string SecondName,string ThirdName,string LastName, string NationalNo, DateTime DateOfBirth,short Gendor,string Address, string Phone,string Email,int NationalityCountryID,string ImagePath)
        {

            int PersonID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"Insert into People(FirstName,SecondName,ThirdName,LastName,NationalNo,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath) 
                              Values(@FirstName,@SecondName,@ThirdName,@LastName,@NationalNo,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
                                Select SCOPE_IDENTITY();";

            SqlCommand command=new SqlCommand(query, connection);



            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(ThirdName) ? (object)DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);

            try
            {

                connection.Open();
                object result=command.ExecuteScalar();

                if(result!=null&& int.TryParse(result.ToString(),out int insertedID))
                {
                    PersonID=insertedID;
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

            return PersonID;
        }


        public static bool UpdatePerson(int PersonID, string FirstName, string SecondName, string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update People Set FirstName=@FirstName, SecondName=@SecondName,ThirdName=@ThirdName,LastName=@LastName,NationalNo=@NationalNo,DateOfBirth=@DateOfBirth,Gendor=@Gendor,Address=@Address,

                                 Phone=@Phone,Email=@Email,NationalityCountryID = @NationalityCountryID,ImagePath=@ImagePath where PersonID=@PersonID";

            SqlCommand command=new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(ThirdName) ? (object)DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);

            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);


            try
            {

                connection.Open();
                rowsAffected=command.ExecuteNonQuery();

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

            return ( rowsAffected>0);
            
        }

        public static bool DeletePerson(int PersonID)
        {

            int rowsAffected = 0;


            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete from People where PersonID=@PersonID";

            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                rowsAffected=command.ExecuteNonQuery();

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

            return (rowsAffected > 0);
        }


        public static DataTable GetAllPeople()
        {

            DataTable dt=new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Select People.PersonID,People.NationalNo,People.FirstName,People.SecondName,People.ThirdName,People.LastName,People.DateOfBirth, People.Gendor,

                                  Case 
                                   when People.Gendor= 0 Then 'Male' 
                                   Else 'Female' 
                                 End as GendorCaption, People.Address,People.Phone,People.Email, People.NationalityCountryID,Countries.CountryName,People.ImagePath
                                           from People inner join Countries ON People.NationalityCountryID=Countries.CountryID Order By FirstName";

            SqlCommand command=new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                if (reader.HasRows)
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


        public static bool IsPersonExist(int PersonID)
        {
            bool isFound = false;

            SqlConnection connection=new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select Found=1 from People where PersonID=@PersonID";
            SqlCommand command=new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader=command.ExecuteReader();
                isFound = reader.HasRows;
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


        public static bool IsPersonExist(string NationalNo)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select Found=1 from People where NationalNo=@NationalNo";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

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

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }

    }
}
