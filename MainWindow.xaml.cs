namespace doublyLinkedList
{
	using doublyLinkedList.Services;
	using doublyLinkedList.Services.Impl;
	using doublyLinkedList.Validators;
	using System.Windows;
	using System.Windows.Controls;
	/// <summary>
	/// Lógica de interacción para MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		ILinkedListServices linkedListServices = new LinkedListServices();
		IDisplayServices displayServices = new DisplayService();
		private Node Head;
		private Node Tail;

		public MainWindow()
		{
			InitializeComponent();

		}

		private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			linkedListServices.InsertHead(new Node { Data = DataValidator.ValidateData(DataTextBox.Text) }, Head, Tail);
			ListLabel.Content = displayServices.UpdateListLabel(Head);
		}

		private void Button_Click_1(object sender, RoutedEventArgs e)
		{
			linkedListServices.Search(DataValidator.ValidateData(DataTextBox.Text), Head);
			ListLabel.Content = displayServices.UpdateListLabel(Head);
		}

		private void Button_Click_2(object sender, RoutedEventArgs e)
		{
			linkedListServices.InsertTail(new Node { Data = DataValidator.ValidateData(DataTextBox.Text) }, Head, Tail);
			ListLabel.Content = displayServices.UpdateListLabel(Head);
		}

		private void Button_Click_3(object sender, RoutedEventArgs e)
		{
			linkedListServices.RemoveByIndex(DataValidator.ValidateData(DataTextBox.Text), Head, Tail);
			ListLabel.Content = displayServices.UpdateListLabel(Head);
		}

		private void Button_Click_4(object sender, RoutedEventArgs e)
		{
			linkedListServices.RemoveByValue(DataValidator.ValidateData(DataTextBox.Text), Head, Tail);
			ListLabel.Content = displayServices.UpdateListLabel(Head);

		}

		private void Button_Click_5(object sender, RoutedEventArgs e)
		{
			linkedListServices.Size(Head);
			ListLabel.Content = displayServices.UpdateListLabel(Head);
		}
	}
}
