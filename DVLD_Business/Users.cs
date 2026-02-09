using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DVLD_Settings; 

using DVLD_DataAccess; 


namespace DVLD_Business
{
    public class clsUsers 
    {
        public clsUsers() {
            UserID = -1;
            Person = null; 
            UserName = "";
            Password = ""; 
            IsActive = false;
            Mode = enMode.AddNew;
        }
        public clsUsers(int userID, int perosnID, string userName, string password, bool isActive)
        {
            UserID = userID;
            Person = clsPeople.Find(perosnID); 
            UserName = userName;
            Password = password;
            IsActive = isActive;
            Mode = enMode.Update ;
        }
        public enum enMode {  AddNew ,Update }
        public enMode Mode { get; set; }

        public int UserID { get; set; }
        public clsPeople Person { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }

        public static bool IsUserNameAndPasswordValid(string UserName, string Password)
        {
            Password = Cryptography.ComputeHash(Password);

            return clsUsersData.IsUserNameAndPasswordValid(UserName, Password);
        }

        //public static bool IsUsersNameAndPasswordValid(clsUsers user)
        //{
        //    return clsUsersData.IsUserNameAndPasswordValid(user.UserName , user.Password);
        //}

        //public bool IsUsersNameAndPasswordValid()
        //{
        //    return clsUsersData.IsUserNameAndPasswordValid(UserName , Password);
        //}

        //public static bool IsUserActive(int UserID)
        //{
            
        //}

        public static bool IsUserActive(string UserName)
        {
            return clsUsersData.IsUserActive(UserName); 
        }

        public static clsUsers Find(string UserName , string Password)
        {
            int UserID = -1; 
            int PersonID = -1;
            bool IsActive = false;
            Password = Cryptography.ComputeHash(Password);

            if(clsUsersData.GetUserByUserNameAndPassword(UserName , Password , ref UserID , ref  PersonID , ref IsActive))
            {
                return new clsUsers(UserID , PersonID , UserName , Password , IsActive );

            }
            else
                return null;

        }

        public static clsUsers Find(int UserID)
        {
            string Username = "";
            string Password = "";
            int PersonID = -1;
            bool IsActive = false;

            if (clsUsersData.GetUserByUserID(UserID , ref PersonID , ref Username , ref Password , ref IsActive))
            {
                return new clsUsers(UserID, PersonID, Username, Password, IsActive);

            }
            else
                return null;
        }

        public static clsUsers Find(string Username)
        {
            int UserID = -1;
            string Password = "";
            int PersonID = -1;
            bool IsActive = false;

            if (clsUsersData.GetUserByUsername(ref UserID, ref PersonID,  Username, ref Password, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, Username, Password, IsActive);

            }
            else
                return null;
        }

        private bool _AddNewUser()
        {
            this.Password = Cryptography.ComputeHash(this.Password);
            UserID = clsUsersData.AddNewUser(Person.PersonID ?? 0 , UserName , Password , IsActive);

            return (UserID != -1);
        }

        private bool _UpdateUser()
        {
            this.Password = Cryptography.ComputeHash(this.Password);

            return clsUsersData.UpdateUser(UserID , UserName , Password , IsActive);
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
                    return _UpdateUser();

            }

            return false;
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUsersData.DeleteUser(UserID); 
        }

        public static bool UsernameAndEmailIsValid(string Username, string Email)
        {
           return clsUsersData.UsernameAndEmailIsValid(Username, Email);
        }
    }
}
