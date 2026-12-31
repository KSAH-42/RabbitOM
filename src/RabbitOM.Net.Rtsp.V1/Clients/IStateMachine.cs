using System;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public interface IStateMachine : IDisposable
	{
		bool IsOpened { get; }
		bool IsSetup { get; }
		bool IsPlaying { get; }


		bool Open();
		bool Options();
		bool Describe();
		bool Setup();
		bool Play();
		bool KeepAlive();
		void TearDown();
		void Abort();
		void Close();
	}
}
