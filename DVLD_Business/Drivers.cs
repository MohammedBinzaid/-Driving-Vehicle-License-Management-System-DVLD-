using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDrivers
    {
        public clsDrivers()
        {
            DriverID = -1; 
            Person = new clsPeople();
            CreatedByUserID = -1;
            CreatedDate  = DateTime.Now;
            Mode = enMode.AddNew;

        }

        public clsDrivers(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            DriverID = driverID;
            Person = clsPeople.Find(personID) ;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            Mode = enMode.Update;

        }

        public clsDrivers(int driverID)
        {

        }

        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }


        public int DriverID { get; set; }
        public clsPeople Person { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        private bool _AddNewDriver()
        {

            DriverID = clsDriversData.AddNewDriver(Person.PersonID ?? 0 , CreatedByUserID , CreatedDate);

            return (DriverID != -1);
        }

        private bool _UpdateDriver()
        {
            return false;
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDriver())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return false;

            }

            return false;
        }

        public static clsDrivers FindByPersonID(int personID)
        {
            int DriverID = -1;
            int createdByUserID = -1; 
            DateTime createdDate= DateTime.Now;

            if (clsDriversData.GetDriverByPersonID(ref DriverID , personID, ref createdByUserID ,ref  createdDate))
            {
                return new clsDrivers(DriverID, personID, createdByUserID, createdDate);
            }
            else
                return null;
        }
        public static clsDrivers Find(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;

            if (clsDriversData.GetDriverByID(DriverID , ref PersonID , ref CreatedByUserID , ref CreatedDate))
            {
                return new clsDrivers(DriverID , PersonID , CreatedByUserID , CreatedDate);
            }
            else
                return null;
        }

        public static DataTable GetAllDrivers()
        {
            return clsDriversData.GetAllDrivers();
        }


    }
}
