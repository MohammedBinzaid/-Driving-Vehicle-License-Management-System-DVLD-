using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestAppointments : clsTestTypes
    {
        public clsTestAppointments(int testTypeID) : base(testTypeID)
        {
            TestAppointmentID = -1;
            LocalDrivingLicenseApplicationID = -1;
            AppointmentDate = DateTime.Now;
            CreatedByUserID = -1;
            IsLocked = false;
            RetakeTestApplicationID = -1;
            Mode = enMode.AddNew; 
        }

        public clsTestAppointments(int testAppointmentID, int localDrivingLicenseApplicationID, DateTime appointmentDate , int createdByUserID, bool isLocked,
              int retakeTestApplicationID , int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
            : base(testTypeID, testTypeTitle, testTypeDescription, testTypeFees)
        {
            TestAppointmentID = testAppointmentID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            CreatedByUserID = createdByUserID;
            IsLocked = isLocked;
            RetakeTestApplicationID  = retakeTestApplicationID;

            Mode = enMode.Update;
        }

        public clsTestAppointments(int testTypeID , int testAppointmentID) : base(testTypeID)
        {
            clsTestAppointments appo = Find(testAppointmentID);

            if (appo != null)
            {
                TestAppointmentID = appo.TestAppointmentID;
                LocalDrivingLicenseApplicationID = appo.LocalDrivingLicenseApplicationID;
                AppointmentDate = appo.AppointmentDate;
                CreatedByUserID = appo.CreatedByUserID;
                IsLocked = appo.IsLocked;
                RetakeTestApplicationID = appo.RetakeTestApplicationID;
                Mode = enMode.Update;
            }
            else
            {
                TestAppointmentID = -1;
                LocalDrivingLicenseApplicationID = -1;
                AppointmentDate = DateTime.Now;
                CreatedByUserID = -1;
                IsLocked = false;
                RetakeTestApplicationID = -1;
                Mode = enMode.AddNew;
            }
        }

        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }

        public int TestAppointmentID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }

        public static bool IsAppointmentActive(int TestTypeID, int LocalDrivingLicenseApplicationID)
        {
            return clsTestsData.IsAppointmentActive(TestTypeID, LocalDrivingLicenseApplicationID);
        }

        public static bool IsPassedTest(int TestTypeID, int LocalDrivingLicenseApplicationID)
        {
            return clsTestsData.IsPassedTest(TestTypeID, LocalDrivingLicenseApplicationID);
        }

        public static int GetPassedTest(int LocalAppID)
        {
            return clsTestsData.GetPassedTest(LocalAppID);  
        }

        public static DataTable GetAllAppointmentsForLocalApplication(int LocalDrivingLicenseApplicationID)
        {
            return clsTestsData.GetAllAppointmentsForLocalApplication(LocalDrivingLicenseApplicationID);
        }

        public static DataTable GetAllAppointmentsForLocalApplicationPerTestType(int LocalDrivingLicenseApplicationID , int TestTypeID)   
        {
            return clsTestsData.GetAllAppointmentsForLocalApplicationPerTestType(LocalDrivingLicenseApplicationID , TestTypeID);
        }

        public static clsTestAppointments Find(int TestAppointmentID)
        {

            
            int localDrivingLicenseApplicationID = -1;
            DateTime appointmentDate = DateTime.Now;
            int createdByUserID = -1;
            bool isLocked = false;
            int testTypeID = -1;
            string testTypeTitle = "";
            string testTypeDescription = "";
            decimal testTypeFees = -1;
            int retakeTestApplicationID = -1;


            if (clsTestsData.GetAppointmentByID(TestAppointmentID, ref localDrivingLicenseApplicationID , ref appointmentDate, ref createdByUserID , ref isLocked , 
                ref testTypeID , ref testTypeTitle , ref testTypeDescription , ref testTypeFees , ref retakeTestApplicationID))
            {
                return new clsTestAppointments(TestAppointmentID , localDrivingLicenseApplicationID , appointmentDate , createdByUserID 
                    , isLocked , retakeTestApplicationID , testTypeID , testTypeTitle , testTypeDescription , testTypeFees );
            }
            else
                return null; 
        }


        private bool _AddNewAppointment()
        {

            TestAppointmentID = clsTestsData.AddNewAppointment(this.TestTypeID , LocalDrivingLicenseApplicationID 
                , AppointmentDate , base.TestTypeFees , CreatedByUserID , IsLocked , RetakeTestApplicationID );

            return (TestAppointmentID != -1);
        }

        private bool _UpdateAppointment()
        {
            return clsTestsData.UpdateAppointment(TestAppointmentID , AppointmentDate );
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateAppointment();

            }

            return false;
        }

        public bool LockAppointment()
        {
            return clsTestsData.LockAppointment(TestAppointmentID);
        }

        public static int TrialsPerTestType(int TestTypeID , int LocalAppID)
        {
           return clsTestsData.TrialsPerTestType(TestTypeID , LocalAppID);
        }

        public static bool HasTackenFailedTestBefore(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
           return  clsTestsData.HasTackenFailedTestBefore(LocalDrivingLicenseApplicationID , TestTypeID);
        }
        public bool HasTackenFailedTestBefore()
        {
            return clsTestsData.HasTackenFailedTestBefore(LocalDrivingLicenseApplicationID, TestTypeID);
        }

        public bool SaveRetakeAppointment(int ApplicantPersonID , int CreatedByUserID)
        {
            DateTime d  = DateTime.Now;
            clsApplications App = new clsApplications();
            App.ApplicantPersonID = ApplicantPersonID;
            App.ApplicationDate = d;
            App.ApplicationTypeID = 7;
            App.ApplicationStatus = 3;
            App.LastStatusDate = d;
            App.CreatedByUserID = CreatedByUserID;

            if (App.Save())
            {
                RetakeTestApplicationID = App.ApplicationID;
                return this.Save() ;
            }
            return false;


        }

    }


}
