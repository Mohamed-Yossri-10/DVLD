using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDataAccessLayer
{
  static public class clsCountryData
    {
      static public DataTable GetALlCountries()
        {
            DataTable dtCountries = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from Countries";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dtCountries.Load(reader);
                }
                reader.Close();
            }catch(Exception ex)
            {
               // Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dtCountries;
        }

       public static bool GetCountryInfoByID( int ID, ref string CountryName )
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from Countries where CountryID=@CountryID ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("CountryID", ID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    CountryName = (string)reader["CountryName"];
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }catch(Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool GetCountryInfoByName(ref int ID,  string CountryName)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from Countries where CountryName=@CountryName ";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("CountryName", CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    ID = (int)reader["CountryID"];
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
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
