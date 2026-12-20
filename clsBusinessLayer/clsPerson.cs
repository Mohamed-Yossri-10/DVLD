using clsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusinessLayer
{
    public class clsPerson
    {
        public enum enMode { AddNew =0, Update =1 };
       public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }
        public string NationalNo { set; get; }
        public DateTime DateOfBirth { set; get; }
        public short Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }

        public clsCountry CountryInfo;

        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsPerson(int PersonID, string FirstName, string SecondName, string ThirdName,
            string LastName, string NationalNo, DateTime DateOfBirth, short Gendor,
             string Address, string Phone, string Email,
            int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            Mode = enMode.Update;
        }

        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalNo = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            short Gendor = 0;
            bool isFound = clsPersonData.GetPersonInfoByID(PersonID,ref NationalNo,ref FirstName, ref SecondName,
               ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address,ref Phone, ref Email, ref NationalityCountryID,
               ref ImagePath);
            if (isFound)
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName,
                          NationalNo, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }
        public static clsPerson Find(string NationalNo)
        {
            int personID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "",  Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            short Gendor = 0;
            bool isFound = clsPersonData.GetPersonInfoByNationalNO(  NationalNo, ref personID, ref FirstName, ref SecondName,
               ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID,
               ref ImagePath);
            if (isFound)
            {
                return new clsPerson(personID, FirstName, SecondName, ThirdName, LastName,
                          NationalNo, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(
        NationalNo: this.NationalNo,
        FirstName: this.FirstName,
        SecondName: this.SecondName,
        ThirdName: this.ThirdName,
        LastName: this.LastName,
        DateOfBirth: this.DateOfBirth,
        Gendor: this.Gendor,
        Address: this.Address,
        Phone: this.Phone,
        Email: this.Email,
        NationalityCountryID: this.NationalityCountryID,
        ImagePath: this.ImagePath);

            return (this.PersonID != -1);
    
            
        }

        private bool _UpdatePerson()
        {


             return clsPersonData.UpdatePerson(
        PersonID: this.PersonID,
        NationalNo: this.NationalNo,
        FirstName: this.FirstName,
        SecondName: this.SecondName,
        ThirdName: this.ThirdName,
        LastName: this.LastName,
        DateOfBirth: this.DateOfBirth,
        Gendor: this.Gendor,
        Address: this.Address,
        Phone: this.Phone,
        Email: this.Email,
        NationalityCountryID: this.NationalityCountryID,
        ImagePath: this.ImagePath);

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewPerson())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    
                        return _UpdatePerson();
                    
            }
            return false;
        }
        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public static bool DeletePerson(int ID)
        {
            return clsPersonData.DeletePerson(ID);
        }

        public static bool isPersonExists(int ID)
        {
            return clsPersonData.isPersonExists(ID);
        }
        public static bool isPersonExists(string NationlNo)
        {
            return clsPersonData.isPersonExists(NationlNo);
        }
    }
}
