using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using DVLD_DataAccess; 

namespace DVLD_Business
{
    public class clsLicenseClasses
    {
        protected clsLicenseClasses()
        {
            LicenseClassID = -1;
            ClassName = "";
            MinimumAllowedAge = -1;
            ClassDescription = "";
            DefaultValidityLength = -1;
            ClassFees = -1; 
        }

        protected clsLicenseClasses(int licenseClassID, string className, string classDescription, int minimumAllowedAge, int defaultValidityLength, decimal classFees)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;
        }

        protected clsLicenseClasses(int licenseClassID)
        {
            clsLicenseClasses LC = clsLicenseClasses.Find(licenseClassID);
            
            if (LC != null)
            {
                LicenseClassID = LC.LicenseClassID;
                ClassName = LC.ClassName;
                ClassDescription = LC.ClassDescription;
                MinimumAllowedAge= LC.MinimumAllowedAge;
                DefaultValidityLength = LC.DefaultValidityLength;
                ClassFees = LC.ClassFees;
            }
            else
            {
                LicenseClassID = -1;
                ClassName = "";
                ClassDescription = "";
                MinimumAllowedAge = -1;
                DefaultValidityLength = -1;
                ClassFees = -1;
            }
        }

        public int LicenseClassID {  get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public decimal ClassFees { get; set; }

        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseData.GetAllLicenseClasses();
        }

        public static string GetLicenseClassNameByID(int LicenseClassID )
        {
            return clsLicenseData.GetLicenseClassNameByID( LicenseClassID );
        }

        public static clsLicenseClasses Find(int licenseClassID)
        {
           
            string className = "";
            string classDescription = "";
            int minimumAllowedAge = -1;
            int defaultValidityLength = -1;
            decimal classFees = -1;


            if (clsLicenseData.GetLicenseClassByID(licenseClassID , ref className , ref classDescription , ref minimumAllowedAge , 
                ref defaultValidityLength , ref classFees))
            {
                return new clsLicenseClasses( licenseClassID,  className,  classDescription,  minimumAllowedAge,  defaultValidityLength,  classFees);
            }
            else
                return null;
        }
    }
}
