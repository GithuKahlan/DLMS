using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DLMS_DataAccess;

namespace DLMS_Business
{
    public class clsTestType
    {

      public enum enMode {AddNew=0,Update=1 };

        public enMode Mode = enMode.AddNew;

        public enum enTestType {VisionTest=1,WrittenTest=2,StreetTest=3};

        public clsTestType.enTestType ID { set; get;}

        public string TestTitle { set; get;}
        public string Description { set; get;}
        public float Fees { set; get; }


        public clsTestType()
        {
            this.ID = clsTestType.enTestType.VisionTest;
            this.TestTitle = "";
            this.Description = "";
            this.Fees = 0;
            this.Mode = enMode.AddNew;
        }


        public clsTestType(clsTestType.enTestType ID,string TestTitle,string Description,float Fees)
        {
            this.ID = ID;
            this.Description=Description;
            this.TestTitle = TestTitle;
            this.Fees = Fees;
            this.Mode = enMode.Update;
        }
            


        private bool _AddNewTestType()
        {


            this.ID = (clsTestType.enTestType)clsTestTypesData.AddNewTestType(this.TestTitle, this.Description, this.Fees);
            return ((int)this.ID != -1);
        }


        private bool _UpdateTestType()
        {

            return clsTestTypesData.UpdateTestType((int)this.ID, this.TestTitle, this.Description, this.Fees);

        }



        public static clsTestType Find(clsTestType.enTestType ID)
        {

            string TestTitle="", Description = "";
            float Fees = 0;

            if (clsTestTypesData.GetTestTypeInfoByID((int)ID, ref TestTitle, ref Description, ref Fees))
                return new clsTestType(ID, TestTitle, Description, Fees);

            else
                return null;

        }


        public static DataTable GetAllTestTypes()
        {

            return clsTestTypesData.GetAllTestTypes();

        }



        public bool Save()
        {

            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewTestType())
                    {
                        Mode = enMode.Update;
                        return true;
                     
                    }

                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateTestType();


            }

            return false;


        }


    }
}
