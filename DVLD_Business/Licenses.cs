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
    public class clsLicenses : clsLicenseClasses
    {
        public clsLicenses(int licenseClassID) : base(licenseClassID)
        {
            LicenseID = -1;
            ApplicationID = -1;
            Driver = new clsDrivers();
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = "";
            PaidFees = -1;
            IsActive = false;
            IssueReason = -1;
            CreatedByUserID = -1;

        }

        public clsLicenses(int licenseID, int applicationID, int driverID, DateTime issueDate, DateTime expirationDate,
            string notes, decimal paidFees, bool isActive, int issueReason, int createdByUserID , int licenseClassID) 
            : base(licenseClassID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            Driver = clsDrivers.Find(driverID);
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
        }

        protected clsLicenses(int licenseID , int licenseClassID) :base(licenseClassID) 
        {
            clsLicenses l = clsLicenses.Find(licenseID);


            if (l != null)
            {
                LicenseID = l.LicenseID;
                ApplicationID = l.ApplicationID;
                Driver = l.Driver; 
                IssueDate = l.IssueDate;
                ExpirationDate = l.ExpirationDate;
                Notes = l.Notes;
                PaidFees = l.PaidFees;
                IsActive = l.IsActive;
                IssueReason = l.IssueReason;
                CreatedByUserID = l.CreatedByUserID;
            }
            else
            {
                // make empty props 
            }
        }


        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }


        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public clsDrivers Driver { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; } /*nullable*/
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public int IssueReason { get; set; }
        public int CreatedByUserID { get; set; }


        public static DataTable GetAllLocalLicensesByDriverID(int DriverID)
        {
            return clsLicenseData.GetAllLocalLicensesByDriverID(DriverID);  
        }

        public static DataTable GetAllInternationalLicensesByDriverID(int DriverID)
        {
            return clsLicenseData.GetAllInternationalLicensesByDriverID(DriverID);
        }
        public static clsLicenses FindByAppID(int ApplicationID)
        {

           int licenseID = -1;
           int DriverID = -1;
           DateTime IssueDate = DateTime.Now;
           DateTime ExpirationDate = DateTime.Now;
           string Notes = "";
           decimal PaidFees = -1;
           bool  IsActive = false;
           int IssueReason = -1;
           int CreatedByUserID = -1;
           int LicenseClassID = -1;


            if (clsLicenseData.GetLicenseByApplicationID(ref licenseID ,  ApplicationID , ref DriverID , ref IssueDate , ref ExpirationDate , ref Notes , ref PaidFees ,
                ref IsActive , ref IssueReason , ref CreatedByUserID , ref LicenseClassID))
            {
                return new clsLicenses(licenseID , ApplicationID , DriverID , IssueDate , ExpirationDate , Notes , PaidFees , IsActive , IssueReason , CreatedByUserID , LicenseClassID);
            }
            else
                return null;
        }

        public static clsLicenses Find(int LicenseID)
        {

            int ApplicationID = -1;
            int DriverID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = -1;
            bool IsActive = false;
            int IssueReason = -1;
            int CreatedByUserID = -1;
            int LicenseClassID = -1;


            if (clsLicenseData.GetLicenseByApplicationID(LicenseID , ref  ApplicationID , ref DriverID , ref LicenseClassID 
                , ref IssueDate , ref ExpirationDate , ref Notes , ref PaidFees , ref IsActive , ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenses(LicenseID , ApplicationID , DriverID , IssueDate , ExpirationDate , Notes , PaidFees , IsActive , IssueReason , CreatedByUserID ,LicenseClassID );
            }
            else
                return null;
        }


        private bool _AddNewLicense()
        {

            LicenseID = clsLicenseData.AddNewLicense(ApplicationID , Driver.DriverID , base.LicenseClassID , IssueDate , ExpirationDate , Notes , PaidFees 
                , IsActive , IssueReason , CreatedByUserID );

            return (LicenseID != -1);
        }

        //private bool _UpdateLicense()
        //{
        //    return
        //}


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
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

        public clsLicenses RenewLicense(string Notes , int CreatedByUserID , int ApplicantPersonID)
        {

            clsLicenses l = clsLicenses.Find(clsLicenseData.RenewLicense(LicenseID , Driver.DriverID , LicenseClassID ,
                DateTime.Now , DateTime.Now.AddYears(DefaultValidityLength) , Notes, PaidFees,  true ,  2 ,  CreatedByUserID , ApplicantPersonID));

            if (l != null )
            {
                return new clsLicenses(l.LicenseID, l.ApplicationID, l.Driver.DriverID , l.IssueDate, l.ExpirationDate, 
                    l.Notes, l.PaidFees, l.IsActive, l.IssueReason, l.CreatedByUserID, l.LicenseClassID);
            }
            else
                return null; 
        }
        
        public clsLicenses ReplaceDameagedLicense( int CreatedByUserID, int ApplicantPersonID)
        {

            clsLicenses l = clsLicenses.Find(clsLicenseData.ReplaceDamagedLicense(LicenseID, Driver.DriverID, LicenseClassID,
                IssueDate , ExpirationDate , Notes, PaidFees, true , 3, CreatedByUserID, ApplicantPersonID));

            if (l != null)
            {
                return new clsLicenses(l.LicenseID, l.ApplicationID, l.Driver.DriverID, l.IssueDate, l.ExpirationDate,
                    l.Notes, l.PaidFees, l.IsActive, l.IssueReason, l.CreatedByUserID, l.LicenseClassID);
            }
            else
                return null;
        }

        public clsLicenses ReplaceLostLicense(int CreatedByUserID, int ApplicantPersonID)
        {

            clsLicenses l = clsLicenses.Find(clsLicenseData.ReplaceLostLicense(LicenseID, Driver.DriverID, LicenseClassID,
                IssueDate, ExpirationDate, Notes, PaidFees, true, 4, CreatedByUserID, ApplicantPersonID));

            if (l != null)
            {
                return new clsLicenses(l.LicenseID, l.ApplicationID, l.Driver.DriverID, l.IssueDate, l.ExpirationDate,
                    l.Notes, l.PaidFees, l.IsActive, l.IssueReason, l.CreatedByUserID, l.LicenseClassID);
            }
            else
                return null;
        }

        public string GetIssueReason()
        {
            switch (IssueReason)
            {
                case 1:
                    return "First Time";
                case 2:
                    return "Renew";
                case 3:
                    return "Replacement for a Damaged License";
                case 4:
                    return "Replacement for a Lost License";

            }
            return "";
        }

        public int DetainLicense(decimal FineFees, int CreatedByUserID)
        {
            return clsLicenseData.DetainLicense(LicenseID, FineFees, CreatedByUserID)  ;
        }


        public bool IsDetained()
        {
            return clsLicenseData.IsLicenseDetained(LicenseID);
        }


    }
}
