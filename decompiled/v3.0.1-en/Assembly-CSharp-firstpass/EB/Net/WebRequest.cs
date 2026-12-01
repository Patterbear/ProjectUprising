using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using ICSharpCode.SharpZipLib.GZip;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x0200040D RID: 1037
	public class WebRequest
	{
		// Token: 0x06001936 RID: 6454 RVA: 0x0006B820 File Offset: 0x00069A20
		public WebRequest(string url)
		{
			this._url = url;
			this._uri = new Uri(url);
			this._method = "GET";
			this._requestHeaders = new Dictionary<string, string>(4);
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0006B878 File Offset: 0x00069A78
		public WebRequest(string url, byte[] postData, Hashtable headers)
		{
			this._url = url;
			this._uri = new Uri(url);
			this._method = "POST";
			this._requestHeaders = new Dictionary<string, string>(headers.Count + 4);
			foreach (object obj in headers)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._requestHeaders[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value.ToString();
			}
			this._requestHeaders["Content-Length"] = postData.Length.ToString();
			this._body = postData;
			this._bytesSent = postData.LongLength;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0006B9A8 File Offset: 0x00069BA8
		public void Dispose()
		{
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600193A RID: 6458 RVA: 0x0006B9AC File Offset: 0x00069BAC
		public string url
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x0006B9B4 File Offset: 0x00069BB4
		public Dictionary<string, string> responseHeaders
		{
			get
			{
				return this._responseHeaders;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x0006B9BC File Offset: 0x00069BBC
		public bool isDone
		{
			get
			{
				return this._done;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x0006B9C4 File Offset: 0x00069BC4
		// (set) Token: 0x0600193E RID: 6462 RVA: 0x0006B9CC File Offset: 0x00069BCC
		public int statusCode { get; set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x0006B9D8 File Offset: 0x00069BD8
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x0006B9E0 File Offset: 0x00069BE0
		public string statusText { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x0006B9EC File Offset: 0x00069BEC
		public int size
		{
			get
			{
				return (int)this._bytesRecieved;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x0006B9F8 File Offset: 0x00069BF8
		public Stream stream
		{
			get
			{
				return this._outStream;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0006BA00 File Offset: 0x00069C00
		public string text
		{
			get
			{
				if (this._utf8Text == null && this._outStream != null)
				{
					StreamReader streamReader = new StreamReader(this._outStream);
					this._utf8Text = streamReader.ReadToEnd();
				}
				return this._utf8Text;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x0006BA44 File Offset: 0x00069C44
		public NetworkFailure failure
		{
			get
			{
				return this._failure;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x0006BA4C File Offset: 0x00069C4C
		public int responseTime
		{
			get
			{
				if (this.statusCode == 200)
				{
					return (int)(this._headersReceived - this._requestSent).TotalMilliseconds;
				}
				return -1;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x0006BA88 File Offset: 0x00069C88
		public string error
		{
			get
			{
				if (this._error != null)
				{
					return this._error;
				}
				if (this.statusCode != 200)
				{
					return string.Format("Non-200 error ({0})", this.statusCode);
				}
				return null;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x0006BAC4 File Offset: 0x00069CC4
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x0006BACC File Offset: 0x00069CCC
		public Action<WebRequest> OnComplete { private get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0006BAD8 File Offset: 0x00069CD8
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x0006BAE0 File Offset: 0x00069CE0
		public Action<WebRequest> OnError { private get; set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0006BAEC File Offset: 0x00069CEC
		private string connectionKey
		{
			get
			{
				return this._uri.HostAndPort;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x0006BAFC File Offset: 0x00069CFC
		public long bytesSent
		{
			get
			{
				return this._bytesSent;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0006BB04 File Offset: 0x00069D04
		public long bytesRecieved
		{
			get
			{
				return this._bytesRecieved;
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0006BB0C File Offset: 0x00069D0C
		public void Start()
		{
			if (WebRequest._randomSeed == 0)
			{
				WebRequest._randomSeed = UnityEngine.Random.Range(0, int.MaxValue);
			}
			if (WebRequest._pool == null)
			{
				WebRequest._pool = new ThreadPool(2);
			}
			WebRequest._pool.Queue(new Action<object>(this.ThreadTask), this);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x0006BB60 File Offset: 0x00069D60
		private void ThreadTask(object ignore)
		{
			ITcpClient tcpClient = null;
			try
			{
				tcpClient = this.GetClient();
				if (this.Connect(tcpClient))
				{
					if (this.WriteRequest(tcpClient))
					{
						this.ReadResponse(tcpClient);
					}
				}
				else
				{
					WebRequest._connectionFailures++;
				}
			}
			catch (Exception ex)
			{
				WebRequest._connectionFailures++;
				Debug.LogError("exception: " + ex.ToString(), new object[0]);
				NetworkFailure networkFailure = NetworkFailure.None;
				if (tcpClient != null)
				{
					networkFailure = tcpClient.Error;
				}
				if (networkFailure == NetworkFailure.None && ex is IOException)
				{
					networkFailure = NetworkFailure.TimedOut;
				}
				this.Error(ex.Message, networkFailure, new object[0]);
			}
			if (tcpClient != null)
			{
				this.ReturnClient(tcpClient);
			}
			this._done = true;
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x0006BC44 File Offset: 0x00069E44
		private ITcpClient GetClient()
		{
			Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
			lock (connections)
			{
				List<ITcpClient> list = null;
				if (WebRequest._connections.TryGetValue(this.connectionKey, out list))
				{
					list.RemoveAll(delegate(ITcpClient client)
					{
						if (!client.Connected || Time.Since(client.LastTime) >= 45)
						{
							client.Close();
							return true;
						}
						return false;
					});
					if (list.Count > 0)
					{
						ITcpClient result = list[list.Count - 1];
						list.RemoveAt(list.Count - 1);
						return result;
					}
				}
			}
			return TcpClientFactory.Create(this._uri.Scheme == "https");
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0006BD10 File Offset: 0x00069F10
		private void ReturnClient(ITcpClient client)
		{
			try
			{
				if (this.statusCode == 200 && client.Connected && this.GetResponseHeader("Connection") != "close" && string.IsNullOrEmpty(this._error))
				{
					Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
					lock (connections)
					{
						List<ITcpClient> list = null;
						if (!WebRequest._connections.TryGetValue(this.connectionKey, out list))
						{
							list = new List<ITcpClient>();
							WebRequest._connections[this.connectionKey] = list;
						}
						list.Add(client);
					}
				}
				else
				{
					client.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0006BDFC File Offset: 0x00069FFC
		private bool Connect(ITcpClient client)
		{
			if (client.Connected)
			{
				return true;
			}
			if (!client.Connect(this._uri.Host, this._uri.Port, 5000))
			{
				client.Close();
				this.Error("Connect failed", client.Error, new object[0]);
				return false;
			}
			client.ReadTimeout = 25000;
			client.WriteTimeout = 10000;
			WebRequest._connectionFailures = 0;
			return true;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0006BE78 File Offset: 0x0006A078
		private void Error(string fmt, NetworkFailure failure, params object[] args)
		{
			if (failure != NetworkFailure.None)
			{
				this._failure = failure;
			}
			else
			{
				this._failure = NetworkFailure.Unknown;
			}
			WebRequest._randomSeed = 0;
			if (args.Length > 0)
			{
				this._error = string.Format(fmt, args);
			}
			else
			{
				this._error = fmt;
			}
			Debug.LogError(string.Concat(new object[]
			{
				"http error: (",
				this.url,
				"): ",
				this._error,
				" ",
				this._failure
			}), new object[0]);
			if (this.OnError != null)
			{
				this.OnError(this);
			}
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0006BF2C File Offset: 0x0006A12C
		private bool WriteRequest(ITcpClient stream)
		{
			byte[] array = this.WriteHeaders();
			if (array == null)
			{
				return false;
			}
			byte[] array2 = null;
			if (this._body != null && this._body.Length > 0)
			{
				array2 = this.WriteRequestBody();
			}
			if (array2 != null)
			{
				byte[] array3 = new byte[array.Length + array2.Length];
				Array.Copy(array, 0, array3, 0, array.Length);
				Array.Copy(array2, 0, array3, array.Length, array2.Length);
				stream.Write(array3, 0, array3.Length);
			}
			else
			{
				stream.Write(array, 0, array.Length);
			}
			this._requestSent = DateTime.Now;
			return true;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0006BFC0 File Offset: 0x0006A1C0
		private byte[] WriteHeaders()
		{
			this._requestHeaders["Host"] = this._uri.Host;
			this._requestHeaders["Accept-Encoding"] = "gzip";
			this._requestHeaders["User-Agent"] = "Sparx/1.0";
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			stringBuilder.AppendFormat("{0} {1} HTTP/1.1\r\n", this._method, this._uri.PathAndQuery);
			foreach (KeyValuePair<string, string> keyValuePair in this._requestHeaders)
			{
				stringBuilder.AppendFormat("{0}:{1}\r\n", keyValuePair.Key, keyValuePair.Value);
			}
			stringBuilder.Append("\r\n");
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			byte[] array = new byte[bytes.Length];
			Array.Copy(bytes, 0, array, 0, bytes.Length);
			StringBuilderPool.Release(stringBuilder);
			return array;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0006C0E0 File Offset: 0x0006A2E0
		private byte[] WriteRequestBody()
		{
			return this._body;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0006C0E8 File Offset: 0x0006A2E8
		private bool ReadResponse(ITcpClient stream)
		{
			string text = this.ReadLine(stream);
			if (!this.ParseStatus(text))
			{
				this.Error("Failed to parse status header: " + text, NetworkFailure.BadServerResponse, new object[0]);
				return false;
			}
			string text2;
			for (;;)
			{
				text2 = this.ReadLine(stream);
				if (text2.Length == 0)
				{
					break;
				}
				if (!this.ParseHeader(text2))
				{
					goto Block_3;
				}
			}
			this._headersReceived = DateTime.Now;
			Stream stream2;
			if (this.GetResponseHeader("Transfer-Encoding") == "chunked")
			{
				stream2 = new WebRequest.ResponseStreamChunked(stream, this._lineBuffer);
			}
			else
			{
				string responseHeader = this.GetResponseHeader("Content-Length");
				if (string.IsNullOrEmpty(responseHeader))
				{
					this.Error("Failed to read body, content length header is missing", NetworkFailure.BadServerResponse, new object[0]);
				}
				int length = 0;
				if (!int.TryParse(responseHeader, out length))
				{
					this.Error("Failed to read body, content length header is invalid", NetworkFailure.BadServerResponse, new object[0]);
					return false;
				}
				stream2 = new WebRequest.ResponseStreamFixed(stream, length);
			}
			if (this.GetResponseHeader("Content-Encoding") == "gzip")
			{
				stream2 = new GZipInputStream(stream2);
			}
			this._outStream = stream2;
			if (this.OnComplete != null)
			{
				this.OnComplete(this);
			}
			return true;
			Block_3:
			this.Error("Failed to parse header: " + text2, NetworkFailure.BadServerResponse, new object[0]);
			return false;
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0006C248 File Offset: 0x0006A448
		public static byte ReadByte(byte[] byteBuffer, ITcpClient stream)
		{
			int i = 0;
			DateTime t = DateTime.Now + WebRequest._span;
			while (i < 1)
			{
				int num = stream.Read(byteBuffer, 0, 1);
				if (num < 0)
				{
					throw new IOException("Read Failed");
				}
				if (num != 0)
				{
					break;
				}
				if (DateTime.Now > t)
				{
					throw new IOException("Read Timed out");
				}
				Thread.Sleep(TimeSpan.FromMilliseconds(1.0));
			}
			return byteBuffer[0];
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0006C2D0 File Offset: 0x0006A4D0
		public static string ReadLine(List<byte> buffer, ITcpClient client)
		{
			byte[] byteBuffer = new byte[1];
			buffer.Clear();
			for (;;)
			{
				byte b = WebRequest.ReadByte(byteBuffer, client);
				if (b == 10)
				{
					break;
				}
				if (b != 13)
				{
					buffer.Add(b);
				}
			}
			return Encoding.GetString(buffer.ToArray());
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0006C320 File Offset: 0x0006A520
		private string ReadLine(ITcpClient s)
		{
			return WebRequest.ReadLine(this._lineBuffer, s);
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x0006C330 File Offset: 0x0006A530
		public string GetResponseHeader(string key)
		{
			string result;
			if (this._responseHeaders.TryGetValue(key.ToLower(), out result))
			{
				return result;
			}
			return string.Empty;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0006C35C File Offset: 0x0006A55C
		private bool ParseHeader(string header)
		{
			int num = header.IndexOf(':');
			if (num < 0)
			{
				Debug.LogError("Failed to parse header: " + header, new object[0]);
				return false;
			}
			string key = header.Substring(0, num).Trim().ToLower();
			string value = header.Substring(num + 1).Trim();
			this._responseHeaders[key] = value;
			return true;
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0006C3C4 File Offset: 0x0006A5C4
		private bool ParseStatus(string status)
		{
			string[] array = status.Split(new char[]
			{
				' '
			});
			if (array.Length < 3)
			{
				return false;
			}
			int statusCode = 0;
			if (!int.TryParse(array[1], out statusCode))
			{
				return false;
			}
			this.statusCode = statusCode;
			this.statusText = array[2];
			for (int i = 3; i < array.Length; i++)
			{
				this.statusText = this.statusText + " " + array[3];
			}
			return true;
		}

		// Token: 0x040010E5 RID: 4325
		private const int kReadTimeout = 25;

		// Token: 0x040010E6 RID: 4326
		private const int NUM_THREAD = 2;

		// Token: 0x040010E7 RID: 4327
		private const int kConnectionTimeout = 45;

		// Token: 0x040010E8 RID: 4328
		private static TimeSpan _span = TimeSpan.FromSeconds(25.0);

		// Token: 0x040010E9 RID: 4329
		private string _url;

		// Token: 0x040010EA RID: 4330
		private Uri _uri;

		// Token: 0x040010EB RID: 4331
		private Dictionary<string, string> _requestHeaders;

		// Token: 0x040010EC RID: 4332
		private Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

		// Token: 0x040010ED RID: 4333
		private string _method;

		// Token: 0x040010EE RID: 4334
		private byte[] _body;

		// Token: 0x040010EF RID: 4335
		private string _error;

		// Token: 0x040010F0 RID: 4336
		private bool _done;

		// Token: 0x040010F1 RID: 4337
		private Stream _outStream;

		// Token: 0x040010F2 RID: 4338
		private DateTime _requestSent;

		// Token: 0x040010F3 RID: 4339
		private DateTime _headersReceived;

		// Token: 0x040010F4 RID: 4340
		private long _bytesSent;

		// Token: 0x040010F5 RID: 4341
		private long _bytesRecieved;

		// Token: 0x040010F6 RID: 4342
		private static Dictionary<string, List<ITcpClient>> _connections = new Dictionary<string, List<ITcpClient>>();

		// Token: 0x040010F7 RID: 4343
		private NetworkFailure _failure;

		// Token: 0x040010F8 RID: 4344
		private static int _randomSeed = 0;

		// Token: 0x040010F9 RID: 4345
		private static int _connectionFailures = 0;

		// Token: 0x040010FA RID: 4346
		private static ThreadPool _pool;

		// Token: 0x040010FB RID: 4347
		private string _utf8Text;

		// Token: 0x040010FC RID: 4348
		private List<byte> _lineBuffer = new List<byte>(64);

		// Token: 0x0200040E RID: 1038
		private class BaseResponseStream : Stream
		{
			// Token: 0x0600195F RID: 6495 RVA: 0x0006C474 File Offset: 0x0006A674
			public BaseResponseStream(ITcpClient client)
			{
				this._tcpClient = client;
			}

			// Token: 0x06001960 RID: 6496 RVA: 0x0006C484 File Offset: 0x0006A684
			public override void Flush()
			{
			}

			// Token: 0x06001961 RID: 6497 RVA: 0x0006C488 File Offset: 0x0006A688
			protected void ReadInternal(byte[] buffer, int offset, int count)
			{
				int i = 0;
				DateTime t = DateTime.Now + WebRequest._span;
				while (i < count)
				{
					int count2 = count - i;
					int num = this._tcpClient.Read(buffer, offset + i, count2);
					if (num < 0)
					{
						throw new IOException("Read Failed");
					}
					if (num == 0)
					{
						if (DateTime.Now > t)
						{
							throw new IOException("Read Timed out");
						}
						Thread.Sleep(TimeSpan.FromMilliseconds(1.0));
					}
					else
					{
						i += num;
					}
				}
			}

			// Token: 0x06001962 RID: 6498 RVA: 0x0006C518 File Offset: 0x0006A718
			public override int Read(byte[] buffer, int offset, int count)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06001963 RID: 6499 RVA: 0x0006C520 File Offset: 0x0006A720
			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06001964 RID: 6500 RVA: 0x0006C528 File Offset: 0x0006A728
			public override void SetLength(long value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06001965 RID: 6501 RVA: 0x0006C530 File Offset: 0x0006A730
			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotImplementedException();
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06001966 RID: 6502 RVA: 0x0006C538 File Offset: 0x0006A738
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x06001967 RID: 6503 RVA: 0x0006C53C File Offset: 0x0006A73C
			public override bool CanSeek
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x06001968 RID: 6504 RVA: 0x0006C540 File Offset: 0x0006A740
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06001969 RID: 6505 RVA: 0x0006C544 File Offset: 0x0006A744
			public override long Length
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x0600196A RID: 6506 RVA: 0x0006C548 File Offset: 0x0006A748
			// (set) Token: 0x0600196B RID: 6507 RVA: 0x0006C54C File Offset: 0x0006A74C
			public override long Position
			{
				get
				{
					return 0L;
				}
				set
				{
				}
			}

			// Token: 0x04001102 RID: 4354
			protected ITcpClient _tcpClient;
		}

		// Token: 0x0200040F RID: 1039
		private class ResponseStreamFixed : WebRequest.BaseResponseStream
		{
			// Token: 0x0600196C RID: 6508 RVA: 0x0006C550 File Offset: 0x0006A750
			public ResponseStreamFixed(ITcpClient client, int length) : base(client)
			{
				this._remaining = length;
			}

			// Token: 0x0600196D RID: 6509 RVA: 0x0006C560 File Offset: 0x0006A760
			public override int Read(byte[] buffer, int offset, int count)
			{
				int num = Mathf.Min(count, this._remaining);
				if (num > 0)
				{
					base.ReadInternal(buffer, offset, num);
					this._remaining -= num;
					return num;
				}
				return 0;
			}

			// Token: 0x04001103 RID: 4355
			private int _remaining;
		}

		// Token: 0x02000410 RID: 1040
		private class ResponseStreamChunked : WebRequest.BaseResponseStream
		{
			// Token: 0x0600196E RID: 6510 RVA: 0x0006C59C File Offset: 0x0006A79C
			public ResponseStreamChunked(ITcpClient client, List<byte> lineBuffer) : base(client)
			{
				this._lineBuffer = lineBuffer;
			}

			// Token: 0x0600196F RID: 6511 RVA: 0x0006C5B4 File Offset: 0x0006A7B4
			public override int Read(byte[] buffer, int offset, int count)
			{
				int num = 0;
				while (num < count && !this._lastChunk)
				{
					if (this._currentChunk < 0)
					{
						this._currentChunk = this.ReadChunkSize();
						this._lastChunk = (this._currentChunk == 0);
					}
					if (this._currentChunk > 0)
					{
						int num2 = Mathf.Min(this._currentChunk, count - num);
						base.ReadInternal(buffer, offset + num, num2);
						num += num2;
						this._currentChunk -= num2;
					}
					if (this._currentChunk == 0)
					{
						this.ReadLine();
						this._currentChunk = -1;
						if (this._lastChunk)
						{
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x06001970 RID: 6512 RVA: 0x0006C664 File Offset: 0x0006A864
			private string ReadLine()
			{
				return WebRequest.ReadLine(this._lineBuffer, this._tcpClient);
			}

			// Token: 0x06001971 RID: 6513 RVA: 0x0006C678 File Offset: 0x0006A878
			private int ReadChunkSize()
			{
				string text = this.ReadLine();
				int result = 0;
				try
				{
					result = int.Parse(text, NumberStyles.HexNumber);
				}
				catch
				{
					throw new Exception("Failed to decoded chunked response, line:" + text);
				}
				return result;
			}

			// Token: 0x04001104 RID: 4356
			private int _currentChunk = -1;

			// Token: 0x04001105 RID: 4357
			private List<byte> _lineBuffer;

			// Token: 0x04001106 RID: 4358
			private bool _lastChunk;
		}
	}
}
