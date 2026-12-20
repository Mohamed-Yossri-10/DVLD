using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDataAccessLayer
{
    public class clsManageTestTypesData
    {
        static public DataTable GetAllManageTestTypesData()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from TestTypes";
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

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }
            

            return dt;
        }
        static public bool EditTestTypesData(int TypeID)
        {
            bool isEdited = false;
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string query = "select * from TestTypes where TestTypeID=@TestTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TypeID);
            return false;
            // not completed


        }
    }
}
