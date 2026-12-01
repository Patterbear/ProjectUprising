using System;
using System.IO;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x020003AC RID: 940
	public class FakeWWW : CustomYieldInstruction, IDisposable
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x00062E70 File Offset: 0x00061070
		public FakeWWW(string url)
		{
			if (url.StartsWith("file://"))
			{
				string text = url.Replace("file://", string.Empty);
				Debug.Log("[FakeWWWW] File loading " + text, new object[0]);
				StreamReader streamReader = null;
				try
				{
					streamReader = new StreamReader(text);
					this._text = streamReader.ReadToEnd();
				}
				catch (Exception ex)
				{
					Debug.LogError("[FakeWWWW] Failed to load " + url + " " + ex.ToString(), new object[0]);
					this._error = ex.ToString();
				}
				finally
				{
					if (streamReader != null)
					{
						streamReader.Close();
					}
				}
			}
			else
			{
				this._startTime = Time.realtimeSinceStartup;
				Debug.Log("[WWW] Loading: " + url, new object[0]);
				this._www = new WWW(url);
			}
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x00062F88 File Offset: 0x00061188
		~FakeWWW()
		{
			this.Dispose(false);
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x00062FC4 File Offset: 0x000611C4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x00062FD4 File Offset: 0x000611D4
		public void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (this._www != null)
				{
					this._www.Dispose();
					this._www = null;
				}
				this._disposed = true;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x00063008 File Offset: 0x00061208
		public override bool keepWaiting
		{
			get
			{
				if (!this.isDone)
				{
					if (Time.realtimeSinceStartup - this._startTime > 30f)
					{
						Debug.LogWarning("[WWW] Abnormally long load time for WWW request", new object[0]);
						this._startTime = Time.realtimeSinceStartup;
					}
					return true;
				}
				return false;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00063054 File Offset: 0x00061254
		public bool isDone
		{
			get
			{
				return this._www == null || this._www.isDone;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x00063070 File Offset: 0x00061270
		public string text
		{
			get
			{
				if (this._www != null)
				{
					return this._www.text;
				}
				return this._text;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00063090 File Offset: 0x00061290
		public string error
		{
			get
			{
				if (this._www != null)
				{
					return this._www.error;
				}
				return this._error;
			}
		}

		// Token: 0x04000EF0 RID: 3824
		private const string kFileScheme = "file://";

		// Token: 0x04000EF1 RID: 3825
		private bool _disposed;

		// Token: 0x04000EF2 RID: 3826
		private float _startTime = -1f;

		// Token: 0x04000EF3 RID: 3827
		private WWW _www;

		// Token: 0x04000EF4 RID: 3828
		private string _text;

		// Token: 0x04000EF5 RID: 3829
		private string _error;
	}
}
