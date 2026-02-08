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
   public class JSON_Base
   {
      /// <summary>
      /// Default constructor
      /// </summary>
      public JSON_Base()
      {
         FilePath = "";
         Node = null;
      }

      /// <summary>
      /// Constructor with file path parameter
      /// </summary>
      /// <param name="filePath"></param>
      public JSON_Base(string filePath)
      {
         SetFilePath(filePath);
         Node = null;
      }

      /// <summary>
      /// Returns the child node of a given key.
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public JSON_Node GetChild(string key)
      {
         return Node != null ? Node.GetChildNode(key) : null;
      }

      /// <summary>
      /// Returns the value of the node.
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public string GetValue(string key)
      {
         return Node != null ? Node.GetValue(key) : "";
      }

      /// <summary>
      /// Get the first valid node
      /// </summary>
      /// <returns></returns>
      public JSON_Node GetFirstNode()
      {
         // The first child node is the first valid node.
         return Node.Child;
      }

      /// <summary>
      /// Set the file path of the JSON file
      /// </summary>
      /// <param name="filePath"></param>
      public void SetFilePath(string filePath)
      {
         FilePath = filePath;
      }

      /// <summary>
      /// The path to the JSON file.
      /// </summary>
      public string FilePath
      {
         get;
         protected set;
      }

      /// <summary>
      /// The JSON node to store the JSON data.
      /// </summary>
      public static JSON_Node Node
      {
         get;
         protected set;
      }
   } // End JSON_Base
}
