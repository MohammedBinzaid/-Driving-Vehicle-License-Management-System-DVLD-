using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
[Serializable] 
    public class clsPeople

    {

        public clsPeople()
        {
            PersonID = null ;
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gender = -1;
            Address = "";
            Phone = "";
            Email = ""; 
            NationalityCountryID =-1;
            ImagePath = "";
            Mode = enMode.AddNew; 

        }

        public clsPeople(int personID, string nationalNo, string firstName,
            string secondName, string thirdName, string lastName,
            DateTime dateOfBirth, int gender, string address,
            string phone, string email, int nationalityCountryID,
            string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            Address = address;
            Phone = phone;
            Email = email;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            Mode = enMode.Update;
        }
        public clsPeople(int personID)
        {
            clsPeople Person = new clsPeople(); 
            Person = clsPeople.Find(personID);

            if(Person != null)
            {
                PersonID = Person.PersonID;
                NationalNo = Person.NationalNo;
                FirstName = Person.FirstName;
                SecondName = Person.SecondName;
                ThirdName = Person.ThirdName;
                LastName = Person.LastName;
                DateOfBirth = Person.DateOfBirth;
                Gender = Person.Gender;
                Address = Person.Address;
                Phone = Person.Phone;
                Email = Person.Email;
                NationalityCountryID = Person.NationalityCountryID;
                ImagePath = Person.ImagePath;
                Mode = enMode.Update;
            }

        }

        public enum enMode { AddNew , Update};
        public int? PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName     { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; } 
        public int Gender { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        public enMode Mode { get; set; } // diffrent
        
        public static DataTable GetAllPeople()
        {
            return clsPeopleData.GetAllPeople();
        }

        public static bool IsPersonExist(string NationalNo)
        {
            return clsPeopleData.IsPersonExist(NationalNo);
        }

        private  bool _AddNewPerson()
        {
             PersonID = clsPeopleData.AddNewPerson( NationalNo ,  FirstName ,  SecondName ,
                            ThirdName , LastName , DateOfBirth , Gender , Address , Phone , Email ,
                            NationalityCountryID, ImagePath);

            return (PersonID != -1 );
        }

        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePerson(PersonID ?? 0 , NationalNo, FirstName, SecondName, ThirdName
                    , LastName, DateOfBirth, Gender, Phone, Email, Address, NationalityCountryID, ImagePath);
        }
       
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePerson();

            }

            return false;
        }

        public static clsPeople Find (int PersonID)
        {
            string NationalNo = "" ;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gender = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if (clsPeopleData.GetPersonByID(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName
               , ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email,
               ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;
            

        }

        public static clsPeople Find(string NationalNo)
        {
            int PersonID = -1;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gender = -1;
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if (clsPeopleData.GetPersonByNationalNo(NationalNo , ref PersonID ,  ref FirstName, ref SecondName, ref ThirdName
               , ref LastName, ref DateOfBirth, ref Gender, ref Address, ref Phone, ref Email,
               ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gender, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;


        }
        
        public static bool DeletePerson(int PersonID)
        {
            return clsPeopleData.DeletePerson(PersonID);
        }
        


        public bool IsPersonUser()
        {
            
            return clsPeopleData.IsPersonUser(PersonID ?? 0);
        }

        public string FullName()
        {
            if(Mode == enMode.Update)
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
            return "";
        }

        public static bool IsDriver(int PersonID)
        {
            return clsPeopleData.IsPersonDriver(PersonID);
        }
    }
}
