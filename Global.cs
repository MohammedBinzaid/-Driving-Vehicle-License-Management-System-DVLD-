using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public static class Global
    {
        public static clsUsers currentUser {  get; set; }
        public static string KeyPath = @"HKEY_CURRENT_USER\Software\CredintialsDVLD";
    }
}
