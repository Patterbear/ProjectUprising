using System;
using System.Collections;
using System.Collections.Generic;
using EB.FileSystem;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200056F RID: 1391
	public class OTAManager : AutoRefreshingManager
	{
		// Token: 0x0600258E RID: 9614 RVA: 0x0009A2C0 File Offset: 0x000984C0
		public OTAManager() : base("ota", 1)
		{
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x0009A2DC File Offset: 0x000984DC
		public override bool Optional
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x0009A2E0 File Offset: 0x000984E0
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._config = config.OTAConfig;
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x0009A2F8 File Offset: 0x000984F8
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			Debug.Log("[SparxOTAManager] ota data time: {0} data: \n{1} ", new object[]
			{
				Time.realtimeSinceStartup,
				JSON.Stringify(data)
			});
			List<OTAManager.OTAFile> list = new List<OTAManager.OTAFile>();
			if (data.ContainsKey("otasets"))
			{
				if (data["otasets"] is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)data["otasets"];
					foreach (object obj in enumerable)
					{
						List<OTAManager.OTAFile> collection = new List<OTAManager.OTAFile>();
						Serialization.Deserialize<List<OTAManager.OTAFile>>(Dot.Find("files", obj), ref collection);
						list.AddRange(collection);
					}
				}
				else
				{
					Debug.LogError("Malformed response for OTA, otasets", new object[0]);
					cb(false);
				}
			}
			else
			{
				Serialization.Deserialize<List<OTAManager.OTAFile>>(Dot.Find("files", data), ref list);
			}
			this.DownloadFiles(list, cb);
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x0009A41C File Offset: 0x0009861C
		private void DownloadFiles(List<OTAManager.OTAFile> files, Action<bool> cb)
		{
			int num = 0;
			foreach (OTAManager.OTAFile otafile in files)
			{
				otafile.index = num;
				num++;
			}
			this._pendingOTA = new OTAManager.OTASession
			{
				files = files,
				callback = cb
			};
			if (!this._downloading)
			{
				this._downloading = true;
				Coroutines.Run(this._DownloadQueuedFiles());
			}
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x0009A4BC File Offset: 0x000986BC
		private IEnumerator _DownloadQueuedFiles()
		{
			while (!Assets.IsInitialized())
			{
				yield return WaitFor.Get(1f);
			}
			while (this._mounting)
			{
				yield return WaitFor.Get(1f);
			}
			OTAError otaError = null;
			OTAManager.OTASession currentOTA = null;
			int foregroundMountCount = 0;
			int backgroundMountCount = 0;
			if (!Cache.CanUseCache)
			{
				Debug.LogError("[SparxOTManager::MountFiles] Can not Cache", new object[0]);
				otaError = new OTAError(OTAError.eErrorType.CacheDisabled, null);
				Hashtable eventData = new Hashtable();
				eventData["reason"] = "nocache";
				Telemetry.Event("ota_error", 1, eventData);
				Telemetry.Flush();
			}
			else
			{
				Debug.Log("[SparxOTAManager] Beginning download queue", new object[0]);
				yield return Cache.ClearTemp();
				float waitTime = 0.1f;
				Queue<OTAManager.OTAFile> downloadQueue = new Queue<OTAManager.OTAFile>();
				int downloadCount = 0;
				Screen.sleepTimeout = -1;
				long requiredSpace;
				long availableSpace;
				OTAManager.OTAFile file;
				Hashtable eventData3;
				for (;;)
				{
					if (this._pendingOTA != null)
					{
						currentOTA = this._pendingOTA;
						this._pendingOTA = null;
						if (base.State != SubSystemState.Connected)
						{
							List<string> validUrls = ArrayUtils.Map<OTAManager.OTAFile, string>(currentOTA.files, (OTAManager.OTAFile f) => f.url);
							yield return Cache.ClearWithWhitelist(OTAManager.kFilePattern, validUrls);
						}
						downloadQueue.Clear();
						foreach (OTAManager.OTAFile otaFile2 in currentOTA.files)
						{
							if (Download.Instance.IsInCache(otaFile2.url, otaFile2.uncompressed))
							{
								otaFile2.destinationUrl = Download.GetCacheUrl(otaFile2.url);
							}
						}
						OTAManager.FilterAndAppend(currentOTA.files, downloadQueue, (OTAManager.OTAFile otaFile) => !otaFile.background && otaFile.destinationUrl == null);
						OTAManager.FilterAndAppend(currentOTA.files, downloadQueue, (OTAManager.OTAFile otaFile) => otaFile.background && otaFile.destinationUrl == null);
						downloadCount = downloadQueue.Count;
						requiredSpace = OTAManager.GetRequiredSpace(downloadQueue);
						availableSpace = Cache.AvailableSpace;
						if (availableSpace < requiredSpace)
						{
							break;
						}
						Debug.Log("[SparxOTAManager::MountFiles] Room available required {0}, available: {1}", new object[]
						{
							requiredSpace,
							availableSpace
						});
						foregroundMountCount = ArrayUtils.Reduce<int, OTAManager.OTAFile>(currentOTA.files, 0, (int total, OTAManager.OTAFile otaFile) => total + (otaFile.background ? 0 : 1));
						backgroundMountCount = ArrayUtils.Reduce<int, OTAManager.OTAFile>(currentOTA.files, 0, (int total, OTAManager.OTAFile otaFile) => total + ((!otaFile.background) ? 0 : 1));
					}
					if (downloadQueue.Count == 0)
					{
						goto Block_13;
					}
					file = downloadQueue.Peek();
					if (base.State != SubSystemState.Connected && foregroundMountCount > 0 && file.background)
					{
						Debug.Log("[SparxOTAManger] Initial foreground mount", new object[0]);
						foregroundMountCount = 0;
						yield return this._MountFilesOnly(currentOTA.files);
						currentOTA.callback(true);
					}
					DateTime downloadStartTime = DateTime.UtcNow;
					int currentDownload = downloadCount - downloadQueue.Count + 1;
					this._config.Listener.OnOTADownloadStarted(file.name, file.size, file.background, currentDownload, downloadCount);
					Hashtable eventData2 = new Hashtable();
					eventData2["file"] = file.name;
					eventData2["order"] = file.index;
					eventData2["version"] = file.cl;
					Telemetry.Event("ota_download_start", 1, eventData2);
					Telemetry.Flush();
					bool done = false;
					Download.Instance.SaveToFile(file.url, file.uncompressed, delegate(string err, string newUrl)
					{
						if (string.IsNullOrEmpty(err))
						{
							Debug.Log("[SparxOTAManager] Downloaded {0}->{1}", new object[]
							{
								file.url,
								newUrl
							});
							Hashtable hashtable = new Hashtable();
							hashtable["file"] = file.name;
							hashtable["order"] = file.index;
							double totalSeconds = (DateTime.UtcNow - downloadStartTime).TotalSeconds;
							hashtable["downloadTime"] = totalSeconds;
							hashtable["dataRate"] = ((totalSeconds <= 0.0) ? 0.0 : ((double)file.size / totalSeconds));
							hashtable["version"] = file.cl;
							Telemetry.Event("ota_download_complete", 1, hashtable);
							Telemetry.Flush();
							file.destinationUrl = newUrl;
						}
						else
						{
							Debug.LogError("[SparxOTAManager] Error downloading {0}: {1}", new object[]
							{
								file.url,
								err
							});
						}
						done = true;
					});
					while (!done)
					{
						float downloadProgress = Download.Instance.GetDownloadProgress(file.url);
						this._config.Listener.OnOTADownloadProgress(file.name, downloadProgress);
						yield return null;
					}
					if (string.IsNullOrEmpty(file.destinationUrl))
					{
						eventData3 = new Hashtable();
						eventData3["file"] = file.name;
						eventData3["order"] = file.index;
						eventData3["version"] = file.cl;
						if (Application.internetReachability == NetworkReachability.NotReachable)
						{
							goto Block_19;
						}
						eventData3["reason"] = "retry";
						eventData3["wait"] = waitTime;
						Telemetry.Event("ota_error", 1, eventData3);
						Telemetry.Flush();
						Debug.LogWarning("[SparxOTAManager] Retrying {0}, waiting {1} sec", new object[]
						{
							file.url,
							waitTime
						});
						yield return new WaitForSeconds(waitTime);
						waitTime = Mathf.Min(waitTime * 1.5f, 10f);
					}
					else
					{
						this._config.Listener.OnOTADownloadProgress(file.name, 1f);
						downloadQueue.Dequeue();
					}
				}
				Debug.LogError("[SparxOTAManager::MountFiles] Not enough room: required {0}, available: {1}", new object[]
				{
					requiredSpace,
					availableSpace
				});
				otaError = new OTAError(OTAError.eErrorType.OutOfDiskSpace, requiredSpace);
				Hashtable eventData4 = new Hashtable();
				eventData4["reason"] = "nospace";
				Telemetry.Event("ota_error", 1, eventData4);
				Telemetry.Flush();
				Block_13:
				goto IL_821;
				Block_19:
				Debug.LogError("[SparxOTAManager] Error downloading {0}: Internet not reachable", new object[]
				{
					file.url
				});
				otaError = new OTAError(OTAError.eErrorType.NoNetwork, null);
				eventData3["reason"] = "nonetwork";
				Telemetry.Event("ota_error", 1, eventData3);
				Telemetry.Flush();
				IL_821:
				if (base.State != SubSystemState.Connected && foregroundMountCount + backgroundMountCount > 0)
				{
					Debug.Log("[SparxOTAManger] Final foreground mount", new object[0]);
					foregroundMountCount = 0;
					backgroundMountCount = 0;
					yield return this._MountFilesOnly(currentOTA.files);
					currentOTA.callback(true);
				}
			}
			Screen.sleepTimeout = -2;
			Debug.Log("[SparxOTAManager] Ending download queue", new object[0]);
			this._downloading = false;
			if (otaError != null)
			{
				this._config.Listener.OnOTAError(otaError);
			}
			else
			{
				Telemetry.Event("ota_complete", 1, null);
				Debug.Log("[SparxOTAManager] Download successful", new object[0]);
				if (foregroundMountCount + backgroundMountCount > 0)
				{
					Debug.Log("[SparxOTAManager] Notifying game that mount is available", new object[0]);
					this._mountOTA = currentOTA.files;
					currentOTA.callback(true);
					this._config.Listener.OnOTAMountAvailable();
				}
			}
			yield break;
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x0009A4D8 File Offset: 0x000986D8
		public bool MountFiles()
		{
			if (this._mounting)
			{
				return true;
			}
			if (!this._downloading && this._mountOTA != null)
			{
				this._mounting = true;
				Coroutines.Run(this._MountFiles(this._mountOTA));
				return true;
			}
			return false;
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x0009A524 File Offset: 0x00098724
		private IEnumerator _MountFiles(List<OTAManager.OTAFile> files)
		{
			List<string> validUrls = ArrayUtils.Map<OTAManager.OTAFile, string>(files, (OTAManager.OTAFile f) => f.url);
			yield return Cache.ClearWithWhitelist(OTAManager.kFilePattern, validUrls);
			yield return this._MountFilesOnly(files);
			this._mounting = false;
			yield break;
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x0009A550 File Offset: 0x00098750
		private IEnumerator _MountFilesOnly(List<OTAManager.OTAFile> files)
		{
			Hashtable eventData = new Hashtable();
			Telemetry.Event("ota_mount_start", 1, eventData);
			Telemetry.Flush();
			bool mountErr = false;
			foreach (OTAManager.OTAFile file in files)
			{
				if (string.IsNullOrEmpty(file.destinationUrl))
				{
					Debug.Log("[SparxOTAManager] " + file.url + " has no destination url for mounting", new object[0]);
					mountErr = true;
					Hashtable eventData2 = new Hashtable();
					eventData2["file"] = file.name;
					eventData2["order"] = file.index;
					eventData2["version"] = file.cl;
					Telemetry.Event("ota_mount_desterr", 1, eventData2);
					Telemetry.Flush();
				}
				else
				{
					string packfileUrl = string.Empty;
					if (PackDriver.GetPackfile(file.destinationUrl, file.name, out packfileUrl))
					{
						yield return Assets.LoadPacks(packfileUrl, file.name + "/");
						this._config.Listener.OnOTAMounted(file.url);
					}
					else
					{
						Debug.LogError("[SparxOTAManager] Failed to find packs.txt file for " + file.url + " at " + file.destinationUrl, new object[0]);
						mountErr = true;
						Hashtable eventData3 = new Hashtable();
						eventData3["file"] = file.name;
						eventData3["order"] = file.index;
						eventData3["version"] = file.cl;
						Telemetry.Event("ota_mount_packserr", 1, eventData3);
						Telemetry.Flush();
					}
				}
			}
			if (!mountErr)
			{
				Hashtable eventData4 = new Hashtable();
				Telemetry.Event("ota_mount_done", 1, eventData4);
				Telemetry.Flush();
			}
			yield break;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x0009A57C File Offset: 0x0009877C
		private static void FilterAndAppend(List<OTAManager.OTAFile> list, Queue<OTAManager.OTAFile> downloadQueue, Function<bool, OTAManager.OTAFile> pred)
		{
			foreach (OTAManager.OTAFile otafile in list)
			{
				if (pred(otafile))
				{
					downloadQueue.Enqueue(otafile);
				}
			}
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x0009A5EC File Offset: 0x000987EC
		private static long GetRequiredSpace(Queue<OTAManager.OTAFile> downloadQueue)
		{
			long num = 0L;
			foreach (OTAManager.OTAFile otafile in downloadQueue)
			{
				num += otafile.uncompressed;
			}
			return num;
		}

		// Token: 0x0400173D RID: 5949
		private const int APIVersion = 1;

		// Token: 0x0400173E RID: 5950
		private const float kRetryMultiplier = 1.5f;

		// Token: 0x0400173F RID: 5951
		private const float kInitialRetryWait = 0.1f;

		// Token: 0x04001740 RID: 5952
		private const float kMaxWaitTime = 10f;

		// Token: 0x04001741 RID: 5953
		private static readonly string kFilePattern = "*.wad";

		// Token: 0x04001742 RID: 5954
		private OTAConfig _config;

		// Token: 0x04001743 RID: 5955
		private bool _downloading;

		// Token: 0x04001744 RID: 5956
		private OTAManager.OTASession _pendingOTA;

		// Token: 0x04001745 RID: 5957
		private bool _mounting;

		// Token: 0x04001746 RID: 5958
		private List<OTAManager.OTAFile> _mountOTA;

		// Token: 0x02000570 RID: 1392
		public enum ENewWadClientAction
		{
			// Token: 0x04001748 RID: 5960
			Automount,
			// Token: 0x04001749 RID: 5961
			RestartBeforeDownloading,
			// Token: 0x0400174A RID: 5962
			DownloadThenRestart,
			// Token: 0x0400174B RID: 5963
			DownloadOnly
		}

		// Token: 0x02000571 RID: 1393
		[Serializable]
		public class OTAFile
		{
			// Token: 0x0400174C RID: 5964
			[Serializable(Tag = "_id")]
			public string id = string.Empty;

			// Token: 0x0400174D RID: 5965
			[Serializable(Tag = "url")]
			public string url = string.Empty;

			// Token: 0x0400174E RID: 5966
			[Serializable(Tag = "name")]
			public string name = string.Empty;

			// Token: 0x0400174F RID: 5967
			[Serializable(Tag = "size")]
			public long size;

			// Token: 0x04001750 RID: 5968
			[Serializable(Tag = "uncompressed")]
			public long uncompressed;

			// Token: 0x04001751 RID: 5969
			[Serializable(Tag = "background")]
			public bool background;

			// Token: 0x04001752 RID: 5970
			[Serializable(Tag = "clientAction")]
			public OTAManager.ENewWadClientAction clientAction;

			// Token: 0x04001753 RID: 5971
			[Serializable(Tag = "cl")]
			public string cl = string.Empty;

			// Token: 0x04001754 RID: 5972
			[NoSerialize]
			public int index = -1;

			// Token: 0x04001755 RID: 5973
			[NoSerialize]
			public string destinationUrl;
		}

		// Token: 0x02000572 RID: 1394
		private class OTASession
		{
			// Token: 0x04001756 RID: 5974
			public List<OTAManager.OTAFile> files;

			// Token: 0x04001757 RID: 5975
			public Action<bool> callback;
		}
	}
}
