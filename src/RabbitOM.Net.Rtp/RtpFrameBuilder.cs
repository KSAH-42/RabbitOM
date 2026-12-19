// TODO: /!\ in this class, remove SequenceSorting and SequenceSorted events and add them into the jitter class. When it will be ready don't mark as with the obsolete attribute now, and dont remove the aggregator. Just removed only the sorts and that's it
using System;

namespace RabbitOM.Net.Rtp
{
    public abstract class RtpFrameBuilder : IMediaBuilder , IDisposable
    {
        public event EventHandler<RtpPacketAddingValueEventArgs> PacketAdding;

        public event EventHandler<RtpPacketAddedValueEventArgs> PacketAdded;

        public event EventHandler<RtpPacketsLostValueEventArgs> PacketsLost;

        public event EventHandler<RtpSequenceEventArgs> SequenceSorting;

        public event EventHandler<RtpSequenceEventArgs> SequenceSorted;

        public event EventHandler<RtpSequenceEventArgs> SequenceCompleted;

        public event EventHandler<RtpMediaBuildedValueEventArgs> MediaBuilded;

        public event EventHandler Cleared;





        private readonly IPacketAggregator _aggregator = new RtpPacketAggregator() { MaximumNumberOfPackets = 1000 };





        public int MaximumNumberOfPackets
        {
            get => _aggregator.MaximumNumberOfPackets;
            set => _aggregator.MaximumNumberOfPackets = value > 0 ? value : throw new ArgumentOutOfRangeException( nameof( value ) ); 
        }





        public void AddPacket( RtpPacket packet )
        {
            if ( packet == null )
            {
                throw new ArgumentNullException( nameof( packet ) );
            }

            var addingPacket = new RtpPacketAddingValueEventArgs( packet );

            try
            {
                OnPacketAdding( addingPacket );

                if ( ! addingPacket.CanContinue )
                {
                    return;
                }

                var lostResult = _aggregator.AddPacket( packet );

                OnPacketAdded( new RtpPacketAddedValueEventArgs( packet ) );

                if ( lostResult > 0 )
                {
                    OnPacketsLost( new RtpPacketsLostValueEventArgs( lostResult ) );
                }

                if ( _aggregator.IsSequenceTooLong )
                {
                    _aggregator.RemovePackets();
                    return;
                }

                if ( _aggregator.HasCompleteSequence )
                {
                    if ( _aggregator.HasUnOrderedSequence )
                    {
                        OnSequenceSorting( new RtpSequenceEventArgs( _aggregator.GetSequence() ) );

                        _aggregator.SortSequence();

                        OnSequenceSorted( new RtpSequenceEventArgs( _aggregator.GetSequence() ) );
                    }

                    OnSequenceCompleted( new RtpSequenceEventArgs( _aggregator.GetSequence() ) );

                    _aggregator.RemovePackets();
                }
            }
            catch ( Exception )
            {
                _aggregator.RemovePackets();

                throw;
            }
        }

        public void Clear()
        {
            _aggregator.Clear();

            OnCleared( EventArgs.Empty );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }





        protected virtual void OnPacketAdding( RtpPacketAddingValueEventArgs e )
        {
            PacketAdding?.TryInvoke( this , e );
        }

        protected virtual void OnPacketAdded( RtpPacketAddedValueEventArgs e )
        {
            PacketAdded?.TryInvoke( this , e );
        }

        protected virtual void OnPacketsLost( RtpPacketsLostValueEventArgs e )
        {
            PacketsLost?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceSorting( RtpSequenceEventArgs e )
        {
            SequenceSorting?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceSorted( RtpSequenceEventArgs e )
        {
            SequenceSorted?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceCompleted( RtpSequenceEventArgs e )
        {
            SequenceCompleted?.TryInvoke( this , e );
        }

        protected virtual void OnMediaBuilded( RtpMediaBuildedValueEventArgs e )
        {
            MediaBuilded?.TryInvoke( this , e );
        }

        protected virtual void OnCleared( EventArgs e )
        {
            Cleared?.TryInvoke( this , e );
        }
    }
}
