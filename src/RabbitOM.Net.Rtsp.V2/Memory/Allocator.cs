using System;

namespace RabbitOM.Net.RtspV2.Memory
{
    public sealed class Allocator : IAllocator
    {
        public byte[] Rent( int size )
        {
            throw new NotImplementedException();
        }

        public void Return( byte[] buffer )
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}