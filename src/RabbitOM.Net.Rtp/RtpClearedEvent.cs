using System;

namespace RabbitOM.Net.Rtp
{
    public class RtpClearedEvent : EventArgs
    {
        public static readonly RtpClearedEvent Default = new RtpClearedEvent();
    }
}
