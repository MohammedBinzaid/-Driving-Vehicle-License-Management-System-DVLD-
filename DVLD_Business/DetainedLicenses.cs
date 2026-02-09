using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDetainedLicenses 
    {
        public clsDetainedLicenses()
        {
            DetainID = -1;
            DetainDate = DateTime.Now;
            FineFees = -1;
            CreatedByUserID = -1; 
            IsReleased = false;
            ReleaseDate = DateTime.Now;
            ReleaseByUserID = -1;
            ReleaseApplicationID = -1;
        }

        public clsDetainedLicenses(int detainID,int LicenseID ,  DateTime detainDate, decimal fineFees, int createdByUserID, 
            bool isReleased, DateTime releaseDate, int releaseByUserID, int releaseApplicationID  )
            
        {
            DetainID = detainID;
            License = clsLicenses.Find(LicenseID);
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleaseByUserID = releaseByUserID;
            ReleaseApplicationID = releaseApplicationID;
        }

        public int DetainID { get; set; }
        public clsLicenses License { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleaseByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }


        public static DataTable GetAllDetainedLicenses()
        {
            return clsLicenseData.GetAllDetainedLicenses();
        }

        public static clsDetainedLicenses FindByLicenseID(int LicenseID )
        {

            int DetainID = -1;
            DateTime DetainDate = DateTime.Now; 
            decimal FineFees = -1;
            int CreatedByUserID = -1;   
            bool IsReleased = false;
            DateTime ReleaseDate = DateTime.Now;
            int ReleaseByUserID = -1;
            int ReleaseApplicationID = -1; 



            if (clsLicenseData.GetDetainedLicenseByLicenseID(LicenseID , ref DetainID , ref DetainDate , ref FineFees , ref CreatedByUserID, ref IsReleased 
                ,ref ReleaseDate , ref ReleaseByUserID , ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID , LicenseID , DetainDate , FineFees , CreatedByUserID , IsReleased 
                    , ReleaseDate , ReleaseByUserID , ReleaseApplicationID ) ;
            }
            else
                return null;
        }

        public static clsDetainedLicenses Find(int DetainID)
        {

            int LicenseID = -1;
            DateTime DetainDate = DateTime.Now;
            decimal FineFees = -1;
            int CreatedByUserID = -1;
            bool IsReleased = false;
            DateTime ReleaseDate = DateTime.Now;
            int ReleaseByUserID = -1;
            int ReleaseApplicationID = -1;



            if (clsLicenseData.GetDetainedLicenseByID(DetainID , ref LicenseID ,  ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased
                , ref ReleaseDate, ref ReleaseByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicenses(DetainID , LicenseID , DetainDate, FineFees, CreatedByUserID, IsReleased
                    , ReleaseDate, ReleaseByUserID, ReleaseApplicationID);
            }
            else
                return null;
        }



        public bool Release(int CreatedByUserID)
        {
            if( clsLicenseData.ReleaseLicense(License.LicenseID , License.Driver.Person.PersonID ?? 0 , CreatedByUserID))
            {
                clsDetainedLicenses dl = clsDetainedLicenses.FindByLicenseID(License.LicenseID);
                IsReleased = dl.IsReleased;
                ReleaseDate = dl.ReleaseDate;
                ReleaseByUserID = dl.ReleaseByUserID;
                ReleaseApplicationID = dl.ReleaseApplicationID;
                return true;
            }

            return false; 
        }



    }
}
