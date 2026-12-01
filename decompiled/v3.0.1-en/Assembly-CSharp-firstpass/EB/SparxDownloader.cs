using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB.Net;
using UnityEngine;

namespace EB
{
	// Token: 0x020003A3 RID: 931
	public class SparxDownloader
	{
		// Token: 0x0600173C RID: 5948 RVA: 0x00062358 File Offset: 0x00060558
		public SparxDownloader(GameObject downloadManager)
		{
			this._downloadManager = downloadManager;
			this._tracker = new SparxDownloader.DownloadTracker();
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x00062374 File Offset: 0x00060574
		public SparxDownloader.DownloadTracker Tracker
		{
			get
			{
				return this._tracker;
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0006237C File Offset: 0x0006057C
		public Coroutine Download(string url, long expectedSize, string cachePath)
		{
			return Coroutines.Run(this._Download(url, expectedSize, cachePath));
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0006238C File Offset: 0x0006058C
		public IEnumerator _Download(string url, long expectedSize, string cachePath)
		{
			Stream outstream = null;
			string tempFilename = Cache.GetTempFilePath(url);
			try
			{
				File.Delete(tempFilename);
			}
			catch
			{
			}
			try
			{
				File.Delete(cachePath);
			}
			catch
			{
			}
			try
			{
				outstream = File.Create(tempFilename);
			}
			catch
			{
				this.Emit(url, "ID_SPARX_FILESYSTEM_ERROR_NOSPACE", string.Empty);
				yield break;
			}
			bool requestSuccess = false;
			yield return Coroutines.Run(this.ExecuteRequest(url, expectedSize, outstream, delegate(bool success)
			{
				requestSuccess = success;
			}));
			try
			{
				outstream.Close();
			}
			catch
			{
			}
			if (requestSuccess)
			{
				try
				{
					File.Move(tempFilename, cachePath);
				}
				catch
				{
					this.Emit(url, "ID_SPARX_CONTENT_FAILED", string.Empty);
					yield break;
				}
				this.Emit(url, string.Empty, "file://" + cachePath);
			}
			else
			{
				this.Emit(url, "ID_SPARX_CONTENT_FAILED", string.Empty);
			}
			yield break;
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x000623D4 File Offset: 0x000605D4
		protected virtual IEnumerator ExecuteRequest(string url, long expectedSize, Stream outstream, Action<bool> onCompletion)
		{
			this._tracker.Add(url, expectedSize);
			WebRequest request = new WebRequest(url);
			request.OnComplete = delegate(WebRequest reqResult)
			{
				Stream stream = request.stream;
				byte[] array = new byte[8192];
				for (;;)
				{
					int num = stream.Read(array, 0, array.Length);
					if (num > 0)
					{
						this._tracker.Update(url, (long)num);
						outstream.Write(array, 0, num);
					}
					else if (num == 0)
					{
						break;
					}
				}
			};
			request.Start();
			while (!request.isDone)
			{
				yield return 1;
			}
			long receivedBytes = this._tracker[url].received;
			this._tracker.Remove(url);
			bool success = string.IsNullOrEmpty(request.error) && receivedBytes == expectedSize;
			onCompletion(success);
			yield break;
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0006242C File Offset: 0x0006062C
		private void Emit(string url, string err, string file)
		{
			Hashtable hashtable = new Hashtable();
			if (url != null)
			{
				hashtable["url"] = url;
			}
			if (err != null)
			{
				hashtable["err"] = err;
			}
			if (file != null)
			{
				hashtable["file"] = file;
			}
			string value = JSON.Stringify(hashtable);
			this._downloadManager.SendMessage("OnDownloadResult", value);
		}

		// Token: 0x04000EDF RID: 3807
		private const string kMessageMethod = "OnDownloadResult";

		// Token: 0x04000EE0 RID: 3808
		private GameObject _downloadManager;

		// Token: 0x04000EE1 RID: 3809
		protected SparxDownloader.DownloadTracker _tracker;

		// Token: 0x020003A4 RID: 932
		public class DownloadTracker
		{
			// Token: 0x06001743 RID: 5955 RVA: 0x000624A4 File Offset: 0x000606A4
			public void Add(string url, long size)
			{
				try
				{
					Dictionary<string, SparxDownloader.DownloadTracker.Stats> downloads = this._downloads;
					lock (downloads)
					{
						this._downloads.Add(url, new SparxDownloader.DownloadTracker.Stats
						{
							size = size,
							received = 0L
						});
					}
				}
				catch (ArgumentException)
				{
					Debug.LogError("[CoreDownload] Downloading " + url + " multiple times", new object[0]);
				}
				catch (Exception ex)
				{
					Debug.LogError("[CoreDownload] Unknown error adding " + url + ": " + ex.ToString(), new object[0]);
				}
			}

			// Token: 0x17000266 RID: 614
			public SparxDownloader.DownloadTracker.Stats this[string url]
			{
				get
				{
					Dictionary<string, SparxDownloader.DownloadTracker.Stats> downloads = this._downloads;
					SparxDownloader.DownloadTracker.Stats result;
					lock (downloads)
					{
						this._downloads.TryGetValue(url, out result);
					}
					return result;
				}
			}

			// Token: 0x06001745 RID: 5957 RVA: 0x000625E0 File Offset: 0x000607E0
			public void Update(string url, long received)
			{
				Dictionary<string, SparxDownloader.DownloadTracker.Stats> downloads = this._downloads;
				bool flag;
				lock (downloads)
				{
					SparxDownloader.DownloadTracker.Stats value;
					flag = this._downloads.TryGetValue(url, out value);
					if (flag)
					{
						value.received += received;
						this._downloads[url] = value;
					}
				}
				if (!flag)
				{
					Debug.LogError("[CoreDownload] Updating unknown url " + url, new object[0]);
				}
			}

			// Token: 0x06001746 RID: 5958 RVA: 0x00062670 File Offset: 0x00060870
			public void Remove(string url)
			{
				Dictionary<string, SparxDownloader.DownloadTracker.Stats> downloads = this._downloads;
				bool flag;
				lock (downloads)
				{
					flag = this._downloads.Remove(url);
				}
				if (!flag)
				{
					Debug.LogError("[CoreDownload] Removing unknown url " + url, new object[0]);
				}
			}

			// Token: 0x04000EE2 RID: 3810
			private Dictionary<string, SparxDownloader.DownloadTracker.Stats> _downloads = new Dictionary<string, SparxDownloader.DownloadTracker.Stats>();

			// Token: 0x020003A5 RID: 933
			public struct Stats
			{
				// Token: 0x17000267 RID: 615
				// (get) Token: 0x06001747 RID: 5959 RVA: 0x000626DC File Offset: 0x000608DC
				public float DownloadProgress
				{
					get
					{
						if (this.size > 0L)
						{
							return (float)this.received / (float)this.size;
						}
						return 0f;
					}
				}

				// Token: 0x04000EE3 RID: 3811
				public long size;

				// Token: 0x04000EE4 RID: 3812
				public long received;
			}
		}
	}
}
