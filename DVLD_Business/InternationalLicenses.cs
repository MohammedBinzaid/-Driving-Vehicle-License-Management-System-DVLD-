using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsInternationalLicenses : clsLicenses
    {
        public clsInternationalLicenses(int LicenseID , int LicenseClassID ) : base(LicenseID , LicenseClassID)
        {
            InternationalLicenseID = -1;
            ApplicationID = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = IssueDate.AddYears(1);
            IsActive = false;
            CreatedByUserID = -1;
            Mode = enMode.AddNew;

        }

        public clsInternationalLicenses( int internationalLicenseID, int applicationID, DateTime issueDate,
            DateTime expirationDate, bool isActive, int createdByUserID ,int LicenseID, int LicenseClassID)
            : base(LicenseID , LicenseClassID)
        {
            InternationalLicenseID = internationalLicenseID;
            ApplicationID = applicationID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            CreatedByUserID = createdByUserID;
        }

        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }

        public int InternationalLicenseID {  get; set; }
        public int ApplicationID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }


        public static DataTable GetAllInternationalLicenses()
        {
            return clsLicenseData.GetAllInternationalLicenses();
        }

        private bool _AddNewInternationalLicense()
        {
            InternationalLicenseID = clsLicenseData.AddNewInternationalLicense( base.Driver.DriverID , base.LicenseID , IssueDate , 
                ExpirationDate, IsActive , CreatedByUserID , base.Driver.Person.PersonID ?? 0);

            return (InternationalLicenseID != -1);
        }
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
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
        public static clsInternationalLicenses FindByLicenseID(int LicenseID)
        {
            int InternationalLicenseID = -1;
            int  ApplicationID = -1; 
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;
            int LicenseClassID = -1; 

            if (clsLicenseData.GetInternationalLicenseByLicenseID(LicenseID, ref InternationalLicenseID , ref ApplicationID
                , ref IssueDate , ref ExpirationDate , ref IsActive , ref CreatedByUserID , ref LicenseClassID ))
            {
                return new clsInternationalLicenses(InternationalLicenseID , ApplicationID , IssueDate , ExpirationDate , 
                    IsActive , CreatedByUserID, LicenseID , LicenseClassID)  ;
            }
            else
                return null;

        }
        public static clsInternationalLicenses Find(int InternationalLicenseID )
        {
            int LicenseID = -1;
            int ApplicationID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = -1;
            int LicenseClassID = -1;

            if (clsLicenseData.GetInternationalLicenseByID(InternationalLicenseID , ref LicenseID,   ref ApplicationID
                , ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID, ref LicenseClassID))
            {
                return new clsInternationalLicenses(InternationalLicenseID, ApplicationID, IssueDate, ExpirationDate,
                    IsActive, CreatedByUserID, LicenseID, LicenseClassID);
            }
            else
                return null;
        }
    }
}
