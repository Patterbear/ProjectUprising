using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Tls;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x02000408 RID: 1032
	public class TcpClientBouncy : ITcpClient
	{
		// Token: 0x06001900 RID: 6400 RVA: 0x0006A5F0 File Offset: 0x000687F0
		public TcpClientBouncy(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientBouncy.RefCount++;
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0006A660 File Offset: 0x00068860
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x0006A668 File Offset: 0x00068868
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509CertificateParser x509CertificateParser = new X509CertificateParser();
				X509Certificate x509Certificate = x509CertificateParser.ReadCertificate(certData);
				if (x509Certificate != null)
				{
					Debug.Log("Adding cert " + x509Certificate.SubjectDN.ToString(), new object[0]);
					TcpClientBouncy._validCerts.Add(Encoding.ToBase64String(x509Certificate.GetEncoded()));
				}
			}
			catch (Exception arg)
			{
				Debug.LogError("Failed to load certificate! " + arg, new object[0]);
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0006A6FC File Offset: 0x000688FC
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x0006A70C File Offset: 0x0006890C
		private bool TryConnect(string hostname, int port, int connectTimeout)
		{
			Debug.Log("Try connect " + hostname, new object[0]);
			if (this._client == null)
			{
				return false;
			}
			IAsyncResult asyncResult = this._client.BeginConnect(hostname, port, null, null);
			DateTime t = DateTime.Now + TimeSpan.FromMilliseconds((double)connectTimeout);
			while (!asyncResult.IsCompleted && DateTime.Now < t)
			{
				Thread.Sleep(100);
			}
			if (!asyncResult.IsCompleted)
			{
				return false;
			}
			this._client.EndConnect(asyncResult);
			if (!this._client.Connected)
			{
				Debug.LogError("Failed to connect to " + hostname, new object[0]);
				this._error = NetworkFailure.CannotConnectToHost;
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				Debug.Log("doing ssl connect", new object[0]);
				try
				{
					System.Random random = new System.Random();
					byte[] array = new byte[20];
					random.NextBytes(array);
					SecureRandom instance = SecureRandom.GetInstance("SHA1PRNG");
					instance.SetSeed(array);
					this._auth = new TcpClientBouncy.MyTlsAuthentication();
					this._tlsClient = new TcpClientBouncy.MyTlsClient(this._auth);
					this._handler = new TlsClientProtocol(this._net, instance);
					this._handler.Connect(this._tlsClient);
					this._stream = this._handler.Stream;
					if (this._stream == null)
					{
						Debug.LogError("stream is null", new object[0]);
						this._error = NetworkFailure.SecureConnectionFailed;
						return false;
					}
				}
				catch (Exception arg)
				{
					Debug.LogError("ssl connect failed " + arg, new object[0]);
					this._error = NetworkFailure.SecureConnectionFailed;
					return false;
				}
			}
			Debug.Log("Connected to  " + hostname, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x0006A928 File Offset: 0x00068B28
		public bool Connect(string host, int port, int connectTimeout)
		{
			return this.TryConnect(host, port, connectTimeout);
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x0006A93C File Offset: 0x00068B3C
		public void Close()
		{
			TcpClientBouncy.RefCount--;
			try
			{
				if (this._client != null)
				{
					IDisposable client = this._client;
					client.Dispose();
				}
			}
			catch
			{
			}
			this._client = null;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x0006A99C File Offset: 0x00068B9C
		private void CheckRead()
		{
			if (this._stream == null)
			{
				return;
			}
			if (this._async != null)
			{
				if (this._async.IsCompleted)
				{
					this._readCount = this._stream.EndRead(this._async);
					this._readOffset = 0;
					this._async = null;
					if (this._readCount > 0)
					{
						this.LastTime = DateTime.Now;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0006AA40 File Offset: 0x00068C40
		public int Read(byte[] buffer, int offset, int count)
		{
			this.CheckRead();
			int num = 0;
			if (this.Available > 0)
			{
				num = Mathf.Min(count, this.Available);
				Array.Copy(this._readBuffer, this._readOffset, buffer, offset, num);
				this._readOffset += num;
			}
			return num;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0006AA94 File Offset: 0x00068C94
		public void Write(byte[] buffer, int offset, int count)
		{
			if (this._stream != null)
			{
				IAsyncResult asyncResult = this._stream.BeginWrite(buffer, offset, count, null, null);
				this._stream.EndWrite(asyncResult);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x0006AACC File Offset: 0x00068CCC
		// (set) Token: 0x0600190C RID: 6412 RVA: 0x0006AAE8 File Offset: 0x00068CE8
		public int ReadTimeout
		{
			get
			{
				if (this._client != null)
				{
					return this._client.ReceiveTimeout;
				}
				return 0;
			}
			set
			{
				if (this._client != null)
				{
					this._client.ReceiveTimeout = value;
				}
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0006AB04 File Offset: 0x00068D04
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x0006AB20 File Offset: 0x00068D20
		public int WriteTimeout
		{
			get
			{
				if (this._client != null)
				{
					return this._client.SendTimeout;
				}
				return 0;
			}
			set
			{
				if (this._client != null)
				{
					this._client.SendTimeout = value;
				}
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0006AB3C File Offset: 0x00068D3C
		public bool Connected
		{
			get
			{
				return this._client != null && this._client.Connected && (!this._secure || (this._handler != null && this._handler.Stream != null));
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x0006AB94 File Offset: 0x00068D94
		public bool DataAvailable
		{
			get
			{
				return this._net != null && this._net.DataAvailable;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0006ABB0 File Offset: 0x00068DB0
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x0006ABB8 File Offset: 0x00068DB8
		public DateTime LastTime { get; private set; }

		// Token: 0x040010C2 RID: 4290
		private TcpClient _client;

		// Token: 0x040010C3 RID: 4291
		private NetworkStream _net;

		// Token: 0x040010C4 RID: 4292
		private NetworkFailure _error;

		// Token: 0x040010C5 RID: 4293
		private TlsClientProtocol _handler;

		// Token: 0x040010C6 RID: 4294
		private TcpClientBouncy.MyTlsAuthentication _auth;

		// Token: 0x040010C7 RID: 4295
		private TcpClientBouncy.MyTlsClient _tlsClient;

		// Token: 0x040010C8 RID: 4296
		private Stream _stream;

		// Token: 0x040010C9 RID: 4297
		private bool _secure;

		// Token: 0x040010CA RID: 4298
		private IAsyncResult _async;

		// Token: 0x040010CB RID: 4299
		private byte[] _readBuffer;

		// Token: 0x040010CC RID: 4300
		private int _readCount;

		// Token: 0x040010CD RID: 4301
		private int _readOffset;

		// Token: 0x040010CE RID: 4302
		private static List<string> _validCerts = new List<string>();

		// Token: 0x040010CF RID: 4303
		private static int RefCount = 0;

		// Token: 0x02000409 RID: 1033
		private class MyTlsAuthentication : TlsAuthentication
		{
			// Token: 0x06001914 RID: 6420 RVA: 0x0006ABCC File Offset: 0x00068DCC
			public void NotifyServerCertificate(Certificate serverCertificate)
			{
				X509CertificateStructure[] certificateList = serverCertificate.GetCertificateList();
				foreach (X509CertificateStructure x509CertificateStructure in certificateList)
				{
					byte[] derEncoded = x509CertificateStructure.GetDerEncoded();
					string item = Encoding.ToBase64String(derEncoded);
					if (TcpClientBouncy._validCerts.IndexOf(item) >= 0)
					{
						return;
					}
				}
				throw new TlsFatalAlert(42);
			}

			// Token: 0x06001915 RID: 6421 RVA: 0x0006AC28 File Offset: 0x00068E28
			public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest)
			{
				return null;
			}
		}

		// Token: 0x0200040A RID: 1034
		private class MyTlsClient : DefaultTlsClient
		{
			// Token: 0x06001916 RID: 6422 RVA: 0x0006AC2C File Offset: 0x00068E2C
			public MyTlsClient(TlsAuthentication auth)
			{
				this._auth = auth;
			}

			// Token: 0x06001917 RID: 6423 RVA: 0x0006AC3C File Offset: 0x00068E3C
			public override TlsAuthentication GetAuthentication()
			{
				return this._auth;
			}

			// Token: 0x040010D1 RID: 4305
			private TlsAuthentication _auth;
		}
	}
}
