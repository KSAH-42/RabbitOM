using System;

namespace RabbitOM.Cli
{
    public interface ICommandLine
    {
        ICommandLine AddHandler<TCommand>( ICommandHandler<TCommand> handler ) where TCommand : Command;

        ICommandLine AddHandler<TCommand>( ICommandHandler<TCommand> handler , Func<TCommand> factory ) where TCommand : Command;

        void Run( string[] args );
    }
}
