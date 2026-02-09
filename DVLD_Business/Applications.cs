using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplications
    {
        public clsApplications()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1;
            ApplicationDate = DateTime.Now;
            ApplicationTypeID = -1;
            ApplicationStatus = -1;
            LastStatusDate = DateTime.Now;
            PaidFees = -1;
            CreatedByUserID = -1;
        }

        public clsApplications(int applicationID, int applicantPersonID, DateTime applicationDate, int applicationTypeID, int applicationStatus, DateTime lastStatusDate
            , decimal paidFees, int createdByUserID)
        {
            ApplicationID = applicationID;
            ApplicantPersonID = applicantPersonID;
            ApplicationDate = applicationDate;
            ApplicationTypeID = applicationTypeID;
            ApplicationStatus = applicationStatus;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
        }

        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }

        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime ApplicationDate { get; set; }


        private int _ApplicationTypeID;
        public int ApplicationTypeID
        {
            get { return _ApplicationTypeID; }
            set
            {
                _ApplicationTypeID = value;
                PaidFees = _PaidFees(value);
            }
        }


        public int ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        private decimal _PaidFees(int ApplicationTypeID)
        {
            switch (ApplicationTypeID)
            {
                case 1:
                    return 15;
                case 2:
                    return 5;
                case 3:
                    return 10;
                case 4:
                    return 5;
                case 5:
                    return 15;
                case 6:
                    return 50;
                case 7:
                    return 5;

            }
            return 0;
        }

        public static string GetStatus(int Status)
        {
            switch (Status)
            {
                case 1:
                    return "New";
                case 2:
                    return "Cancelled";
                case 3:
                    return "Completed";
            }
            return "";
        }


        public static clsApplications Find(int ApplicationID)
        {

            int ApplicantPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            int ApplicationStatus = -1;
            DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = -1;
            int CreatedByUserID = -1;

            if (clsApplicationsData.GetAppByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus
                , ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplications(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            return null;
        }

        public static DataTable GetAllLocalDrivingLicenseApllications()
        {
            return clsApplicationsData.GetAllLocalDrivingLicenseApllications();
        }


        private bool _AddNewApp()
        {

            ApplicationID = clsApplicationsData.AddNewApp(ApplicantPersonID, ApplicationDate, ApplicationTypeID
            , ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);

            return (ApplicationID != -1);
        }
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApp())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                    //case enMode.Update:
                    //    return ;

            }

            return false;


        }

            //public bool CancelApp(int ApplicationID)
            //{
            //    return clsApplicationsData.CancelApp(ApplicationID);
            //}
    }
}
