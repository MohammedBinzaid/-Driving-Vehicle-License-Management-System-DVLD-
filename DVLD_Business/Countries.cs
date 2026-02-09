using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsCountries
    { 
        clsCountries() { }

        clsCountries(int countryID, string countryName)
        {
            CountryID = countryID;
            CountryName = countryName;
        }

        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public static DataTable GetAllCountries()
        {
            return clsCountriesData.GetAllCountries();
        }

        public static clsCountries Find(int CountryID)
        {

            string CountryName = "";


            if (clsCountriesData.GetCountryInfoByID(CountryID , ref CountryName ))

                return new clsCountries(CountryID , CountryName );
            else
                return null;

        }

        public static clsCountries Find(string CountryName)
        {
            int ID = -1;
             
            if (clsCountriesData.GetCountryInfoByName(CountryName, ref ID ))

                return new clsCountries(ID, CountryName);
            else
                return null;
        }

        public static string GetCountryName(int CountryID)
        {
            return clsCountries.Find(CountryID).CountryName.ToString();
        }

    }
}
