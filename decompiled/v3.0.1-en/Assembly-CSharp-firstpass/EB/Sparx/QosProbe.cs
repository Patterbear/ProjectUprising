using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000608 RID: 1544
	public class QosProbe : IDisposable
	{
		// Token: 0x06002B1C RID: 11036 RVA: 0x000AD7A0 File Offset: 0x000AB9A0
		public QosProbe(int numProbes, int timeoutMs, int size, string hostname, int port)
		{
			this._num = numProbes;
			this._sent = 0;
			this._size = size;
			this._host = hostname;
			this._port = port;
			this._timeout = timeoutMs;
			this._min = 2.1474836E+09f;
			this._max = 0f;
			int num = 10000;
			while (this._client == null)
			{
				try
				{
					this._client = new UdpClient(num, AddressFamily.InterNetwork);
				}
				catch
				{
					num++;
				}
			}
			Debug.Log(string.Concat(new object[]
			{
				"QosProbe Bound to ",
				num,
				" for  ",
				hostname
			}), new object[0]);
			this.SendProbe();
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06002B1D RID: 11037 RVA: 0x000AD880 File Offset: 0x000ABA80
		// (remove) Token: 0x06002B1E RID: 11038 RVA: 0x000AD89C File Offset: 0x000ABA9C
		public event Action OnComplete;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002B1F RID: 11039 RVA: 0x000AD8B8 File Offset: 0x000ABAB8
		// (remove) Token: 0x06002B20 RID: 11040 RVA: 0x000AD8D4 File Offset: 0x000ABAD4
		public event Action<string> OnError;

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x000AD8F0 File Offset: 0x000ABAF0
		public int AvgPing
		{
			get
			{
				if (this._received == 0)
				{
					return 0;
				}
				return Mathf.RoundToInt(this._sum / (float)this._received);
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x000AD920 File Offset: 0x000ABB20
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000AD928 File Offset: 0x000ABB28
		public void Dispose()
		{
			this.OnComplete = null;
			try
			{
				this._client.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000AD970 File Offset: 0x000ABB70
		private void SendProbe()
		{
			if (this._sent < this._num)
			{
				Coroutines.Run(this._Send());
			}
			else if (this.OnComplete != null)
			{
				this.OnComplete();
			}
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000AD9B8 File Offset: 0x000ABBB8
		private IEnumerator _Send()
		{
			this._sent++;
			byte[] bytes = Crypto.RandomBytes(this._size);
			if (this._hostEntry == null)
			{
				IAsyncResult dns = Dns.BeginGetHostAddresses(this._host, null, null);
				while (!dns.IsCompleted)
				{
					yield return 1;
				}
				try
				{
					IPAddress[] ips = Dns.EndGetHostAddresses(dns);
					foreach (IPAddress ip in ips)
					{
						if (ip.AddressFamily == AddressFamily.InterNetwork)
						{
							this._hostEntry = ip;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (this._hostEntry == null && this.OnError != null)
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_FAILED_DNS"));
				yield break;
			}
			IPEndPoint ep = new IPEndPoint(this._hostEntry, this._port);
			try
			{
				this._client.Send(bytes, bytes.Length, ep);
			}
			catch
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				yield break;
			}
			float ping = 0f;
			DateTime start = DateTime.Now;
			IAsyncResult async = this._client.BeginReceive(delegate(IAsyncResult ar)
			{
				ping = (float)(DateTime.Now - start).TotalMilliseconds;
			}, null);
			float timeout = Time.realtimeSinceStartup + (float)this._timeout / 1000f;
			while (!async.IsCompleted)
			{
				if (Time.realtimeSinceStartup >= timeout)
				{
					Debug.LogWarning("QosProbe timed out to " + this._host, new object[0]);
					yield return new WaitForFixedUpdate();
					this.SendProbe();
					yield break;
				}
				yield return 1;
			}
			this._received++;
			try
			{
				this._data = this._client.EndReceive(async, ref ep);
			}
			catch
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				yield break;
			}
			this._sum += ping;
			this._max = Mathf.Max(this._max, ping);
			this._min = Mathf.Min(this._min, ping);
			this.SendProbe();
			yield break;
		}

		// Token: 0x04001A07 RID: 6663
		private UdpClient _client;

		// Token: 0x04001A08 RID: 6664
		private int _sent;

		// Token: 0x04001A09 RID: 6665
		private int _received;

		// Token: 0x04001A0A RID: 6666
		private int _size;

		// Token: 0x04001A0B RID: 6667
		private int _num;

		// Token: 0x04001A0C RID: 6668
		private string _host;

		// Token: 0x04001A0D RID: 6669
		private int _port;

		// Token: 0x04001A0E RID: 6670
		private int _timeout;

		// Token: 0x04001A0F RID: 6671
		private IPAddress _hostEntry;

		// Token: 0x04001A10 RID: 6672
		private byte[] _data;

		// Token: 0x04001A11 RID: 6673
		private float _sum;

		// Token: 0x04001A12 RID: 6674
		private float _min;

		// Token: 0x04001A13 RID: 6675
		private float _max;
	}
}
