using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

namespace JSON_Parser
{
   /// <summary>
   /// Class for reading in a JSON file.
   /// </summary>
   public class JSON_Reader : JSON_Base
   {
      /// <summary>
      /// Default constructor
      /// </summary>
      public JSON_Reader()
      {
         FilePath = "";
         Node = null;
      }

      /// <summary>
      /// Constructor with file path parameter
      /// </summary>
      /// <param name="filePath"></param>
      public JSON_Reader(string filePath)
      {
         SetFilePath(filePath);
         ParseFile(filePath);
         Node = null;
      }

      /// <summary>
      /// Parse a JSON file with
      /// the stored file path.
      /// </summary>
      /// <returns>True if parsing was successful</returns>
      public bool ParseFile()
      {
         return ParseFile(FilePath);
      }

      /// <summary>
      /// Parse the given JSON file.
      /// </summary>
      /// <param name="filePath"></param>
      /// <returns>True if parsing was successful</returns>
      public bool ParseFile(string filePath)
      {
         bool parseSuccess = true;
         FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

         int length = (int)fileStream.Length;
         byte[] buffer = new byte[length];
         int count = 0;
         int sum = 0;

         while((count = fileStream.Read(buffer, sum, length - sum)) > 0)
         {
            sum += count;
         }

         fileStream.Close();

         List<char> chars = new List<char>();

         foreach (byte b in buffer)
         {
            chars.Add((char)b);
         }

         string key = "";
         string val = "";
         int index = 0;

         Node = new JSON_Node();
         try
         {
            Node = Read_i(Node, key, val, index, chars);
         }
         catch
         {
            parseSuccess = false;
         }

         return parseSuccess;
      }

      /// <summary>
      /// Parses the data and stores the data
      /// </summary>
      /// <param name="currentNode"></param>
      /// <param name="key"></param>
      /// <param name="value"></param>
      /// <param name="index"></param>
      /// <param name="chars"></param>
      /// <returns></returns>
      private JSON_Node Read_i(JSON_Node currentNode, string key, string value, int index, List<char> chars)
      {
         char c = index < chars.Count ? chars[index] : '0';

         if(currentNode == null || index == chars.Count)
         {
            return currentNode;
         }
         else if(c == '}')
         {
            //return currentNode.Parent;
            return Read_i(currentNode.Parent, "", "", ++index, chars);
         }
         else if(c == '{')
         {
            currentNode.Child = new JSON_Node(currentNode); // Setting the parent node of the child
            return Read_i(currentNode.Child, "", "", ++index, chars);
         }
         // We need to create a sibling node.
         else if(c == ',')
         {
            currentNode.Next = new JSON_Node(currentNode.Parent);
            currentNode.Next.Previous = currentNode;
            return Read_i(currentNode.Next, "", "", ++index, chars);
         }
         else if(c == '\"' && key == "")
         {
            ++index;
            ParseKeyValue(ref key, ref index, chars);
            currentNode.Key = key;
            return Read_i(currentNode, key, value, ++index, chars);
         }
         else if (c == '\"' && key != "")
         {
            ++index;
            ParseKeyValue(ref value, ref index, chars);
            currentNode.Value = value;
            return Read_i(currentNode, key, value, ++index, chars);
         }
         else if(c == '[')
         {
            currentNode.Child = ParseList(new JSON_Node(currentNode), "", ++index, chars);
            return Read_i(currentNode, "", "", ++index, chars);
         }
         else
         {
            return Read_i(currentNode, key, value, ++index, chars);
         }
      }

      /// <summary>
      /// Parses the key value attributes of the JSON file
      /// </summary>
      /// <param name="keyval"></param>
      /// <param name="index"></param>
      /// <param name="chars"></param>
      private void ParseKeyValue(ref string keyval, ref int index, List<char> chars)
      {
         if(chars[index] != '\"')
         {
            keyval += chars[index];
            index++;
            ParseKeyValue(ref keyval, ref index, chars);
         }
      }

      /// <summary>
      /// Parses a list defined by []
      /// </summary>
      /// <param name="currentNode"></param>
      /// <param name="listItem"></param>
      /// <param name="index"></param>
      /// <param name="chars"></param>
      /// <returns></returns>
      private JSON_Node ParseList(JSON_Node currentNode, string listItem, int index, List<char> chars)
      {
         // Note: Doesn't parse a list truly like boost::json parser does
         if(currentNode == null || chars[index] == ']')
         {
            return currentNode;
         }
         else if(chars[index] == ',')
         {
            currentNode.IsListItem = true;
            currentNode.Value = listItem;
            currentNode.Next = new JSON_Node();
            currentNode.Next.Previous = currentNode;
            return ParseList(currentNode.Next, "", ++index, chars);
         }
         else
         {
            listItem += chars[index];
            return ParseList(currentNode, listItem, ++index, chars);
         }
      }
   } // End JSON_Reader
}
