using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

namespace JSON_Parser
{
   /// <summary>
   /// Class for writing out a JSON file.
   /// </summary>
   public class JSON_Writer : JSON_Base
   {
      /// <summary>
      /// Default constructor
      /// </summary>
      public JSON_Writer()
      {
         FilePath = "";
         Node = null;
      }

      /// <summary>
      /// Parse a JSON file with
      /// the stored file path.
      /// </summary>
      /// <returns>True if parsing was successful</returns>
      public bool Write()
      {
         return Write(FilePath);
      }

      /// <summary>
      /// Parse the given JSON file.
      /// </summary>
      /// <param name="filePath"></param>
      /// <returns>True if parsing was successful</returns>
      public bool Write(string filePath)
      {
         bool parseSuccess = false;
         FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite);

         //int length = (int)fileStream.Length;
         //byte[] buffer = new byte[length];
         //int count = 0;
         //int sum = 0;

         //while((count = fileStream.Read(buffer, sum, length - sum)) > 0)
         //{
         //   sum += count;
         //}

         //fileStream.Close();

         Node = new JSON_Node();
         JSON_Node child = new JSON_Node();
         try
         {

         }
         catch
         {

         }

         return parseSuccess;
      }
   } // End JSON_Writer
}
