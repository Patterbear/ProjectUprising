using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000502 RID: 1282
	public class BenchmarkManager : SubSystem
	{
		// Token: 0x06002164 RID: 8548 RVA: 0x00087C18 File Offset: 0x00085E18
		static BenchmarkManager()
		{
			BenchmarkManager._stopwatch = new Stopwatch();
			BenchmarkManager.GlobalLoadTimer = new BenchmarkManager.LoadTimer("Global", false);
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x00087C6C File Offset: 0x00085E6C
		public override void Initialize(Config config)
		{
			this._api = new BenchmarkAPI(base.Hub.ApiEndPoint);
			BenchmarkManager._stopwatch.Start();
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x00087C9C File Offset: 0x00085E9C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("benchmark", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._enablePerformanceBenchmarks = Dot.Bool("performance", hashtable, this._enablePerformanceBenchmarks);
				this._enableLoadTimes = Dot.Bool("loadtimes", hashtable, this._enableLoadTimes);
				this._enableProcesses = Dot.Bool("processes", hashtable, this._enableProcesses);
				this._benchmarkDayDelay = Dot.Integer("daydelay", hashtable, this._benchmarkDayDelay);
				this._benchmarkHooks = Dot.StringList("hooks", hashtable, this._benchmarkHooks);
			}
			this.PerformanceBenchmark("login");
			if (this._enableProcesses)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.AndroidBenchmark");
				if (androidJavaClass != null)
				{
					Hashtable hashtable2 = new Hashtable();
					try
					{
						string json = androidJavaClass.CallStatic<string>("GetPath", new object[0]);
						hashtable2["processes"] = (JSON.Parse(json) as Hashtable);
					}
					catch (Exception message)
					{
						Debug.LogError(message, new object[0]);
					}
					this._api.ReportProcesses(hashtable2, null);
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x00087DDC File Offset: 0x00085FDC
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x00087DE0 File Offset: 0x00085FE0
		public static Hashtable GetDeviceBenchmarks()
		{
			Stopwatch stopwatch = new Stopwatch();
			Hashtable hashtable = new Hashtable();
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.AndroidBenchmark");
			if (androidJavaClass != null)
			{
				try
				{
					string json = androidJavaClass.CallStatic<string>("GetDeviceInfo", new object[0]);
					hashtable = (JSON.Parse(json) as Hashtable);
					if (hashtable.ContainsKey("gles_version"))
					{
						int num = int.Parse(hashtable["gles_version"].ToString());
						int num2 = num >> 16;
						int num3 = num & 65535;
						hashtable["gles_version"] = num2.ToString() + "." + num3.ToString();
					}
				}
				catch (Exception message)
				{
					Debug.LogError(message, new object[0]);
				}
			}
			hashtable["u_device_model"] = SystemInfo.deviceModel;
			hashtable["u_device_name"] = SystemInfo.deviceName;
			hashtable["u_device_type"] = SystemInfo.deviceType;
			hashtable["u_graphics_device_id"] = SystemInfo.graphicsDeviceID;
			hashtable["u_graphics_device_name"] = SystemInfo.graphicsDeviceName;
			hashtable["u_graphics_device_vendor"] = SystemInfo.graphicsDeviceVendor;
			hashtable["u_graphics_device_vendor_id"] = SystemInfo.graphicsDeviceVendorID;
			hashtable["u_graphics_device_version"] = SystemInfo.graphicsDeviceVersion;
			hashtable["u_graphics_memory_size"] = SystemInfo.graphicsMemorySize;
			hashtable["u_graphics_shader_level"] = SystemInfo.graphicsShaderLevel;
			hashtable["u_npot_support"] = SystemInfo.npotSupport.ToString();
			hashtable["u_operating_system"] = SystemInfo.operatingSystem;
			hashtable["u_processor_count"] = SystemInfo.processorCount;
			hashtable["u_processor_type"] = SystemInfo.processorType;
			hashtable["u_supported_render_target_count"] = SystemInfo.supportedRenderTargetCount;
			hashtable["u_supports_3d_textures"] = SystemInfo.supports3DTextures;
			hashtable["u_supports_accelerometer"] = SystemInfo.supportsAccelerometer;
			hashtable["u_supports_compute_shaders"] = SystemInfo.supportsComputeShaders;
			hashtable["u_supports_gyroscope"] = SystemInfo.supportsGyroscope;
			hashtable["u_supports_image_effects"] = SystemInfo.supportsImageEffects;
			hashtable["u_supports_location_service"] = SystemInfo.supportsLocationService;
			hashtable["u_supports_render_textures"] = SystemInfo.supportsRenderTextures;
			hashtable["u_supports_render_to_cubemap"] = SystemInfo.supportsRenderToCubemap;
			hashtable["u_supports_shadows"] = SystemInfo.supportsShadows;
			hashtable["u_supports_sparse_textures"] = SystemInfo.supportsSparseTextures;
			hashtable["u_supports_stencil"] = SystemInfo.supportsStencil;
			hashtable["u_supports_vibration"] = SystemInfo.supportsVibration;
			hashtable["u_system_memory_size"] = SystemInfo.systemMemorySize;
			stopwatch.Stop();
			hashtable["time"] = stopwatch.ElapsedMilliseconds;
			return hashtable;
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x00088104 File Offset: 0x00086304
		public void PerformanceBenchmark(string hook)
		{
			if (!this._enablePerformanceBenchmarks)
			{
				Debug.Log("Not running benchmarks: disabled", new object[0]);
				return;
			}
			if (PlayerPrefs.HasKey("benchmark"))
			{
				Debug.Log("Not running benchmarks: already run on this device", new object[0]);
				return;
			}
			if (!this._benchmarkHooks.Contains(hook))
			{
				Debug.Log("Not running benchmarks: inactive hook", new object[0]);
				return;
			}
			if (this._benchmarkDayDelay > 0 && Hub.Instance.LoginManager.LocalUser != null)
			{
				DateTime d = Time.FromPosixTime(Hub.Instance.LoginManager.LocalUser.CohortDate);
				DateTime d2 = Time.FromPosixTime(Time.Now);
				int num = (int)Math.Floor((d2 - d).TotalDays);
				if (num < this._benchmarkDayDelay)
				{
					Debug.Log("Not running benchmarks: haven't been a user for long enough", new object[0]);
					return;
				}
			}
			Coroutines.Run(this.RunPerformanceBenchmarks());
			PlayerPrefs.SetInt("benchmark", Time.Now);
			PlayerPrefs.Save();
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x00088208 File Offset: 0x00086408
		private IEnumerator RunPerformanceBenchmarks()
		{
			List<BenchmarkManager.Benchmark> benchmarks = new List<BenchmarkManager.Benchmark>
			{
				new BenchmarkManager.BenchmarkWrite(),
				new BenchmarkManager.BenchmarkRead(),
				new BenchmarkManager.BenchmarkIntegerMath(),
				new BenchmarkManager.BenchmarkFPMath(),
				new BenchmarkManager.BenchmarkMemCopy()
			};
			Hashtable data = new Hashtable();
			data["u_device_model"] = SystemInfo.deviceModel;
			Hashtable benchmarkData = new Hashtable();
			foreach (BenchmarkManager.Benchmark benchmark in benchmarks)
			{
				GC.Collect();
				string benchmarkName = benchmark.GetType().Name.Replace("Benchmark", string.Empty).ToLower();
				long benchmarkResult = benchmark.Execute();
				benchmarkData[benchmarkName] = benchmarkResult;
				Debug.Log(benchmarkName + " : " + benchmarkResult, new object[0]);
				yield return new WaitForEndOfFrame();
			}
			data["benchmark"] = benchmarkData;
			this._api.ReportPerformanceMetrics(data, null);
			yield break;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x00088224 File Offset: 0x00086424
		public void ReportLoadtime(Hashtable loadtime)
		{
			if (this._enableLoadTimes)
			{
				this._api.ReportLoadtimeMetrics(loadtime);
			}
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x00088240 File Offset: 0x00086440
		public static long GetElapsedMSSinceBoot()
		{
			return BenchmarkManager._stopwatch.ElapsedMilliseconds;
		}

		// Token: 0x04001537 RID: 5431
		private BenchmarkAPI _api;

		// Token: 0x04001538 RID: 5432
		private static Stopwatch _stopwatch;

		// Token: 0x04001539 RID: 5433
		public static BenchmarkManager.LoadTimer GlobalLoadTimer;

		// Token: 0x0400153A RID: 5434
		private bool _enablePerformanceBenchmarks = true;

		// Token: 0x0400153B RID: 5435
		private bool _enableLoadTimes = true;

		// Token: 0x0400153C RID: 5436
		private bool _enableProcesses;

		// Token: 0x0400153D RID: 5437
		private int _benchmarkDayDelay;

		// Token: 0x0400153E RID: 5438
		private List<string> _benchmarkHooks = new List<string>
		{
			"settings"
		};

		// Token: 0x0400153F RID: 5439
		private static int sMaxBufferSize = 1048576;

		// Token: 0x04001540 RID: 5440
		private static int sNumReadWriteFiles = 10;

		// Token: 0x04001541 RID: 5441
		private static string sReadWriteFolder = DriveInfo.persistentDataPath + Path.DirectorySeparatorChar;

		// Token: 0x02000503 RID: 1283
		public class LoadTimer
		{
			// Token: 0x0600216D RID: 8557 RVA: 0x0008824C File Offset: 0x0008644C
			public LoadTimer(string name, bool start = true)
			{
				this._stopwatch = new Stopwatch();
				this.Reset(name, start);
			}

			// Token: 0x0600216E RID: 8558 RVA: 0x00088268 File Offset: 0x00086468
			public void Start()
			{
				this._stopwatch.Start();
			}

			// Token: 0x0600216F RID: 8559 RVA: 0x00088278 File Offset: 0x00086478
			public void Pause(bool pause)
			{
				if (pause && this._stopwatch.IsRunning)
				{
					this._stopwatch.Stop();
				}
				else if (!pause && !this._stopwatch.IsRunning)
				{
					this._stopwatch.Start();
				}
			}

			// Token: 0x06002170 RID: 8560 RVA: 0x000882CC File Offset: 0x000864CC
			public void Reset(string name, bool start = true)
			{
				this._stopwatch.Reset();
				this._name = name;
				this._startTime = BenchmarkManager.GetElapsedMSSinceBoot();
				this._events = new List<Dictionary<string, object>>();
				if (start)
				{
					this.Start();
				}
			}

			// Token: 0x06002171 RID: 8561 RVA: 0x00088310 File Offset: 0x00086510
			public void AddLabel(string name, string metadata = "")
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["n"] = name;
				dictionary["t"] = this._stopwatch.ElapsedMilliseconds;
				if (metadata != string.Empty)
				{
					dictionary["m"] = metadata;
				}
				this._events.Add(dictionary);
			}

			// Token: 0x06002172 RID: 8562 RVA: 0x00088374 File Offset: 0x00086574
			public void End()
			{
				if (!this._stopwatch.IsRunning)
				{
					return;
				}
				this._stopwatch.Stop();
				Hashtable hashtable = new Hashtable();
				hashtable.Add("name", this._name);
				hashtable.Add("start", this._startTime);
				hashtable.Add("time", this._stopwatch.ElapsedMilliseconds);
				hashtable.Add("freq", Stopwatch.Frequency);
				hashtable.Add("highres", Stopwatch.IsHighResolution);
				hashtable.Add("u_device_model", SystemInfo.deviceModel);
				hashtable.Add("events", this._events);
				Hub.Instance.BenchmarkManager.ReportLoadtime(hashtable);
			}

			// Token: 0x04001542 RID: 5442
			private string _name;

			// Token: 0x04001543 RID: 5443
			private List<Dictionary<string, object>> _events;

			// Token: 0x04001544 RID: 5444
			private Stopwatch _stopwatch;

			// Token: 0x04001545 RID: 5445
			private long _startTime;
		}

		// Token: 0x02000504 RID: 1284
		private abstract class Benchmark
		{
			// Token: 0x06002173 RID: 8563 RVA: 0x00088440 File Offset: 0x00086640
			public Benchmark()
			{
				BenchmarkManager.Benchmark.stopwatch = new Stopwatch();
			}

			// Token: 0x06002174 RID: 8564 RVA: 0x00088454 File Offset: 0x00086654
			public void StartTiming()
			{
				BenchmarkManager.Benchmark.stopwatch.Reset();
				BenchmarkManager.Benchmark.stopwatch.Start();
			}

			// Token: 0x06002175 RID: 8565 RVA: 0x0008846C File Offset: 0x0008666C
			public long StopTiming()
			{
				BenchmarkManager.Benchmark.stopwatch.Stop();
				long elapsedMilliseconds = BenchmarkManager.Benchmark.stopwatch.ElapsedMilliseconds;
				BenchmarkManager.Benchmark.stopwatch.Reset();
				return elapsedMilliseconds;
			}

			// Token: 0x06002176 RID: 8566
			public abstract long Execute();

			// Token: 0x04001546 RID: 5446
			private static Stopwatch stopwatch;
		}

		// Token: 0x02000505 RID: 1285
		private class BenchmarkWrite : BenchmarkManager.Benchmark
		{
			// Token: 0x06002178 RID: 8568 RVA: 0x000884A4 File Offset: 0x000866A4
			public override long Execute()
			{
				byte[] array = new byte[BenchmarkManager.sMaxBufferSize];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (byte)UnityEngine.Random.Range(0, 255);
				}
				long result = 0L;
				try
				{
					base.StartTiming();
					for (int j = 0; j < BenchmarkManager.sNumReadWriteFiles; j++)
					{
						File.WriteAllBytes(BenchmarkManager.sReadWriteFolder + j.ToString() + ".file", array);
					}
					result = base.StopTiming();
				}
				catch
				{
					return -1L;
				}
				return result;
			}
		}

		// Token: 0x02000506 RID: 1286
		private class BenchmarkRead : BenchmarkManager.Benchmark
		{
			// Token: 0x0600217A RID: 8570 RVA: 0x00088560 File Offset: 0x00086760
			public override long Execute()
			{
				long result = 0L;
				int num = 0;
				try
				{
					base.StartTiming();
					for (int i = 0; i < BenchmarkManager.sNumReadWriteFiles; i++)
					{
						byte[] array = File.ReadAllBytes(BenchmarkManager.sReadWriteFolder + i.ToString() + ".file");
						if (array != null && array.Length > 0)
						{
							num += (int)array[0];
						}
					}
					result = base.StopTiming();
				}
				catch
				{
					return -1L;
				}
				Debug.Log("total: " + num, new object[0]);
				for (int j = 0; j < BenchmarkManager.sNumReadWriteFiles; j++)
				{
					File.Delete(BenchmarkManager.sReadWriteFolder + j.ToString() + ".file");
				}
				return result;
			}
		}

		// Token: 0x02000507 RID: 1287
		private class BenchmarkIntegerMath : BenchmarkManager.Benchmark
		{
			// Token: 0x0600217C RID: 8572 RVA: 0x00088654 File Offset: 0x00086854
			public override long Execute()
			{
				int num = 20;
				int num2 = BenchmarkManager.sMaxBufferSize / 4;
				int[] array = new int[num2];
				for (int i = 0; i < num2; i++)
				{
					array[i] = UnityEngine.Random.Range(-10, 10);
				}
				int num3 = 0;
				base.StartTiming();
				for (int j = 0; j < num; j++)
				{
					for (int k = j; k < num2; k++)
					{
						num3 += array[k];
					}
					for (int l = num2 - 1 - j; l >= 0; l--)
					{
						num3 -= array[l];
					}
				}
				long result = base.StopTiming();
				Debug.Log(num3.ToString(), new object[0]);
				return result;
			}
		}

		// Token: 0x02000508 RID: 1288
		private class BenchmarkFPMath : BenchmarkManager.Benchmark
		{
			// Token: 0x0600217E RID: 8574 RVA: 0x00088718 File Offset: 0x00086918
			public override long Execute()
			{
				int num = 20;
				int num2 = BenchmarkManager.sMaxBufferSize / 4;
				float[] array = new float[num2];
				for (int i = 0; i < num2; i++)
				{
					array[i] = UnityEngine.Random.Range(-10f, 10f);
				}
				float num3 = 0f;
				base.StartTiming();
				for (int j = 0; j < num; j++)
				{
					for (int k = j; k < num2; k++)
					{
						num3 += array[k];
					}
					for (int l = num2 - 1 - j; l >= 0; l--)
					{
						num3 -= array[l];
					}
				}
				long result = base.StopTiming();
				Debug.Log(num3.ToString(), new object[0]);
				return result;
			}
		}

		// Token: 0x02000509 RID: 1289
		private class BenchmarkMemCopy : BenchmarkManager.Benchmark
		{
			// Token: 0x06002180 RID: 8576 RVA: 0x000887E8 File Offset: 0x000869E8
			public override long Execute()
			{
				int num = BenchmarkManager.sMaxBufferSize / 2;
				byte[] array = new byte[num];
				byte[] array2 = new byte[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = (byte)UnityEngine.Random.Range(0, 255);
				}
				base.StartTiming();
				for (int j = 0; j < 100; j++)
				{
					bool flag = j % 2 == 0;
					Buffer.BlockCopy((!flag) ? array2 : array, j, (!flag) ? array : array2, 0, num - j);
				}
				long result = base.StopTiming();
				Debug.Log(array2[0].ToString(), new object[0]);
				return result;
			}
		}

		// Token: 0x0200050A RID: 1290
		private class BenchmarkRendering : BenchmarkManager.Benchmark
		{
			// Token: 0x06002182 RID: 8578 RVA: 0x000888A8 File Offset: 0x00086AA8
			public override long Execute()
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
				MeshFilter component = gameObject.GetComponent<MeshFilter>();
				Mesh sharedMesh = component.sharedMesh;
				base.StartTiming();
				for (int i = 0; i < 100; i++)
				{
					Graphics.DrawMeshNow(sharedMesh, Matrix4x4.zero);
				}
				long result = base.StopTiming();
				UnityEngine.Object.Destroy(gameObject);
				return result;
			}
		}
	}
}
