using clsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusinessLayer
{
    public class clsAppTypes
    {
        static public DataTable GetAllApplacationTypes()
        {
            return clsAppTypesData.GetAllApplacationsTypes();
        }
    }
}
