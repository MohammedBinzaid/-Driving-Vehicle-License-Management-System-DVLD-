using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DVLD_DataAccess; 
namespace DVLD_Business
{
    public class clsTestTypes
    {
        protected clsTestTypes(int testTypeID) 
        {
            clsTestTypes testType = clsTestTypes.Find(testTypeID);
        }
        public clsTestTypes(int testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
        {
            TestTypeID = testTypeID;
            TestTypeTitle = testTypeTitle;
            TestTypeDescription = testTypeDescription;
            TestTypeFees = testTypeFees;
        }

        public int TestTypeID { get; set; } 
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }


        public static DataTable GetAllTestTypes()
        {
            return clsTestsData.GetAllTestTypes();
        }

        public static clsTestTypes Find(int TestTypeID)
        {
            string testTypeTitle = "";
            string testTypeDescription = "";
            decimal TestTypeFees = -1;

            if (clsTestsData.GetTestTypeByID(TestTypeID ,ref testTypeTitle 
                    ,ref testTypeDescription ,ref TestTypeFees))
            {
                return new clsTestTypes(TestTypeID , testTypeTitle , testTypeDescription , TestTypeFees);
            }
            else
                return null;
        }
        
        private bool _UpdateTestType()
        {
            return clsTestsData.UpdateTestType(TestTypeID , TestTypeTitle , TestTypeDescription , TestTypeFees);
        }


        public bool Save()
        {
            return _UpdateTestType();
        }

    
    }
}
