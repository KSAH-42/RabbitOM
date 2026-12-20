using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace RabbitOM.Net.Rtsp
{
    using RabbitOM.Threading;

    public partial class RtspConcurrentQueue<TElement> : IEnumerable , IEnumerable<TElement> , ICollection, IReadOnlyCollection<TElement>
    {
        private readonly object _lock;

        private readonly ManualResetEventSlim _eventHandle;

        private readonly Queue<TElement> _collection;

        private readonly Scope _scope;

        private readonly int _maximum;





        public RtspConcurrentQueue() : this( 25000 )
        {
        }


        public RtspConcurrentQueue( int maximum )
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual( maximum , 0 );

            _maximum    = maximum;
            _lock       = new object();
            _collection = new Queue<TElement>( maximum );
            _eventHandle= new ManualResetEventSlim( false );
            _scope      = new Scope( this );
        }






        public object SyncRoot
        {
            get
            {
                return _lock;
            }
        }

        public bool IsSynchronized
        {
            get
            {
                return true;
            }
        }

        public int Count
        {
            get
            {
                lock ( _lock )
                {
                    return _collection.Count;
                }
            }
        }

        public bool IsEmpty
        {
            get
            {
                lock ( _lock )
                {
                    return _collection.Count == 0 ;
                }
            }
        }

        protected Queue<TElement> Items
        {
            get
            {
                return _collection;
            }
        }

        private ManualResetEventSlim EventHandle
        {
            get
            {
                return _eventHandle;
            }
        }






        public static bool Wait( RtspConcurrentQueue<TElement> queue )
        {
            ArgumentNullException.ThrowIfNull( queue );

            return queue.EventHandle.TryWait();
        }

        public static bool Wait( RtspConcurrentQueue<TElement> queue , WaitHandle cancellationHandle )
        {
            ArgumentNullException.ThrowIfNull( queue );
            ArgumentNullException.ThrowIfNull( cancellationHandle );

            return queue.EventHandle.TryWait( cancellationHandle );
        }

        public static bool Wait( RtspConcurrentQueue<TElement> queue , TimeSpan timeout )
        {
            ArgumentNullException.ThrowIfNull( queue );

            return queue.EventHandle.TryWait( timeout );
        }

        public static bool Wait(RtspConcurrentQueue<TElement> queue, TimeSpan timeout, WaitHandle cancellationHandle )
        {
            ArgumentNullException.ThrowIfNull( queue );
            ArgumentNullException.ThrowIfNull( cancellationHandle );

            return queue.EventHandle.TryWait( timeout, cancellationHandle);
        }






        IEnumerator IEnumerable.GetEnumerator()
        {
            lock ( _lock )
            {
                return _collection.ToList().GetEnumerator();
            }
        }

        public IEnumerator<TElement> GetEnumerator()
        {
            lock ( _lock )
            {
                return _collection.ToList().GetEnumerator();
            }
        }

        public bool Any()
        {
            lock ( _lock )
            {
                return _collection.Count > 0;
            }
        }

        public void CopyTo(Array array, int index)
        {
            lock ( _lock )
            {
                _collection.CopyTo( array as TElement[] , index );
            }
        }

        public void Enqueue( TElement element )
        {
            ArgumentNullException.ThrowIfNull( element );

            if ( ! OnValidate( element ) )
            {
                throw new ArgumentException( nameof( element ) );
            }

            lock ( _lock )
            {
                using ( _scope )
                {
                    if ( _collection.Count >= _maximum )
                    {
                        _collection.Dequeue();
                    }

                    _collection.Enqueue( element );
                }
            }
        }

        public TElement Dequeue()
        {
            lock ( _lock )
            {
                using ( _scope )
                {
                    return _collection.Dequeue();
                }
            }
        }

        public bool TryEnqueue( TElement element )
        {
            ArgumentNullException.ThrowIfNull( element );

            if ( ! OnValidate( element ) )
            {
                return false;
            }

            lock ( _lock )
            {
                using ( _scope )
                {
                    if ( _collection.Count >= _maximum )
                    {
                        _collection.Dequeue();
                    }

                    _collection.Enqueue( element );

                    return true;
                }
            }
        }

        public bool TryDequeue( out TElement result )
        {
            result = default;

            lock ( _lock )
            {
                using ( _scope )
                {
                    if ( _collection.Count <= 0 )
                    {
                        return false;
                    }

                    result = _collection.Dequeue();

                    return true;
                }
            }
        }

        public void Clear()
        {
            lock ( _lock )
            {
                using ( _scope )
                {
                    _collection.Clear();
                }
            }
        }






        protected virtual bool OnValidate( TElement element )
        {
            return true;
        }
    }
}
