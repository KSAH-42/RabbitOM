using System;

namespace RabbitOM.Cli
{
    [AttributeUsage( AttributeTargets.Property | AttributeTargets.Class , AllowMultiple = false ) ]
    public sealed class HelpResourceAttribute : Attribute
    {
        public HelpResourceAttribute( string key )
        {
            Key = key;
        }

        public string Key { get; }
    }
}
