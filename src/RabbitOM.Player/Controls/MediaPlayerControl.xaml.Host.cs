using System;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Diagnostics;

namespace RabbitOM.Player.Controls
{
    using RabbitOM.Threading;

    public partial class MediaPlayerControl
    {
        public sealed class Host : IDisposable
        {
            private readonly MediaPlayerControl _control;
            private readonly BackgroundWorker _worker;
            private readonly ManualResetEventSlim _completionHandle;





            internal Host( MediaPlayerControl control )
            {
                _control = control ?? throw new ArgumentNullException( nameof( control ) );
				_control.Loaded += OnControlLoaded;
				_control.Unloaded += OnControlUnLoaded;

                _worker = new BackgroundWorker( "MediaPlayerControl.Host.Thread" );
                _completionHandle = new ManualResetEventSlim( false );
            }

			public void Dispose()
            {
                _control.Unloaded -= OnControlUnLoaded;
                _control.Loaded -= OnControlLoaded;
                _worker.Stop();
                _completionHandle.Dispose();
            }






            private void OnControlLoaded( object sender , System.Windows.RoutedEventArgs e )
			{
                if ( _worker.StartInSTA( () =>
                {
                    _completionHandle.Set();

                    // TODO: finish the implementation, and remove the CanContinue()
                    
                    // implemenent also the VisualTree and run the STA message pump
                    _worker.CanContinue(); // <-- to be removed
                } ) )
                {
                    _completionHandle.Wait();
                }

			}

            private void OnControlUnLoaded( object sender , System.Windows.RoutedEventArgs e )
			{
                _worker.Stop();
			}
        }
    }
}
