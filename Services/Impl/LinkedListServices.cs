using doublyLinkedList.Services.Impl;
using System;
using System.Collections.Generic;

namespace doublyLinkedList.Services
{
	public class LinkedListServices : ILinkedListServices
	{
		
		IDisplayServices displayServices = new DisplayService();
		void ILinkedListServices.InsertHead(Node node, Node Head, Node Tail)
		{
			if (Head == null)
			{
				Head = node;
				Tail = node;
				return;
			}

			node.Next = Head;
			Head.Prev = node;
			Head = node;
			displayServices.UpdateListLabel(Head);
		}

		void ILinkedListServices.InsertTail(Node node, Node Head, Node Tail)
		{
			if (Head == null)
			{
				Head = node;
				Tail = node;
				return;
			}

			Tail.Next = node;
			node.Prev = Tail;
			Tail = node;
			displayServices.UpdateListLabel(Head);
		}

		void ILinkedListServices.RemoveByIndex(int index, Node Head, Node Tail)
		{
			if (index < 0 || Head == null)
				return;

			Node current = Head;
			int i = 0;

			while (current != null && i < index)
			{
				current = current.Next;
				i++;
			}

			if (current == null)
				return;

			if (current.Prev != null)
				current.Prev.Next = current.Next;
			else
				Head = current.Next;

			if (current.Next != null)
				current.Next.Prev = current.Prev;
			else
				Tail = current.Prev;
			displayServices.UpdateListLabel(Head);
		}

		void ILinkedListServices.RemoveByValue(int value, Node Head, Node Tail)
		{
			Node current = Head;

			while (current != null)
			{
				if (current.Data == value)
				{
					if (current.Prev != null)
						current.Prev.Next = current.Next;
					else
						Head = current.Next;

					if (current.Next != null)
						current.Next.Prev = current.Prev;
					else
						Tail = current.Prev;

					return;
				}

				current = current.Next;
				displayServices.UpdateListLabel(Head);
			}
		}

		void ILinkedListServices.RemoveDuplicates(Node Head, Node Tail)
		{
			HashSet<int> seen = new HashSet<int>();
			Node current = Head;

			while (current != null)
			{
				Node next = current.Next;

				if (seen.Contains(current.Data))
				{
					if (current.Prev != null)
						current.Prev.Next = current.Next;
					else
						Head = current.Next;

					if (current.Next != null)
						current.Next.Prev = current.Prev;
					else
						Tail = current.Prev;
				}
				else
				{
					seen.Add(current.Data);
				}

				current = next;
			}
			displayServices.UpdateListLabel(Head);
		}

		void ILinkedListServices.Search(int value, Node Head)
		{
			Node current = Head;

			while (current != null)
			{
				if (current.Data == value)
				{
					Console.WriteLine("Value found");
					return;
				}

				current = current.Next;
			}

			Console.WriteLine("Value not found");
		}

		int ILinkedListServices.Size(Node Head)
		{
			int count = 0;
			Node current = Head;

			while (current != null)
			{
				count++;
				current = current.Next;
			}

			return count;
		}

	}
}
