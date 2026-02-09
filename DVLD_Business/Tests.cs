using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTests : clsTestAppointments
    {

        public clsTests(int TestTypeID , int TestAppointmentID) : base(TestTypeID , TestAppointmentID)
        {
            TestID = -1;
            TestResult = false;
            Notes = "";
            CreatedByUserID = -1;
            Mode = enMode.AddNew; 
        }

        public clsTests(int TestTypeID , int TestAppointmentID , int testID, bool testResult, string notes , int createdByUserID) : base(TestTypeID , TestAppointmentID)
        {
            TestID = testID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;
            Mode = enMode.Update;
        }

        public enum enMode { AddNew, Update }
        public enMode Mode { get; set; }

        public int TestID { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }



        private bool _AddNewTest()
        {

            TestID = clsTestsData.AddNewTest(TestAppointmentID, TestResult, Notes, CreatedByUserID);

            return (TestID != -1);
        }

        private bool _UpdateTest()
        {
            return clsTestsData.UpdateTest(TestID, TestResult, Notes);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateTest();


            }
            return false;


        }

        public static clsTests Find(int AppoID)
        {
            int testID = -1;
            bool testResult = false;
            string notes = "";
            int createdByUserID = -1;

            if(clsTestsData.GetTestByAppointmentID(ref testID , AppoID , ref testResult , ref notes , ref createdByUserID))
            {
                return new clsTests(testID, AppoID, testID, testResult, notes , createdByUserID);
            }
            else 
                return null;
        }

    }
}
 
