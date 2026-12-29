using DLMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DLMS_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew=0, Update=1 }
        public enMode Mode=enMode.AddNew;

        public int DetainID  {get; set; }    
        public int LicenseID { get; set; }

        public DateTime DetainedDate { get; set; }

        public float FineFees { get; set; }
        public int CreatedByUserID {  get; set; }

        public clsUser CreatedByUserIDInfo {  get; set; }   

        public DateTime ReleasedDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public bool IsReleased {  get; set; }

        public clsUser ReleasedByUserInfo {  get; set; }

        public int ReleasedApplicationID {  get; set; } 



        public clsDetainedLicense()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainedDate= DateTime.Now;

            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleasedDate=DateTime.MaxValue;
            this.ReleasedByUserID = -1;
            this.ReleasedApplicationID = -1;

            Mode = enMode.AddNew;

        }


        public clsDetainedLicense(int DetainID,int LicenseID,DateTime DetainDate, float FineFees, int CreatedByUserID,bool IsReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID )
        {


            this.DetainID= DetainID;
            this.LicenseID= LicenseID;
            this.DetainedDate = DetainDate;
            this.FineFees= FineFees;
            this.CreatedByUserID= CreatedByUserID;
            this.CreatedByUserIDInfo = clsUser.FindByUserID(this.CreatedByUserID);
            this.IsReleased = IsReleased;
            this.ReleasedDate= ReleaseDate;
            this.ReleasedByUserID= ReleasedByUserID;
            this.ReleasedApplicationID = ReleaseApplicationID;
            if (this.ReleasedByUserID > 0)
                this.ReleasedByUserInfo = clsUser.FindByUserID(this.ReleasedByUserID);
            else
                this.ReleasedByUserInfo = null;

            Mode = enMode.Update;

        }



        private bool _AddNewDetainedLicense()
        {

            this.DetainID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID, this.DetainedDate, this.FineFees, this.CreatedByUserID);

            return (this.DetainID != -1);


        }

        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainID, this.LicenseID,this.DetainedDate, this.FineFees, this.CreatedByUserID);
        }


        public static clsDetainedLicense Find(int DetainID)
        {
            int LicenseID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.MaxValue;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByID(DetainID, ref LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
                return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);

            else
                return null;


        }


        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }


        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {

            int DetainID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.MaxValue;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(LicenseID, ref DetainID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
                return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);

            else
                return null;



        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateDetainedLicense();

            }

            return false;
        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ReleaseApplicationID)
        {

            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainID, ReleasedByUserID, ReleaseApplicationID);

        }


    }
}
