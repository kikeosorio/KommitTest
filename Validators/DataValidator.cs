namespace doublyLinkedList.Validators
{
	static class DataValidator
	{

		public  static int ValidateData(string data)
		{
			if (int.TryParse(data, out int value))
				return value;
			else
				throw new System.Exception("Invalid data. Please enter a valid integer.");
		}
	}
}
