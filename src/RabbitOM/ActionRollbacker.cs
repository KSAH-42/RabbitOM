using System;
using System.Collections.Generic;

namespace RabbitOM
{
    public struct ActionRollbacker : IDisposable
    {
        private readonly Stack<Action> _actions;

        public ActionRollbacker()
        {
            _actions = new Stack<Action>();
        }

        public void PushAction( Action action )
        {
            ArgumentNullException.ThrowIfNull( action );

            _actions.Push( action );
        }

        public void RemoveActions()
        {
            _actions.Clear();
        }

        public void Dispose()
        {
            while ( _actions.Count > 0 )
            {
                _actions.Pop().TryInvoke();
            }
        }
    }
}
