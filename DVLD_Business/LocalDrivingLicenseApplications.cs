using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplications : clsApplications 
    {
        public clsLocalDrivingLicenseApplications()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1;
            ApplicationDate = DateTime.Now;
            ApplicationTypeID = -1;
            ApplicationStatus = -1;
            LastStatusDate = DateTime.Now;
            PaidFees = -1;
            CreatedByUserID = -1;
            LocalDrivingLicenseApplicationID = -1;
            LicenseClassID = -1;
            Mode = enMode.AddNew;
        }

        public clsLocalDrivingLicenseApplications (int applicationID  , int applicatPersonID , DateTime applicationDate , int applicationTypeID , int applicationStatus , 
            DateTime lastStatusDate , decimal paidFees , int createdByUserID , int localDrivingLicenseApplicationID , int licenseClassID ) 
            : base( applicationID,  applicatPersonID,  applicationDate,  applicationTypeID,  applicationStatus,
             lastStatusDate,  paidFees,  createdByUserID )
        {

            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LicenseClassID = licenseClassID;
            Mode = enMode.Update;
        }

        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        private bool _AddNewLocalApp()
        {
            LocalDrivingLicenseApplicationID = clsApplicationsData.AddNewLocalApp( ApplicantPersonID,  ApplicationDate,  ApplicationTypeID
            ,  ApplicationStatus,  LastStatusDate,  PaidFees,  CreatedByUserID , LicenseClassID);

            return (LocalDrivingLicenseApplicationID != -1);
        }

        //private bool _UpdateUser()
        //{
        //    return clsApplicationsData.UpdateLocalApp() ;
        //}

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalApp())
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


        public static int IsAppExist(int ApplicantPersonID , int LicenseClassID)
        {
            return clsApplicationsData.IsAppExist(ApplicantPersonID , LicenseClassID);
        }

        public static int IsAppCompleted(int ApplicantPersonID , int LicenseClassID)
        {
            return clsApplicationsData.IsAppCompleted(ApplicantPersonID, LicenseClassID);
        }
        public static bool CancelLocalApp(int LocalAppID )
        {
            return  clsApplicationsData.CancelLocalApp(LocalAppID); 
        }
        public static bool CompletLocalApp(int LocalAppID)
        {
            return clsApplicationsData.CompletLocalApp(LocalAppID);
        }

        public static clsLocalDrivingLicenseApplications Find(int LocalAppID)
        {
            int  ApplicationID = -1;
            int ApplicantPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            int ApplicationStatus = -1;
            DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = -1;
            int CreatedByUserID = -1;
            int LicenseClassID = -1;


            if (clsApplicationsData.GetLocalAppByID(LocalAppID, ref ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID
                , ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID, ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseApplications(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID, LocalAppID, LicenseClassID);
            }
            else
                return null; 
        }

        public static bool DeleteLocalApp(int LocalAppID , int AppID)
        {
            return clsApplicationsData.DeleteLocalApp(LocalAppID ,AppID);
        }
    }
}
