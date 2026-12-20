using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDataAccessLayer
{
    public class clsAppTypesData
    {
       static public DataTable GetAllApplacationsTypes()
        {
            DataTable dtAppTypes = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataSetting.connection);
            string Query = "select * from ApplicationTypes";
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dtAppTypes.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }





            return dtAppTypes;
        }

    }
}
