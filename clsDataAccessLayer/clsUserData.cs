using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clsDataAccessLayer
{
    public static class clsUserData
    {
        public static bool GetUserInfoByUserID(int UserID,ref int PersonID , ref string UserName,ref string Password,ref bool isActive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from Users where UserID = @UserID";
            SqlCommand command = new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
  
  
                }
                reader.Close();
            }
            catch(Exception ex)
            {
                //The Log letter On 
                MessageBox.Show(ex.Message);

                
            }
            finally
            {
                connection.Close();
            }





            return isFound;
        }
    
        public static bool GetUserInfoByPersonID(int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool isActive)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from where PersonId =@PersonID";
            SqlCommand command = new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    
                    isfound = true;
                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["IsActive"];
                }
                
                
            }catch(Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }


            return isfound;
        }


        public static bool GetUserInfoByUserNameAndPassword(  string UserName,  string Password,  ref int UserID ,ref int PersonID, ref bool isActive)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from where UserName =@UserName and Password =@Password ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                isfound = true;
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    isfound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    isActive = (bool)reader["IsActive"];
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }


            return isfound;
        }

        public static int AddNewUser(int PersonID ,string UserName,string Password , bool IsActive)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = @"insert into Users(PersonID,UserName,Password,IsActive)
                            Values (@PersonID,@UserName,@Password,@IsActive) ; 
                            select Scope_Identity();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                object Result = command.ExecuteScalar();
                if (Result!= null && int.TryParse(Result.ToString(),out int InsertedID))
                {
                    UserID = InsertedID;
                }
                

            }catch(Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }





            return PersonID;
        }

        public static bool UpdateUser(int UserID,int PersonID,string UserName,string Password , bool IsActive)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = @"Update Users
                            Set PersonID=@PersonID ,IsActive =@IsActive
                                    UserName=@UserName , Password =@Password 
                            where UserID =@UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();



            }catch(Exception ex )
            {
                MessageBox.Show(ex.Message);
                return false;
            }finally
            {
                connection.Close();
            }


            return ( rowsAffected >0);
        }

        public static bool DeleteUser(int UserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "Delete Users Where UserID =@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery(); 

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

        public static bool IsUserExisit(int UserID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from Users where UserID =@UserID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                isfound = (command.ExecuteScalar() != null);

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }
        public static bool IsUserExisit(string UserName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from Users where UserName =@UserName";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                connection.Open();
                isfound = (command.ExecuteScalar() != null);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }
        public static bool IsUserExisitByPersonID(int PersonID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from Users where PersonID =@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                isfound = (command.ExecuteScalar() != null);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }

        public static bool ChangePassword(int UserID ,string NewPassword)
        {
            int RowIsAfected = -1;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = @"update Users set
                             Password = @Password  where UserID = @UserID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Password", NewPassword);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                RowIsAfected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return (RowIsAfected > 0);
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = @"select Users.UserName,Users.PersonID ,Users.UserName,Users.Password,Users.IsActive
                from Users ";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {

                    dt.Load(reader);

                }
                reader.Close();

            }catch(Exception ex)
            {
                MessageBox.Show( ex.Message);
            }finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}
