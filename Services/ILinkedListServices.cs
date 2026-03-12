using System.Collections.Generic;
using System.Windows;
using System;

namespace doublyLinkedList.Services
{
	public interface ILinkedListServices
	{
		void InsertHead(Node node, Node Head, Node Tail);

		void InsertTail(Node node, Node Head, Node Tail);

		void RemoveByIndex(int index , Node Head, Node Tail);

		void RemoveByValue(int value , Node Head, Node Tail);

		void RemoveDuplicates(Node Head, Node Tail);

		void Search(int value, Node Head);
		int Size(Node Head);

	}
}
