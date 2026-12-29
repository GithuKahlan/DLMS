using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLMS__Driving_License_Management_System.GlobalClasses
{
    public class clsUtil
    {


        public static bool CreateFolderDoesNotExist(string destinationFolder)
        {
            if (!Directory.Exists(destinationFolder))
            {
                try
                {
                    Directory.CreateDirectory(destinationFolder);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating folder: " + ex.Message, "Folder Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            // Return true if the folder ALREADY exists, so operations can continue
            return true;
        }

        public static string GenerateGUID()
        {
            return  Guid.NewGuid().ToString();
        }
        public static string ReplaceFileNameWithGUID(string SourceFile)
        {

            string fileName=SourceFile;
            FileInfo fi=new FileInfo(fileName);
            string extn=fi.Extension;
            return GenerateGUID() + extn;

          
        }

        public static bool CopyImageToProjectImagesFoldeer(ref string sourceFile)
        {
            string DestinationFolder = @"C:\DVLD-People-Images\";
            



            if(!CreateFolderDoesNotExist(DestinationFolder))
            {
                return false;
            }

            string destinationFolder= DestinationFolder+ ReplaceFileNameWithGUID(sourceFile);

            try
            {
                 File.Copy(sourceFile, destinationFolder,true);

            }

            catch(IOException iox)
            {

                MessageBox.Show("Error processing image file: " + iox.Message, "Image error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFolder;
            return true;

        }


    }
}
