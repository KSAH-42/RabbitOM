using System;

namespace RabbitOM.Net.Rtsp
{
    public sealed class RtspActionQueue : RtspConcurrentQueue<Action>
    {
        protected override bool OnValidate( Action action )
        {
            return action != null;
        }
    }
}
