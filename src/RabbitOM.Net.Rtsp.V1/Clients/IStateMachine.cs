
using System;
using System.Collections.Generic;

namespace RabbitOM.Net.Rtsp.Clients.Experimentation
{
    public interface IStateMachine : IDisposable
	{
		bool IsOpened { get; }
		bool IsConnected { get; }
		bool IsSetup { get; }


		bool Open();
		bool Options();
		bool Describe();
		bool Setup();
		bool Play();
		bool KeepAlive();
		void TearDown();
		void Close();
		void Abort();
	}
}
