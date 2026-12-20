using clsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace clsBusinessLayer
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public clsCountry()
        {
            CountryID = -1;
            CountryName = "Empty";
        }

        private clsCountry(int ID,string Name)
        {
            this.CountryID = ID;
            this.CountryName = Name;
        }

        static public DataTable GetAllCountries()
        {
            return clsCountryData.GetALlCountries();
        }

        static public clsCountry Find(int ID)
        {
            string CountryName ="";
            if ( clsCountryData.GetCountryInfoByID(ID, ref CountryName))
            {
                return new clsCountry(ID, CountryName);
            }else
            {
                return null;
            }
        }
       

        static public clsCountry Find(string CountryName)
        {
            int CountryID = -1;
            if (clsCountryData.GetCountryInfoByName(ref CountryID,  CountryName))
            {
                return new clsCountry(CountryID, CountryName);
            }
            else
            {
                return null;
            }
        }


    }
}
