/* This project is used to test classes, it should stay empty */
namespace RabbitOM.Labs
{
	internal class Program
	{
		static void Main( string[] args )
		{
		}
	}

	public sealed class Data
	{
		private readonly object _lock = new ();
		private string _value;

		public string Value { get => _value; }

		public void SetValue( string value )
		{
			lock ( _lock )
			{
				_value = value;
			}
		}
	}
}