using DLMS_Business;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DLMS__Driving_License_Management_System.GlobalClasses
{
    internal static class clsGlobal
    {
        public static clsUser CurrentUser;


        // To Save and retrieve the Login User Name And Password I Used (Registery) we studied in course 20)

        private const string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DrivingLicenseProject";
        private const string userValueName = "UserName";
        private const string passwordValueName = "Password";

        public static bool RememberUsernameAndPassword(string username, string password)
        {

            try
            {

                Registry.SetValue(keyPath,userValueName, username,RegistryValueKind.String);
                Registry.SetValue(keyPath, passwordValueName, password, RegistryValueKind.String);

                return true;
            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occured: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string username,ref string password)
        {
            //this will get the stored username and password from the Registery (we studied in course 20) and will return true if found and false if not found.



            try
            {

                string UserValue = Registry.GetValue(keyPath, userValueName, null) as string;

                string PasswordValue = Registry.GetValue(keyPath, passwordValueName, null) as string;


                if (string.IsNullOrEmpty(UserValue) || string.IsNullOrEmpty(PasswordValue))
                {
                    return false;
                }

                username = UserValue;
                password = PasswordValue;

                return true;

            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occured:{ex.Message}");
                return false;

            }

        }




    }
}
