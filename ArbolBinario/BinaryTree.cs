using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolBinario
{
    internal class BinaryTree
    {
        public Node Root;

        public BinaryTree()
        {
            Root = null;
        }

        // INSERT
        public void Insert(int data)
        {
            Root = InsertRecursive(Root, data);
        }

        private Node InsertRecursive(Node root, int data)
        {
            if (root == null)
                return new Node(data);

            if (data < root.Data)
                root.Left = InsertRecursive(root.Left, data);
            else if (data > root.Data)
                root.Right = InsertRecursive(root.Right, data);

            return root;
        }

        // SEARCH
        public bool Search(int data)
        {
            return SearchRecursive(Root, data);
        }

        private bool SearchRecursive(Node root, int data)
        {
            if (root == null)
                return false;

            if (data == root.Data)
                return true;

            if (data < root.Data)
                return SearchRecursive(root.Left, data);
            else
                return SearchRecursive(root.Right, data);
        }

        // DELETE
        public void Delete(int data)
        {
            Root = DeleteRecursive(Root, data);
        }

        private Node DeleteRecursive(Node root, int data)
        {
            if (root == null)
                return root;

            if (data < root.Data)
                root.Left = DeleteRecursive(root.Left, data);
            else if (data > root.Data)
                root.Right = DeleteRecursive(root.Right, data);
            else
            {
                // Case 1: no children
                if (root.Left == null && root.Right == null)
                    return null;

                // Case 2: one child
                if (root.Left == null)
                    return root.Right;
                if (root.Right == null)
                    return root.Left;

                // Case 3: two children
                Node successor = root.Right;
                while (successor.Left != null)
                    successor = successor.Left;

                root.Data = successor.Data;
                root.Right = DeleteRecursive(root.Right, successor.Data);
            }
            return root;
        }
    }

}
