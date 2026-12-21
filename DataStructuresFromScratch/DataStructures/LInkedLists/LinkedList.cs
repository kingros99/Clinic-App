
using System.Collections;
using System.Security.AccessControl;

namespace DataStructures.LinkedList
{
    public class LinkedList<T> : IEnumerable<T>
    {
        private Node<T> head;
        private Node<T> tail;
        private int _Length;

        public bool IsEmpty => head == null && tail == null;

        public int Length
        {
            get
            {
                return _Length;
            }
        }

        // Last valid index; -1 when the list is empty.
        private int index
        {
            get
            {
                return _Length - 1;
            }
        }

        public T this[int index]
        {
            get
            {
                return FindByIndex(index).Value;
            }
            set
            {
                ReplaceAt(value, index);
            }
        }

        public LinkedList()
        {
            _Length = 0;
            head = null;
            tail = null;
        }

        public void DeleteFromBegining()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("List is empty.");
            }

            head = head.next;
            _Length--;

            if (_Length == 0)
            {
                tail = head = null;
            }
            else
            {
                head.previous = null;
            }
        }


        public void DeleteFromEnd()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("List is empty.");
            }

            tail = tail.previous;
            _Length--;

            if (_Length == 0)
            {
                tail = head = null;
            }
            else
            {
                tail.next = null;
            }
        }

        public void insertAtBegining(T value)
        {
            if (IsEmpty)
            {
                InsertAtEnd(value);
            }
            else
            {
                var newNode = new Node<T>(value);
                newNode.next = head;
                head.previous = newNode;
                head = newNode;
                _Length++;
            }
        }

        public void InsertAtEnd(T value)
        {
            var newNode = new Node<T>(value);

            if (head is null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.next = newNode;
                newNode.previous = tail;
                tail = newNode;
            }

            _Length++;
        }

        public void PrintList()
        {
            Console.Write("[");

            var node = head;
            while (node != null)
            {
                if (node.next != null)
                {
                    Console.Write($"{node.Value},");
                }
                else
                {
                    Console.Write($"{node.Value}");
                }

                node = node.next;
            }

            Console.WriteLine("]");
        }

        private Node<T> FindByIndex(int index)
        {
            if (index < 0 || index > this.index)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), "Index is out of range.");
            }

            var node = head;
            var start = 0;

            while (node != null && start <= index)
            {
                if (start == index)
                {
                    return node;
                }

                start++;
                node = node.next;
            }

            return null;
        }

        public void InsertAfter(T value, int index)
        {
            if (index < 0 || index > this.index)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), "Index is out of range.");
            }

            if (index == this.index)
            {
                InsertAtEnd(value);
                return;
            }

            var newNode = new Node<T>(value);
            var nodeToInsertAfter = FindByIndex(index);

            newNode.next = nodeToInsertAfter.next;
            newNode.previous = nodeToInsertAfter;
            nodeToInsertAfter.next.previous = newNode;
            nodeToInsertAfter.next = newNode;

            _Length++;
        }

        // Replaces the node at the specified index without changing Length.
        //need a look

        public void ReplaceAt(T value, int index)
        {
            var newNode = new Node<T>(value);

            if (index == 0 && this.IsEmpty)
            {
                insertAtBegining(value);
                return;
            }
            if (index < 0 || index > this.index)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), "Index is out of range.");
            }


            var nodeToInsertAt = FindByIndex(index);

            newNode.next = nodeToInsertAt.next;
            newNode.previous = nodeToInsertAt.previous;

            if (nodeToInsertAt.previous is not null)
            {
                nodeToInsertAt.previous.next = newNode;
            }

            if (nodeToInsertAt.next is not null)
            {
                nodeToInsertAt.next.previous = newNode;
            }

            if (index == this.index)
            {
                tail = newNode;
            }

            else if (index == 0)
            {
                head = newNode;
            }

            nodeToInsertAt.next = null;
            nodeToInsertAt.previous = null;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index > this.index)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index), "Index is out of range.");
            }

            if (index == 0)
            {
                DeleteFromBegining();
                return;
            }

            if (index == this.index)
            {
                DeleteFromEnd();
                return;
            }

            var nodeToDelete = FindByIndex(index);
            nodeToDelete.previous.next = nodeToDelete.next;
            nodeToDelete.next.previous = nodeToDelete.previous;

            nodeToDelete.next = nodeToDelete.previous = null;
            _Length--;
        }

        public void MergeSort (Comparison<T>compare)
        {

            if (_Length <= 1) return;
            head = MergeSortR(head, _Length, compare);

            // tail changed after sort 
            tail = head;
            while (tail.next!= null)
            {
                tail= tail.next;
            }


        }

        private static Node<T> MergeSortR(Node<T> start, int length, Comparison<T> compare)
        {
            // we will use length to splite the linked list instead of (FAST AND SLOW ) method bec we already know it 
            // length here indicate to the number of nodes 
            // base case if we have one node or 0  so stop divide
            if (length <= 1) return start;
            //  number of nodes in left side 
            int LL = length / 2;
            // numder of nodes in right side 
            int RL = length - LL;
            Node<T> med = start;
            //  for loop to get the med of linked list 

            for (int i = 1; i < LL; i++)
            {
                med = med.next;
            }
            //  right side does not have head after divide 
            Node<T> righthead = med.next;

            // divide 
            med.next = null;
            righthead.previous = null;


            Node<T> left = MergeSortR(start, LL, compare);

            Node<T> right = MergeSortR(righthead, RL, compare);

            return Merge(left, right, compare);

        }


        private  static Node<T> Merge(Node<T> left, Node<T> right, Comparison<T> compare)
        {
            // Dummy node -->  it is a fake node we will use as a head of the linked list that will store the sorted elements
            // instead of make a condition for first element 
            // this node we do not care about the type of its stored data we just need the pointer 
            // so we will make it default

            Node<T> dummy = new Node<T>(default(T));
            Node<T> temp = dummy;
            // compare two lists while they have elements 
            while (left != null && right != null)
            {
                // if left smaller than or equal right move to the temp
            if (compare(left.Value, right.Value) <= 0)
                {
                    temp.next= left;
                    left.previous = temp;
                    left = left.next;  
                }else
                {

                    temp.next = right;
                    right.previous = temp;
                    right= right.next;
                }

                temp = temp.next;
            }
            // check if there a remaining nodes in left or right
            if (left != null)
            {
                temp.next = left;
                left.previous= temp;
            } else if (right != null)
            {
                temp.next= right;
                right.previous= temp;
            }

            // return the first node from dummy poiter 
            Node<T> newhead = dummy.next;

           
           
                newhead.previous = null;
            
            return newhead;


        }

        public IEnumerator<T> GetEnumerator()
        {
            Node<T> current = head;
            while (current != null)
            {
                yield return current.Value;
                current = current.next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}