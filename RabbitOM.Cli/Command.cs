using System;

namespace RabbitOM.Cli
{
    public abstract class Command
    {
        public virtual bool TryValidate()
        {
            return true;
        }
    }
}
