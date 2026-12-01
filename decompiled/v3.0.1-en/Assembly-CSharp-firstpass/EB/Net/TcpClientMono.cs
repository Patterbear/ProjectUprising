using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x0200040B RID: 1035
	public class TcpClientMono : ITcpClient
	{
		// Token: 0x06001918 RID: 6424 RVA: 0x0006AC44 File Offset: 0x00068E44
		public TcpClientMono(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientMono.RefCount++;
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x0006ACB4 File Offset: 0x00068EB4
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x0006ACBC File Offset: 0x00068EBC
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0006ACCC File Offset: 0x00068ECC
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509Certificate2 x509Certificate = new X509Certificate2(certData);
				string text = Encoding.ToHexString(x509Certificate.GetCertHash(), 0);
				TcpClientMono._validCerts.Add(text);
				Debug.Log("got cert hash: " + text, new object[0]);
			}
			catch (Exception arg)
			{
				Debug.LogError("Failed to load certificate! " + arg, new object[0]);
			}
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0006AD4C File Offset: 0x00068F4C
		private bool TryConnect(string hostname, int port, int connectTimeout)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Try connect ",
				hostname,
				":",
				port
			}), new object[0]);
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
				Debug.LogError(string.Concat(new object[]
				{
					"Failed to connect to ",
					hostname,
					":",
					port
				}), new object[0]);
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				this._ssl = new SslStream(this._stream, true, new RemoteCertificateValidationCallback(this.RemoteCertificateValidationCallback), null);
				try
				{
					this._ssl.AuthenticateAsClient(hostname);
				}
				catch (Exception arg)
				{
					Debug.LogError("Failed to authenticate: " + arg, new object[0]);
					return false;
				}
				this._stream = this._ssl;
			}
			Debug.Log(string.Concat(new object[]
			{
				"Connected to  ",
				hostname,
				":",
				port
			}), new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0006AF18 File Offset: 0x00069118
		public bool Connect(string host, int port, int connectTimeout)
		{
			return this.TryConnect(host, port, connectTimeout);
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x0006AF2C File Offset: 0x0006912C
		public void Close()
		{
			TcpClientMono.RefCount--;
			try
			{
				if (this._ssl != null)
				{
					this._ssl.Dispose();
				}
			}
			catch
			{
			}
			this._ssl = null;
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

		// Token: 0x06001920 RID: 6432 RVA: 0x0006AFCC File Offset: 0x000691CC
		private bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (sslPolicyErrors == SslPolicyErrors.None)
			{
				return true;
			}
			string text = Encoding.ToHexString(certificate.GetCertHash(), 0);
			Debug.Log("checking cert hash: " + text + " - " + Encoding.ToHexString(certificate.GetPublicKey(), 0), new object[0]);
			foreach (string b in TcpClientMono._validCerts)
			{
				if (text == b)
				{
					return true;
				}
			}
			Debug.LogError("Cant find certificate in pinned certificate!", new object[0]);
			return false;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0006B090 File Offset: 0x00069290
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
					else if (this._readCount == 0)
					{
						this._readCount = -1;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0006B14C File Offset: 0x0006934C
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

		// Token: 0x06001923 RID: 6435 RVA: 0x0006B1A0 File Offset: 0x000693A0
		public void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x0006B1B0 File Offset: 0x000693B0
		// (set) Token: 0x06001925 RID: 6437 RVA: 0x0006B1C0 File Offset: 0x000693C0
		public int ReadTimeout
		{
			get
			{
				return this._client.ReceiveTimeout;
			}
			set
			{
				this._client.ReceiveTimeout = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x0006B1D0 File Offset: 0x000693D0
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x0006B1E0 File Offset: 0x000693E0
		public int WriteTimeout
		{
			get
			{
				return this._client.SendTimeout;
			}
			set
			{
				this._client.SendTimeout = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x0006B1F0 File Offset: 0x000693F0
		public bool Connected
		{
			get
			{
				if (!this._client.Connected)
				{
					Debug.Log("Client Is Disconnected", new object[0]);
					return false;
				}
				if (this._readCount < 0)
				{
					Debug.Log("Socket Is Disconnected", new object[0]);
					return false;
				}
				return this._ssl == null || this._ssl.IsAuthenticated;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x0006B258 File Offset: 0x00069458
		public bool DataAvailable
		{
			get
			{
				this.CheckRead();
				return this.Available > 0;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0006B26C File Offset: 0x0006946C
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x0006B274 File Offset: 0x00069474
		public DateTime LastTime { get; private set; }

		// Token: 0x040010D2 RID: 4306
		private TcpClient _client;

		// Token: 0x040010D3 RID: 4307
		private NetworkStream _net;

		// Token: 0x040010D4 RID: 4308
		private NetworkFailure _error;

		// Token: 0x040010D5 RID: 4309
		private SslStream _ssl;

		// Token: 0x040010D6 RID: 4310
		private Stream _stream;

		// Token: 0x040010D7 RID: 4311
		private bool _secure;

		// Token: 0x040010D8 RID: 4312
		private IAsyncResult _async;

		// Token: 0x040010D9 RID: 4313
		private byte[] _readBuffer;

		// Token: 0x040010DA RID: 4314
		private int _readCount;

		// Token: 0x040010DB RID: 4315
		private int _readOffset;

		// Token: 0x040010DC RID: 4316
		private static int RefCount = 0;

		// Token: 0x040010DD RID: 4317
		private static List<string> _validCerts = new List<string>();
	}
}
