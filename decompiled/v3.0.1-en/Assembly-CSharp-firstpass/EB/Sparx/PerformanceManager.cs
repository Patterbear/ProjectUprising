using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200057F RID: 1407
	public class PerformanceManager : SubSystem
	{
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x0009D0A0 File Offset: 0x0009B2A0
		public PerformanceConfig Config
		{
			get
			{
				return this._config;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0009D0A8 File Offset: 0x0009B2A8
		public FPSCounter FPS
		{
			get
			{
				return this._FPS;
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0009D0B0 File Offset: 0x0009B2B0
		public override void Initialize(Config config)
		{
			this._config = config.PerformanceConfig;
			this._api = new PerformanceAPI(base.Hub.ApiEndPoint);
			this._FPS = new FPSCounter();
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0009D0E0 File Offset: 0x0009B2E0
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("performance", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			else
			{
				this.Fetch(null, string.Empty, string.Empty, string.Empty, false);
			}
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x0009D134 File Offset: 0x0009B334
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x0009D138 File Offset: 0x0009B338
		private void OnFetch(string err, object data)
		{
			if (data != null)
			{
				Debug.Log("SparxPerformanceManager: connected and fetched data", new object[0]);
				if (this._config.DataLoadedHandler != null)
				{
					this._config.DataLoadedHandler(data);
				}
			}
			else
			{
				Debug.LogError("SparxPerformanceManager: fetched null data : " + err, new object[0]);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x0009D1A0 File Offset: 0x0009B3A0
		public void Fetch(Action cb = null, string forceDevice = "", string forceCPU = "", string forceGPU = "", bool forceHighMemory = false)
		{
			int platform = 0;
			string device = (forceDevice.Length != 0) ? forceDevice : SystemInfo.deviceModel;
			string cpu = (forceCPU.Length != 0) ? forceCPU : SystemInfo.processorType;
			string gpu = (forceGPU.Length != 0) ? forceGPU : SystemInfo.graphicsDeviceName;
			int memory = (!forceHighMemory) ? SystemInfo.systemMemorySize : 2048;
			if (this._config.GetPlatformHandler != null)
			{
				platform = this._config.GetPlatformHandler();
			}
			this._api.Fetch(device, cpu, gpu, platform, memory, delegate(string err, object result)
			{
				if (string.IsNullOrEmpty(err))
				{
					this.OnFetch(string.Empty, result);
				}
				else
				{
					this.OnFetch(err, null);
				}
				if (cb != null)
				{
					cb();
				}
			});
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x0009D268 File Offset: 0x0009B468
		public void Update()
		{
			this._FPS.Update();
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x0009D278 File Offset: 0x0009B478
		public void LevelStarted()
		{
			this._FPS.ResetAndStartCounter();
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x0009D288 File Offset: 0x0009B488
		public void LevelPaused()
		{
			this._FPS.PauseCounter();
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x0009D298 File Offset: 0x0009B498
		public void LevelUnPaused()
		{
			this._FPS.UnPauseCounter();
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x0009D2A8 File Offset: 0x0009B4A8
		public void LevelEnded(string currentScene, string currentProfileId, bool reportStats = true, Hashtable extraStats = null)
		{
			if (reportStats)
			{
				Hub.Instance.PerformanceManager.ReportStats(currentScene, currentProfileId, extraStats);
			}
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x0009D2C4 File Offset: 0x0009B4C4
		public void ReportStats(string scene, string profileId, Hashtable extraStats)
		{
			float currentFPS = this._FPS.GetCurrentFPS();
			if (currentFPS <= 0f || float.IsNaN(currentFPS))
			{
				return;
			}
			int num = -1;
			if (this._config.GetPlatformHandler != null)
			{
				num = this._config.GetPlatformHandler();
			}
			Hashtable hashtable = (extraStats == null) ? new Hashtable() : new Hashtable(extraStats);
			hashtable["plt"] = num;
			hashtable["scn"] = scene;
			hashtable["prf"] = profileId;
			hashtable["dev"] = SystemInfo.deviceModel;
			hashtable["cpu"] = SystemInfo.processorType;
			hashtable["gpu"] = SystemInfo.graphicsDeviceName;
			hashtable["mem"] = SystemInfo.systemMemorySize;
			Hashtable hashtable2 = new Hashtable();
			hashtable2["avg"] = currentFPS;
			hashtable2["frames"] = this._FPS.GetTotalFrames();
			Dictionary<FPSCounter.FRAME_BUCKETS, int> currentFrameBuckets = this._FPS.GetCurrentFrameBuckets();
			foreach (object obj in Enum.GetValues(typeof(FPSCounter.FRAME_BUCKETS)))
			{
				FPSCounter.FRAME_BUCKETS frame_BUCKETS = (FPSCounter.FRAME_BUCKETS)((int)obj);
				hashtable2[frame_BUCKETS.ToString()] = currentFrameBuckets[frame_BUCKETS];
			}
			hashtable["fps"] = hashtable2;
			Debug.Log("PerformanceManager: ReportStats", new object[0]);
			Telemetry.Event("perf/fps", 1, hashtable);
		}

		// Token: 0x040017AC RID: 6060
		private PerformanceConfig _config = new PerformanceConfig();

		// Token: 0x040017AD RID: 6061
		private PerformanceAPI _api;

		// Token: 0x040017AE RID: 6062
		private FPSCounter _FPS;
	}
}
