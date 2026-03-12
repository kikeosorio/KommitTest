namespace doublyLinkedList.Services.Impl
{
	public class DisplayService : IDisplayServices
	{
		public string UpdateListLabel(Node Head)
		{
			Node current = Head;
			string result = "";

			while (current != null)
			{
				result += current.Data;

				if (current.Next != null)
					result += " <-> ";

				current = current.Next;
			}

			return result;
		}
	}
}
