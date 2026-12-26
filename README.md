# Rabbit-Home: a RTSP client streaming library in .NET Core

[![Build](https://github.com/KSAH-42/RabbitOM/actions/workflows/dotnet-desktop.yml/badge.svg)](https://github.com/KSAH-42/RabbitOM/actions/workflows/dotnet-desktop.yml)

![Player](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/RabbitOM.Home.png)
Copyright Kader SAHNINE

# Experimental Project for ip security cameras

Follow this link to download the official binaries: https://github.com/KSAH-42/RabbitOM/releases

# Main features

* No external dependencies
* Support video format RTP - RFC 7798 - H.265 / HEVC
* Support video format RTP - RFC 6184 - H.264
* Support video format RTP - RFC 2435 - MJPEG
* Support audio format RTP - G711 µ-Law
* Support audio format RTP - G711 A-Law
* Support audio format RTP - G726
* Support audio format RTP - L24
* Support audio format RTP - L16
* Support audio format RTP - L8
* Support multiple authentication schemes as: basic and digest ( MD5, SHA1, SHA256 )
* Support RTP packets reordering
* Support RTSP messages reordering when multiple requests are sended and responses arrive in a different order
* Support Unicast TCP (interleaved mode) transport
* Support Unicast UDP transport 
* Support Multicast transport
* Support auto reconnection in case of network failures
* Support events Handlers for connection loss, receiving packet, etc...
* Reduce memory copy when using large memory blocks by using System.ArraySegment<byte> in order to minimize the usage of System.Buffer.BlockCopy
* Force the creation of ports used for receiving packets in case if the ports are temporally used by some others applications or even block by the windows firewall.

Actually, it doesn't support hardware acceleration.

# About onvif integration

I have write in the past a communication library to make a deeper integration to support events from long-pulling, i/o, ptz-management and device-management( changing password, getting network settings, reboot, changing scopes). It will not be include and this library will not be released.
It's the equivalent of odm but without analytics configuration and imaging configuration. That's the major two parts that are missing. 
And my ambition is to recreate probably a new library that supported theses onvif profiles. This previous onvif implementation allwo to control ip-camera and onvif-recorder (including ptz/events/io) but other optimization. for instance, if you activated tls, the communication will slower with some device, and the new implementation will allow to disable the tls on the ptzserivce to make it more faster.
But this new onvif library will not be release as well.

![onvif](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/dev.onvif1.jpg)
![onvif](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/dev.onvif2.jpg)


# About the actual rtsp client and how to receive packets ?

~~~~C#
using ( var client = new RtspClient() )
{
    client.CommunicationStarted += ( sender , e ) =>
    {
        Console.WriteLine( "Communication started - " + DateTime.Now );
    };

    client.CommunicationStopped += ( sender , e ) =>
    {
        Console.WriteLine( "Communication stopped - " + DateTime.Now );
    };
    
    client.Connected += (sender, e) =>
    {
        Console.WriteLine("Client connected - " + client.Configuration.Uri);
    };

    client.Disconnected += (sender, e) =>
    {
        Console.WriteLine("Client disconnected - " + DateTime.Now + " - trying to reconnect..." );
    };

    client.PacketReceived += (sender, e) =>
    {
        if ( RtpPacket.TryParse( e.Packet.Data , out var packet ) )
            Console.WriteLine( "rtp packet received - payload length: {0}" , packet.Payload.Length );
    };

    client.Configuration.Uri = "rtsp://127.0.0.1/toy.mp4";
    client.Configuration.UserName = "admin";
    client.Configuration.Password = "camera123";
    client.Configuration.KeepAliveType = RtspKeepAliveType.Options; 
    client.Configuration.ReceiveTimeout = TimeSpan.FromSeconds(3);
    client.Configuration.SendTimeout = TimeSpan.FromSeconds(5);

    client.Configuration.DeliveryMode = RtspDeliveryMode.Tcp;
    client.Configuration.MediaFormat = RtspMediaFormat.Video;

    client.StartCommunication(); 

    Console.WriteLine("Press any keys to close the application");
    Console.ReadKey();
}
~~~~

# About Player / VideoDecoder sample using [FFMpeg](https://www.ffmpeg.org/)

This module communicate with security camera or system that support RTSP/SDP/RTP and of course not web camera.
Cameras used on ATM product are just a sensor without authentication, streaming, no packet reordering with loose detection and of course no compression, these devices push nothing, just design to read completed jpeg, and not like RTP/RFC-2434, where jpeg reconstruction is needed.
    
# RabbitOM.Player used to decode RTP packets (HEVC/H264/JPEG)

This sample demonstrate how to create decoder that support different codec using FFMpeg.AutoGen dependencies.
This sample include an example of how to build a player using decoder and render running in seperate threads.
This sample include statistics component to display the framerate, the network bandwidth just making a right click.
This sample include a zoom feature (keep down the mouse left button, and draw the zoom area and release the button).

# RabbitOM.Player and run script

The media player used the Roslyn compiler to compile script for controlling the application.

![Player](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/RabbitOM.Player.Scripting.png)

The following example show how to start stop streaming using ASP.NET KESTREL in stand alone mode.

~~~~XML
<?xml version="1.0" encoding="utf-8"?>
<script language="csharp">
	<properties>
		<property name="Endpoint">https://*:5000</property>
	</properties>
	<code>
		using RabbitOM.Player;
		using RabbitOM.Player.Net;
		using RabbitOM.Player.Scripting;
		using System;
		using System.Linq;
		using System.Windows;

		public sealed class MediaPlayerScript : ApplicationScript
		{
			private readonly HttpServer _server = new HttpServer();
			
			public MediaPlayerScript()
			{
				_server.MapPost( "/start" , () => OnStartStreaming() );
				_server.MapPost( "/stop" , () => OnStopStreaming() );
				_server.MapPost( "/start/{id:int}" , (int id) => OnStartStreaming(id) );
			}
			
			public string Endpoint { get; set; }

			public override void Setup()
			{
				_server.Start( Endpoint );
			}
			
			protected override void Dispose( bool disposing )
			{
				_server.Dispose();
			}
			
			private void OnStartStreaming()
			{
				Window.StartStreaming();
			}
			
			private void OnStartStreaming( int streamNumber )
			{
				Window.SelectedSource = Window.Sources.ElementAtOrDefault( streamNumber ) ?? string.Empty;
				Window.StopStreamingCommand.Execute( null , Window );
				Window.StartStreamingCommand.Execute( null , Window );				
			}
			
			private void OnStopStreaming()
			{
				Window.StopStreamingCommand.Execute( null , Window );
			}
			
			/* 
			
			Works on the latest version of media player, this method don't display messagebox if uri is invalid
			
			private void OnStartStreaming()
			{
				Window.StartStreaming();
			}
			
			private void OnStartStreaming( int streamNumber )
			{
				Window.StartStreaming( streamNumber );
			}
			
			private void OnStopStreaming()
			{
				Window.StopStreaming();
			}
			
			*/
		}
	</code>
</script>
~~~~

Starting streaming by selecting the current selected stream:
~~~~
curl.exe -X POST https://127.0.0.1:5000/start
~~~~

Starting streaming by selecting the stream 0:
~~~~
curl.exe -X POST https://127.0.0.1:5000/start/0
~~~~

Stopping streaming by selecting the current stream:
~~~~
curl.exe -X POST https://127.0.0.1:5000/stop
~~~~

![Player](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/RabbitOM.Player.UsingCurls2.png)
	
we use dev ssl certifcate, actually there is no selfsigned certificate, otherwise you can run this command in an another computer:
~~~~
curl.exe -X POST https://192.168.1.10:5000/start --insecure
~~~~

# If you test first with VLC

If your are using some cameras and you may use first VLC for testing, you may observed that VLC fail to display BUT the Media.Player will display the stream.

First of all, here I use a camera. And authentication issue does not really come from VLC, but where ? VLC just used an existing external RTSP-Library, and this library doesn't support all digest algs supported by the camera.
VLC (3.0.23 and probably previous versions) will enter in a loop and will normally ask to you to enter the credentials until the authentication succeed, but the rtsp source will reply by a forbidden access result, and VLC will repeat again and again and never leave the authentication loop.
According to the rtsp headers there is the name of dll used here located on the useragent header. If you get more details, look at the Authorization header (emitted by client) and WWW-Authentication (server response).
If you familliar with ASP.Net Web API, even if the ASP.Net hide the details and support more schemes than the RTSP protocols, here it'is excatly the same headers, etc... 
And the repository that own the lib, the implementation use an Authenticator capable to computeDigestResponse, an try to createAuthenticatorString but it doesn't support latest digest algorithms needed to authenticate successfully the rtsp server. And maybe, if sales engineer identify this issue, they just can push this kind of camera for pushing the enduser for vms product replacement after making a cyber security audit.

![Player](https://github.com/KSAH-42/RabbitOM/blob/master/assets/Images/HIK.Settings.png)

# If you test first with recorders

Some recorder needs custom rtsp header, like X-DeviceId, etc... the player is not able to know in advance the extra mandatory headers, you must contact the recorder vendors, and ask if it can deliver for you theses headers, otherwise, you must used wireshark and inspect vendors headers softwares. And then you can adapt the player code.
Otherwise, I strongly recommend to used Onvif and retrieve the uri using GetStreamUri on the media-service. The uri will be different and can include the rtsp extra header encoded as uri parameters.

# RabbitOM.Node used to receive packet and run .net scripts triggered by the rtsp client events

This process is used to receive packets from a rtsp source (ip camera,recorder, etc...) and to run .net script written in C# or VB.

In this example, the node will monitor the status of the communication and trigger a vocal alert when the communication is back or lost.
You can also configure the script: in the xml section called "properties", the name of a property are case sensitive and may be the same as a clr property.

~~~~XML
<?xml version="1.0" encoding="utf-8"?>
<script language="csharp">
	<references>
		<reference name="C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.12\System.Windows.Extensions.dll" forceload="true" />
	</references>
	<properties>
		<property name="CommunicationStartedMessage">The communication is started</property>
		<property name="CommunicationStoppedMessage">The communication is stopped</property>
		<property name="ConnectedMessage">Connected to the device</property>
		<property name="DisconnectedMessage">Disconnected from the device</property>
		<property name="ErrorMessage">Communication error</property>
	</properties>
	<code>
		using RabbitOM.Node;
		using RabbitOM.Node.Scripting;
		using System;
		using System.IO;
		using System.Media;
		using System.Runtime.InteropServices;

		public sealed class DeviceMonitoringScript : NodeScript
		{
		    private dynamic _voice;
			
			public DeviceMonitoringScript()
			{
				var type = Type.GetTypeFromProgID("SAPI.SpVoice"); // resolve the type of the CoClass don't forget that the majority of COM objects works only on Windows and required a COM registration, it's generally a kind of script embedded in resource of ATL projects and used by an exported method invoked by regsvr32.exe to write progmatic identifier and the CLSID of coclass in a hives. And make sure that you have the enought rights. that the first basic troubleshooting
				
				if ( type != null )
				{
					_voice = Activator.CreateInstance(type);
				}
			}
			
			public string CommunicationStartedMessage { get; set; }
			public string CommunicationStoppedMessage { get; set; }
			public string ConnectedMessage { get; set; }
			public string DisconnectedMessage { get; set; }
			public string ErrorMessage { get; set; }
			
			public override void Handle( Message message )
			{
				if ( message.Type == MessageTypes.Connected )
				{
					Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine( ConnectedMessage );
					Console.ResetColor();
					_voice?.Speak( ConnectedMessage );
				}
                else if ( message.Type == MessageTypes.Disconnected )
                {
				    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine( DisconnectedMessage );
					Console.ResetColor();
					_voice?.Speak( DisconnectedMessage );
				}
				else if ( message.Type == MessageTypes.Error )
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine( ErrorMessage );
					Console.ResetColor();
					_voice?.Speak( ErrorMessage );
				}
			}
			
			protected override void Dispose( bool disposing )
			{
				if ( _voice != null )
				{
					Marshal.ReleaseComObject( _voice );
					_voice = null;
				}
				
				base.Dispose( disposing );
			}
		}
	</code>
</script>
~~~~

and run by executing the following command (take care regarding the path it may be incorrect)

~~~~
RabbitOM.Node.exe rtsp://admin:camera123@127.0.0.1/toy.mp4 -s my-node-script.xml
~~~~

# About the next rtsp client

The actual rtsp client will be replace by receivers class, and the new rtsp client will be also the replacement of the actual RtspConnection class with new features.

The implementation will be very similar to the following piece of code:

~~~~C#

static class Program
{
    private static async Task Main()
    {
        using ( var client = new RtspClient() )
        {
            client.BaseAddress = new Uri( "rtsp://127.0.0.1:554/living-in-a-toxic-society.mp4" );

            client.DefaultHeaders.Accept = new AcceptRtspHeaderValue();
            client.DefaultHeaders.Accept.Values.Add( new MediaTypeWithQualityRtspHeaderValue("a/a") );
            
            var response = await client.OptionsAsync( new RtspClientRequestInfoBuilder()
                .SetUri( "*" )
                .Headers( items =>
                {
                    items.Accept = new AcceptRtspHeaderValue();
                    items.Accept.Values.Add( new MediaTypeWithQualityRtspHeaderValue("a/a1") );
                    items.Accept.Values.Add( new MediaTypeWithQualityRtspHeaderValue("a/b1") );
                    items.Accept.Values.Add( new MediaTypeWithQualityRtspHeaderValue("a/c1") );
                    items.AcceptEncoding = new AcceptEncodingRtspHeaderValue();
                    items.AcceptEncoding.Values.Add( new StringWithQualityRtspHeaderValue( "zip" ) );
                    items.AcceptEncoding.Values.Add( new StringWithQualityRtspHeaderValue( "tar" ) );
                    items.AcceptEncoding.Values.Add( new StringWithQualityRtspHeaderValue( "br" ) );
                } )
                .WriteBody("parameter1=1\r\n")
                .WriteBody("parameter2=2\r\n")
                .WriteBody("parameter3={0}\r\n" , DateTime.Now )
                .WriteBody( new byte[] { 1,2,3 } )
                .Build()
                )
                ;

            response.EnsureSuccess();
        }
    }
}
~~~~