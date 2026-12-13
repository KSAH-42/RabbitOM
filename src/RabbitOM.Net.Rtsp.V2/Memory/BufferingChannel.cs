using System;
using System.Collections.Generic;
using System.Threading;

#pragma warning disable CS0169

namespace RabbitOM.Net.RtspV2.Memory
{
    public sealed class BufferingChannel : IDisposable
    {
        private readonly object _lock;
        private readonly Queue<byte> _queue;
        private readonly int _maximum;
        private readonly IAllocator _allocator;






        public BufferingChannel( IAllocator allocator )
        {
            throw new NotImplementedException();
        }

        public BufferingChannel( IAllocator allocator , int maximum )
        {
            throw new NotImplementedException();
        }





        public static bool Wait( BufferingChannel channel , WaitHandle cancelationHandle )
        {
            throw new NotImplementedException();
        }

        public static bool Wait( BufferingChannel channel , WaitHandle cancelationHandle , TimeSpan timeout )
        {
            throw new NotImplementedException();
        }





        public void WriteBuffer( byte[] buffer )
        {
            throw new NotImplementedException();
        }

        public Buffer ReadBuffer()
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}

#pragma warning restore CS0169