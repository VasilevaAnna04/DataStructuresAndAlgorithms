using System;

namespace DataStructuresAndAlgorithms
{
    public class BinaryNode<T>
    {
        public int Key { get; set; }
        public T Value { get; set; }
        public BinaryNode<T> Parent { get; set; }
        public BinaryNode<T> Left { get; set; }
        public BinaryNode<T> Right { get; set; }

        public BinaryNode(int key, T value)
        {
            Key = key;
            Value = value;
            Parent = null;
            Left = null;
            Right = null;
        }

        public BinaryNode()
        {
            Key = int.MaxValue;
            Value = default;
            Parent = null;
            Left = null;
            Right = null;
        }

        public override string ToString()
        {
            string ret = string.Format("(Key = {0} Value = {1})", Key, Value);
            if (Parent != null) ret += string.Format(" Parent key={0}", Parent.Key);
            if (Left != null) ret += string.Format(" Left key={0}", Left.Key);
            if (Right != null) ret += string.Format(" Right key={0}", Right.Key);
            return ret;
        }
    }

    public class BinaryTree<T> where T : IComparable
    {
        public BinaryNode<T> Root { get; set; }

        public BinaryTree()
        {
            Root = null;
        }

        public void Add(int key, T value)
        {
            if (Root == null)
            {
                Root = new BinaryNode<T>(key, value);
                return;
            }

            BinaryNode<T> existing = SearchByKey(key);
            if (existing != null)
            {
                existing.Value = value;
                return;
            }

            BinaryNode<T> currentNode = Root;
            BinaryNode<T> newNode = new BinaryNode<T>(key, value);

            while (true)
            {
                if (currentNode.Key > key)
                {
                    if (currentNode.Left == null)
                    {
                        currentNode.Left = newNode;
                        newNode.Parent = currentNode;
                        LeftRotationIfNeeded(currentNode);
                        return;
                    }
                    else
                    {
                        currentNode = currentNode.Left;
                    }
                }
                else
                {
                    if (currentNode.Right == null)
                    {
                        currentNode.Right = newNode;
                        newNode.Parent = currentNode;
                        LeftRotationIfNeeded(currentNode);
                        return;
                    }
                    else
                    {
                        currentNode = currentNode.Right;
                    }
                }
            }
        }

        public BinaryNode<T> SearchByKey(int key)
        {
            BinaryNode<T> currentNode = Root;

            while (currentNode != null)
            {
                if (currentNode.Key == key) return currentNode;

                if (currentNode.Key > key)
                {
                    if (currentNode.Left != null)
                        currentNode = currentNode.Left;
                    else
                        return null;
                }
                else
                {
                    if (currentNode.Right != null)
                        currentNode = currentNode.Right;
                    else
                        return null;
                }
            }
            return null;
        }

        public bool DeleteByKey(int key)
        {
            BinaryNode<T> nodeToRemove = SearchByKey(key);
            if (nodeToRemove == null) return false;

            BinaryNode<T> parent = nodeToRemove.Parent;
            BinaryNode<T> left = nodeToRemove.Left;
            BinaryNode<T> right = nodeToRemove.Right;

            if (Root == nodeToRemove)
            {
                BinaryNode<T> minNode = right != null ? right : left;
                minNode = FindMin(minNode);
                int tempKey = minNode.Key;
                T tempValue = minNode.Value;
                DeleteByKey(tempKey);
                nodeToRemove.Key = tempKey;
                nodeToRemove.Value = tempValue;
                return true;
            }

            if (left == null && right == null)
            {
                if (parent.Right == nodeToRemove)
                    parent.Right = null;
                else
                    parent.Left = null;
                return true;
            }

            if (right == null)
            {
                left.Parent = parent;
                if (parent.Right == nodeToRemove)
                    parent.Right = left;
                else
                    parent.Left = left;
                return true;
            }

            if (left == null)
            {
                right.Parent = parent;
                if (parent.Right == nodeToRemove)
                    parent.Right = right;
                else
                    parent.Left = right;
                return true;
            }

            if (right != null && left != null)
            {
                BinaryNode<T> minNode = FindMin(right);

                if (minNode == right)
                {
                    minNode.Left = left;
                    left.Parent = minNode;
                    minNode.Parent = parent;

                    if (nodeToRemove == parent.Right)
                        parent.Right = minNode;
                    else
                        parent.Left = minNode;

                    return true;
                }

                else
                {
                    minNode.Left = left;
                    minNode.Right = right;
                    right.Parent = minNode;
                    left.Parent = minNode;
                    minNode.Parent.Left = null;
                    minNode.Parent = parent;

                    if (nodeToRemove == parent.Right)
                        parent.Right = minNode;
                    else
                        parent.Left = minNode;

                    return true;
                }
            }
            return false;
        }

        public int Height(BinaryNode<T> currentNode)
        {
            if (currentNode == null) return 0;
            int lHeight = Height(currentNode.Left);
            int rHeight = Height(currentNode.Right);
            return Math.Max(lHeight, rHeight) + 1;
        }

        public BinaryNode<T> FindMin(BinaryNode<T> node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        public BinaryNode<T> FindMax(BinaryNode<T> node)
        {
            while (node.Right != null)
                node = node.Right;
            return node;
        }

        public BinaryNode<T> Next(BinaryNode<T> node)
        {
            if (node != null)
            {
                if (node.Right != null)
                    return FindMin(node.Right);

                BinaryNode<T> y = node.Parent;
                while (y != null && node == y.Right)
                {
                    node = y;
                    y = y.Parent;
                }
                return y;
            }
            return null;
        }

        public BinaryNode<T> Prev(BinaryNode<T> node)
        {
            if (node != null)
            {
                if (node.Left != null)
                    return FindMax(node.Left);

                BinaryNode<T> y = node.Parent;
                while (y != null && node == y.Left)
                {
                    node = y;
                    y = y.Parent;
                }
                return y;
            }
            return null;
        }

        public void LeftRotation(BinaryNode<T> node)
        {
            if (node.Right != null)
            {
                BinaryNode<T> rightNode = node.Right;
                node.Right = rightNode.Left;

                if (rightNode.Left != null)
                    rightNode.Left.Parent = node;

                rightNode.Parent = node.Parent;

                if (node.Parent == null)
                    Root = rightNode;
                else if (node == node.Parent.Left)
                    node.Parent.Left = rightNode;
                else
                    node.Parent.Right = rightNode;

                rightNode.Left = node;
                node.Parent = rightNode;
            }
        }

        public void RightRotation(BinaryNode<T> node)
        {
            if (node.Left != null)
            {
                BinaryNode<T> leftNode = node.Left;
                node.Left = leftNode.Right;

                if (leftNode.Right != null)
                    leftNode.Right.Parent = node;

                leftNode.Parent = node.Parent;

                if (node.Parent == null)
                    Root = leftNode;
                else if (node == node.Parent.Right)
                    node.Parent.Right = leftNode;
                else
                    node.Parent.Left = leftNode;

                leftNode.Right = node;
                node.Parent = leftNode;
            }
        }

        public bool IsBalanced()
        {
            return CheckBalance(Root) != -1;
        }

        private int CheckBalance(BinaryNode<T> node)
        {
            if (node == null)
                return 0;

            int leftHeight = CheckBalance(node.Left);
            if (leftHeight == -1)
                return -1;

            int rightHeight = CheckBalance(node.Right);
            if (rightHeight == -1)
                return -1;

            int balanceFactor = leftHeight - rightHeight;
            if (Math.Abs(balanceFactor) > 1)
                return -1;

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        private void LeftRotationIfNeeded(BinaryNode<T> node)
        {
            if (!IsBalanced())
            {
                LeftRotation(node);
            }
        }

        public void Clean()
        {
            Root = new BinaryNode<T>();
        }
    }
}