// TODO: /!\ in this class, remove SequenceSorting and SequenceSorted events and add them into the jitter class. When it will be ready don't mark as with the obsolete attribute now, and dont remove the aggregator. Just removed only the sorts and that's it
using System;

namespace RabbitOM.Net.Rtp
{
    public abstract class RtpFrameBuilder : IMediaBuilder , IDisposable
    {
        public event EventHandler<RtpPacketAddingEvent> PacketAdding;

        public event EventHandler<RtpPacketAddedEvent> PacketAdded;

        public event EventHandler<RtpPacketsLostEvent> PacketsLost;

        public event EventHandler<RtpSequenceEvent> SequenceSorting;

        public event EventHandler<RtpSequenceEvent> SequenceSorted;

        public event EventHandler<RtpSequenceEvent> SequenceCompleted;

        public event EventHandler<RtpMediaBuildedEvent> MediaBuilded;

        public event EventHandler<RtpClearedEvent> Cleared;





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

            var addingPacket = new RtpPacketAddingEvent( packet );

            try
            {
                OnPacketAdding( addingPacket );

                if ( ! addingPacket.CanContinue )
                {
                    return;
                }

                var lostResult = _aggregator.AddPacket( packet );

                OnPacketAdded( new RtpPacketAddedEvent( packet ) );

                if ( lostResult > 0 )
                {
                    OnPacketsLost( new RtpPacketsLostEvent( lostResult ) );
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
                        OnSequenceSorting( new RtpSequenceEvent( _aggregator.GetSequence() ) );

                        _aggregator.SortSequence();

                        OnSequenceSorted( new RtpSequenceEvent( _aggregator.GetSequence() ) );
                    }

                    OnSequenceCompleted( new RtpSequenceEvent( _aggregator.GetSequence() ) );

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

            OnCleared( RtpClearedEvent.Default );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool disposing )
        {
        }





        protected virtual void OnPacketAdding( RtpPacketAddingEvent e )
        {
            PacketAdding?.TryInvoke( this , e );
        }

        protected virtual void OnPacketAdded( RtpPacketAddedEvent e )
        {
            PacketAdded?.TryInvoke( this , e );
        }

        protected virtual void OnPacketsLost( RtpPacketsLostEvent e )
        {
            PacketsLost?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceSorting( RtpSequenceEvent e )
        {
            SequenceSorting?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceSorted( RtpSequenceEvent e )
        {
            SequenceSorted?.TryInvoke( this , e );
        }

        protected virtual void OnSequenceCompleted( RtpSequenceEvent e )
        {
            SequenceCompleted?.TryInvoke( this , e );
        }

        protected virtual void OnMediaBuilded( RtpMediaBuildedEvent e )
        {
            MediaBuilded?.TryInvoke( this , e );
        }

        protected virtual void OnCleared( RtpClearedEvent e )
        {
            Cleared?.TryInvoke( this , e );
        }
    }
}
