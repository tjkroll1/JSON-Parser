using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;

namespace JSON_Parser
{
   /// <summary>
   /// JSON Node for storing the data.
   /// </summary>
   public class JSON_Node
   {
      /// <summary>
      /// Default constructor
      /// </summary>
      public JSON_Node()
      {
         Key = "";
         IsListItem = false;
      }

      public JSON_Node(JSON_Node parent)
      {
         Key = "";
         Parent = parent;
         IsListItem = false;
      }

      /// <summary>
      /// Constructor with key parameter
      /// </summary>
      /// <param name="key"></param>
      public JSON_Node(string key)
      {
         Key = key;
         IsListItem = false;
      }

      /// <summary>
      /// Returns the child node with the specified key
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public JSON_Node GetChildNode(string key)
      {
         JSON_Node foundNode = null;

         if(Child != null && Child.Key != key)
         {
            List<JSON_Node> children = GetChildren();
            if (children.Count > 0)
            {
               foreach (JSON_Node child in children)
               {
                  if (child.Key == key)
                  {
                     foundNode = child;
                     break;
                  }
                  else
                  {
                     foundNode = child.GetChildNode(key);

                     if (foundNode != null)
                     {
                        break;
                     }
                  }
               }
            }
         }
         else
         {
            foundNode = Child;
         }

         return foundNode;
      }

      /// <summary>
      /// Returns the sibling node with the specified key
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public JSON_Node GetSiblingNode(string key)
      {
         JSON_Node siblingNode = null;
         JSON_Node currentNode = Next;
         while (currentNode != null)
         {
            if(currentNode.Key == key)
            {
               siblingNode = currentNode;
               break;
            }

            currentNode = currentNode.Next;
         }

         return siblingNode;
      }

      /// <summary>
      /// Returns a list of sibling nodes
      /// </summary>
      /// <returns></returns>
      public List<JSON_Node> GetSiblingNodes()
      {
         List<JSON_Node> nodes = new List<JSON_Node>();

         JSON_Node currentNode = Next;
         while(currentNode != null)
         {
            nodes.Add(currentNode);
            currentNode = currentNode.Next;
         }

         return nodes;
      }

      /// <summary>
      /// Returns the children nodes
      /// </summary>
      /// <returns></returns>
      public List<JSON_Node> GetChildren()
      {
         List<JSON_Node> nodes = new List<JSON_Node>();
         if(Child != null)
         {
            nodes = Child.GetSiblingNodes();
            nodes.Add(Child);
         }
         return nodes;
      }

      /// <summary>
      /// Returns true if the node contains a child node
      /// with the specified key.
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public bool ContainsKey(string key)
      {
         return GetChildNode(key) != null;
      }

      // Adding a contains value function will be expensive!

      /// <summary>
      /// Returns the string value of the specified key
      /// </summary>
      /// <param name="key"></param>
      /// <returns></returns>
      public string GetValue(string key)
      {
         JSON_Node foundChildNode = GetChildNode(key);
         return foundChildNode != null ?
            foundChildNode.Value : "";
      }

      /// <summary>
      /// The Key of the node
      /// </summary>
      public string Key
      {
         get;
         set;
      }

      public string Value
      {
         get;
         set;
      }

      /// <summary>
      /// The Parent of the node
      /// </summary>
      public JSON_Node Parent
      {
         get;
         set;
      }

      /// <summary>
      /// The Child of the node
      /// </summary>
      public JSON_Node Child
      {
         get;
         set;
      }

      /// <summary>
      /// The previous node of this item
      /// </summary>
      public JSON_Node Previous
      {
         get;
         set;
      }

      /// <summary>
      /// The next node of this item
      /// </summary>
      public JSON_Node Next
      {
         get;
         set;
      }

      public bool IsListItem
      {
         get;
         set;
      }
   } // End JSON_Node
}
