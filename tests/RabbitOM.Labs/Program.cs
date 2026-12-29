/* This project is used to test classes, it should stay empty */
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
using System.Text;
using System.Collections.Concurrent;

namespace RabbitOM.Labs
{
	internal class Program
	{
		static void Main( string[] args )
		{

		}
	}
}

namespace RabbitOM.Net.Rtsp.Clients
{
	public abstract class RtspSession : IDisposable
	{
		public abstract bool IsOpened();
		public abstract bool IsDescribed();
		public abstract bool IsSetup();
		public abstract bool IsPlaying();
		public abstract bool Open();
		public abstract bool Options();
		public abstract bool Describe();
		public abstract bool Setup();
		public abstract bool Play();
		public abstract bool TearDown();
		public abstract bool HeartBeat();
		public abstract bool Close();
		public void Dispose()
		{
			Dispose( true );
			GC.SuppressFinalize( this );
		}
		protected virtual void Dispose( bool disposing )
		{
		}
	}
}