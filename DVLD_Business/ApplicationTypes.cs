using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public  class clsApplicationTypes
    {
        public clsApplicationTypes(int AppID , string AppTitle , decimal AppFees )
        {
            ApplicationTypeID = AppID;
            ApplicationTypeTitle = AppTitle;
            ApplicationFees = AppFees;
        }
       public int ApplicationTypeID {  get; set; }
        public string ApplicationTypeTitle { get; set; }
        public decimal ApplicationFees { get; set; }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

        public static clsApplicationTypes Find(int ApplicationTypeID)
        {
            string AppTitle = "";
            decimal AppFees = -1;

            if (clsApplicationTypesData.GetApplicationTypeByID(ApplicationTypeID , ref AppTitle ,
                ref AppFees))
            {
                return new clsApplicationTypes(ApplicationTypeID , AppTitle , AppFees);
            }
            else
                return null;
        }
        
        private bool _UpdateAppType()
        {
            return clsApplicationTypesData.UpdateApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees); 
        }
        
        public bool Save()
        {
            return _UpdateAppType();
        }
    
    }
}
