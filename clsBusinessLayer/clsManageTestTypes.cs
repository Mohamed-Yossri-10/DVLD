using clsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusinessLayer
{
    public class clsManageTestTypes
    {
        public static DataTable GetAllTypes()
        {
            return clsManageTestTypesData.GetAllManageTestTypesData();
        }

      

    }
}
