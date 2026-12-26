using clsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusinessLayer
{
    public class clsUser
    {
        public clsUser()
        {
            this.UserID   = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            Mode = enMode.AddNew;
        }

        public clsUser(int UserID,int PersonID,string UserName,string Password,bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInformation = clsPerson.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }

        public enum enMode { AddNew=0 , Update =1 };

        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public clsPerson PersonInformation;
        
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID!=-1 );
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
     
        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExisit(UserID);
        }

        public static bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExisit(UserName);
        }
        public static bool  IsUserExistByPersonID(int PersonID)
        {
            return clsUserData.IsUserExisitByPersonID(PersonID);
        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByPersonID(PersonID,ref UserID, ref UserName,ref Password,ref isActive);
            if (isFound)
            {
                return new clsUser(UserID, PersonID, UserName, Password, isActive);
            }else
            {
                return null;
            }
        }

        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByUserID(UserID, ref PersonID,  ref UserName, ref Password, ref isActive);
            if (isFound)
            {
                return new clsUser(UserID, PersonID, UserName, Password, isActive);
            }
            else
            {
                return null;
            }
        }

        public static clsUser FindByUserNameAndPassword(string UserName , string Password)
        {
            int PersonID = -1 , UserID=-1;
            
            bool isActive = false;

            bool isFound = clsUserData.GetUserInfoByUserNameAndPassword(UserName, Password,ref UserID, ref PersonID, ref isActive);
            if (isFound)
            {
                return new clsUser(UserID, PersonID, UserName, Password, isActive);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    {
                        if (_UpdateUser())
                        {
                            return true;
                        }
                    }
                    return false;
            }
            return false;
            } 
        }

    }

