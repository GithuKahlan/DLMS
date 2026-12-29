using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DLMS_DataAccess;
namespace DLMS_Business
{
    public  class clsApplicationTypes
    {
        public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set;}
        public float ApplicationFees { get; set;}


        public clsApplicationTypes()
        {

            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = 0;
            Mode = enMode.AddNew;
        }

        public clsApplicationTypes(int ApplicationTypeID,string ApplicationTypeTitle,float ApplicationFees)
        {
            this.ApplicationTypeID = ApplicationTypeID;
           this.ApplicationTypeTitle = ApplicationTypeTitle;
           this.ApplicationFees = ApplicationFees;

            Mode = enMode.Update;

        }
            

            

        private bool _AddApplicationType()
        {
            //call dataAccesslayer

            this.ApplicationTypeID = clsApplicationTypesData.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);

            return (this.ApplicationTypeID != -1);

        }


        private bool _UpdateApplicationType()
        {

            return (clsApplicationTypesData.UpdateApplicationTypes(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees));
        
        }


        public static clsApplicationTypes Find(int ApplicationTypeID)
        {

            string ApplicationTypeTitle = "";
            float ApplicationFees = 0;

            if (clsApplicationTypesData.GetApplicationTypesInfoByID((int)ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees))
                return new clsApplicationTypes(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);

            else
                return null;
           

        }

        public static DataTable GetAllAppllicationTypes()
        {

            return clsApplicationTypesData.GetAllApplicationTypes();

        }


        public bool Save()
        {

            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                      
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateApplicationType();

            }

            return false;

        }

    }
}
