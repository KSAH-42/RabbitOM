using System;

namespace RabbitOM.Net.RtspV2.Memory
{
	public struct Buffer : IDisposable
	{
		private readonly IAllocator _allocator;

		private byte[] _value;




		public Buffer ( IAllocator allocator , byte[] buffer )
		{
			ArgumentNullException.ThrowIfNull( allocator );
			ArgumentNullException.ThrowIfNull( buffer );
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual( 0 , buffer.Length );

			_allocator = allocator;
		}




		public bool HasValue
		{
			get => _value != null;
		}

		public byte[] Value
		{
			get => _value;
		}





		public void Dispose()
		{
			if ( _value == null )
			{
				return;
			}

			_allocator.Return( _value );
			_value = null;
		}
	}
}
