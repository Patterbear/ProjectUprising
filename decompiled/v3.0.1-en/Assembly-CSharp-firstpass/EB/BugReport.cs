using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace EB
{
	// Token: 0x0200033D RID: 829
	public static class BugReport
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06001412 RID: 5138 RVA: 0x00052DA4 File Offset: 0x00050FA4
		// (remove) Token: 0x06001413 RID: 5139 RVA: 0x00052DBC File Offset: 0x00050FBC
		public static event Action OnBugReport;

		// Token: 0x06001414 RID: 5140
		[DllImport("android-signal")]
		private static extern bool APK_Check_Start(string jarPath);

		// Token: 0x06001415 RID: 5141
		[DllImport("android-signal")]
		private static extern string APK_Check_Complete(int v);

		// Token: 0x06001416 RID: 5142
		[DllImport("android-signal")]
		private static extern string _BR_BugReport(string host, string project);

		// Token: 0x06001417 RID: 5143
		[DllImport("android-signal")]
		private static extern void _BR_ForceHardCrash(int crashType);

		// Token: 0x06001418 RID: 5144
		[DllImport("android-signal")]
		private static extern void _BR_RegisterRecommendedSignalHandlers();

		// Token: 0x06001419 RID: 5145
		[DllImport("android-signal")]
		private static extern void _BR_RegisterRecommendedSimpleSignalHandlers();

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x00052DD4 File Offset: 0x00050FD4
		public static bool DidCrash
		{
			get
			{
				return BugReport._sent;
			}
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00052DDC File Offset: 0x00050FDC
		public static void Init(string url)
		{
			BugReport._url = url;
			Application.logMessageReceived += BugReport.LogCallback;
			if (Debug.isDebugBuild)
			{
				AppDomain.CurrentDomain.UnhandledException += BugReport.CurrentDomain_UnhandledException;
			}
			BugReport.AddData("os", SystemInfo.operatingSystem);
			BugReport.AddData("sl", SystemInfo.graphicsShaderLevel);
			BugReport.AddData("graphics", SystemInfo.graphicsDeviceName);
			BugReport.AddData("unity", Application.unityVersion);
			BugReport.AddData("version", Version.GetVersion());
			BugReport.AddData("changelist", Version.GetChangeList());
			BugReport.AddData("locale", Version.GetLocale());
			BugReport.AddData("device", SystemInfo.deviceModel);
			BugReport.AddData("processor", SystemInfo.processorType);
			BugReport.InitNativeCrashReporting();
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00052EB8 File Offset: 0x000510B8
		private static void ClearPreviousSessionErrorData()
		{
			BugReport._data.Remove("condition");
			BugReport._data.Remove("type");
			BugReport._data.Remove("stack");
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x00052EE8 File Offset: 0x000510E8
		private static IEnumerator SendPreviousCrash()
		{
			yield return Coroutines.Run(BugReport.SendBugReport(true, false));
			BugReport.ClearPreviousSessionErrorData();
			yield break;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x00052EFC File Offset: 0x000510FC
		private static void parseCrashJson(object crashLogObj, string crashLog)
		{
			string text = Dot.String("type", crashLogObj, null);
			if (text == null)
			{
				BugReport.AddData("condition", crashLog);
				BugReport.AddData("type", "crashes");
			}
			else
			{
				BugReport.AddData("type", text);
				string text2 = Dot.String("name", crashLogObj, null);
				if (text2 != null)
				{
					BugReport.AddData("condition", text2);
				}
				List<string> list = Dot.StringList("callstack", crashLogObj, null);
				if (list == null)
				{
					string text3 = Dot.String("callstack", crashLogObj, null);
					if (text3 != null)
					{
						BugReport.AddData("stack", text3);
					}
				}
				else
				{
					string text4 = string.Empty;
					foreach (string str in list)
					{
						text4 = text4 + str + Environment.NewLine;
					}
					BugReport.AddData("stack", text4);
				}
			}
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00053010 File Offset: 0x00051210
		private static void SendCrashReportFromPreviousSession()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.explodingbarrel.android.CustomExceptionHandler");
			BugReport._customExceptionHandlerObj = androidJavaObject.CallStatic<AndroidJavaObject>("getInstance", null);
			string project = Application.persistentDataPath;
			if (BugReport._customExceptionHandlerObj == null)
			{
				Debug.Log("could not get CustomExceptionHandler singleton", new object[0]);
			}
			else
			{
				string text = BugReport._customExceptionHandlerObj.Call<string>("getLastCrash", new object[0]);
				if (!string.IsNullOrEmpty(text))
				{
					object obj = null;
					try
					{
						obj = JSON.Parse(text);
					}
					catch
					{
					}
					BugReport.AddData("type", "crashes");
					if (obj != null)
					{
						BugReport.parseCrashJson(obj, text);
					}
					else
					{
						BugReport.AddData("condition", text);
					}
					if (BugReport._data.ContainsKey("uid"))
					{
						Coroutines.Run(BugReport.SendPreviousCrash());
					}
					else
					{
						BugReport._sendPreviousSessionCrashLog = true;
					}
				}
				project = BugReport._customExceptionHandlerObj.Call<string>("getDataDirectory", new object[0]);
			}
			string text2 = BugReport._BR_BugReport(BugReport._url, project);
			if (!string.IsNullOrEmpty(text2))
			{
				object obj2 = null;
				try
				{
					obj2 = JSON.Parse(text2);
				}
				catch
				{
				}
				if (obj2 != null)
				{
					BugReport.parseCrashJson(obj2, text2);
				}
				else
				{
					BugReport.AddData("condition", text2);
					BugReport.AddData("type", "crashes");
				}
				if (BugReport._data.ContainsKey("uid"))
				{
					Coroutines.Run(BugReport.SendPreviousCrash());
				}
				else
				{
					BugReport._sendPreviousSessionCrashLog = true;
				}
			}
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x000531C0 File Offset: 0x000513C0
		public static void InitNativeCrashReporting()
		{
			BugReport.SendCrashReportFromPreviousSession();
			BugReport.RegisterRecommendedSignalHandlers();
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x000531CC File Offset: 0x000513CC
		public static void AddData(string key, object value)
		{
			BugReport._data[key] = value;
			if (key == "uid" && BugReport._sendPreviousSessionCrashLog)
			{
				BugReport._sendPreviousSessionCrashLog = false;
				Coroutines.Run(BugReport.SendPreviousCrash());
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00053208 File Offset: 0x00051408
		private static IEnumerator SendBugReport(bool forced = false, bool sendScreenshot = true)
		{
			yield return 1;
			Debug.Log("[BugReport] Sending Bug Report: " + BugReport._url);
			Debug.Dump(BugReport._data);
			if (sendScreenshot)
			{
				yield return new WaitForEndOfFrame();
				BugReport.TakeScreenShot();
			}
			try
			{
				if (BugReport.OnBugReport != null)
				{
					BugReport.OnBugReport();
				}
			}
			catch
			{
			}
			if (Application.isEditor && !forced)
			{
				yield break;
			}
			string json = JSON.Stringify(BugReport._data);
			byte[] bytes = Encoding.GetBytes(json);
			Dictionary<string, string> headers = new Dictionary<string, string>();
			headers["Content-Type"] = "application/json";
			Debug.Log("[BugReport] Sending #1... ");
			WWW www = new WWW(BugReport._url, bytes, headers);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.LogError("Error sending bug report attempt #1: " + www.error);
				BugReport._url = BugReport._url.Replace("https:", "http:");
				Debug.Log("[BugReport] Sending #2... ");
				www = new WWW(BugReport._url, bytes, headers);
				yield return www;
				if (!string.IsNullOrEmpty(www.error))
				{
					Debug.LogError("Error sending bug report attempt #2: " + www.error);
				}
				Debug.Log("#2: www.error: " + www.error + " www.text: " + www.text, new object[0]);
				int indexOfPortColon = BugReport._url.IndexOf(":", 6);
				if (indexOfPortColon > 0)
				{
					int indexOfFirstForwardSlash = BugReport._url.IndexOf("/", indexOfPortColon);
					if (indexOfFirstForwardSlash > 0)
					{
						string url = BugReport._url.Substring(0, indexOfPortColon);
						url += BugReport._url.Substring(indexOfFirstForwardSlash);
						BugReport._url = url;
						Debug.Log("[BugReport] Sending #3: " + BugReport._url);
						www = new WWW(BugReport._url, bytes, headers);
						yield return www;
						Debug.Log("#3: www.error: " + www.error + " www.text: " + www.text, new object[0]);
						if (!string.IsNullOrEmpty(www.error))
						{
							Debug.LogError("Error sending bug report attempt #3: " + www.error);
						}
					}
				}
			}
			if (string.IsNullOrEmpty(www.error))
			{
				Debug.Log("[BugReport] Sended... " + BugReport._url + " = " + json, new object[0]);
			}
			www.Dispose();
			yield break;
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00053238 File Offset: 0x00051438
		private static void TakeScreenShot()
		{
			try
			{
				if (Camera.main != null)
				{
					Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, false);
					texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
					texture2D.Apply();
					float scale = 360f / (float)Screen.width;
					JPGEncoder jpgencoder = new JPGEncoder(texture2D, 25f, scale);
					byte[] bytes = jpgencoder.GetBytes();
					UnityEngine.Object.Destroy(texture2D);
					BugReport.AddData("screen", Encoding.ToBase64String(bytes));
				}
			}
			catch (Exception arg)
			{
				Debug.LogWarning("Failed to create screenshot " + arg);
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00053300 File Offset: 0x00051500
		public static void SendLogToSparx(string reason = null)
		{
			BugReport.AddData("type", "crashes");
			string text = "ForcedLogSent";
			if (!string.IsNullOrEmpty(reason))
			{
				text = text + ": " + reason;
			}
			else
			{
				string text2 = Environment.UserName;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = text + ": " + text2;
				}
			}
			BugReport.AddData("condition", text);
			Coroutines.Run(BugReport.SendBugReport(true, true));
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00053388 File Offset: 0x00051588
		public static void LogCallback(string condition, string stackTrace, LogType type)
		{
			if (BugReport._sent)
			{
				return;
			}
			if (type == LogType.Exception)
			{
				BugReport._sent = true;
				BugReport.AddData("type", "exception");
				BugReport.AddData("condition", condition);
				BugReport.AddData("stack", stackTrace);
				Coroutines.Run(BugReport.SendBugReport(false, true));
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x000533E0 File Offset: 0x000515E0
		private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			if (e != null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"CurrentDomain_UnhandledException: sender:",
					sender,
					" eventargs: ",
					e.ExceptionObject
				}), new object[0]);
			}
			else
			{
				Debug.LogError(string.Concat(new object[]
				{
					"CurrentDomain_UnhandledException: sender:",
					sender,
					" eventargs: ",
					e
				}), new object[0]);
			}
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0005345C File Offset: 0x0005165C
		public static void RegisterRecommendedSignalHandlers()
		{
			BugReport._BR_RegisterRecommendedSignalHandlers();
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00053464 File Offset: 0x00051664
		public static void RegisterAllBasicSignalHandlers(bool fullCallStack)
		{
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00053468 File Offset: 0x00051668
		public static bool RegisterUnsafeSignalHandler(string signalName)
		{
			return false;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0005346C File Offset: 0x0005166C
		public static bool RegisterUnsafeSimpleSignalHandler(string signalName)
		{
			return false;
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00053470 File Offset: 0x00051670
		public static bool RegisterThreadedSignalHandler(string signalName)
		{
			return false;
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00053474 File Offset: 0x00051674
		public static void ForceHardCrash()
		{
			BugReport._BR_ForceHardCrash(0);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0005347C File Offset: 0x0005167C
		public static void ForceHardCrash2()
		{
			BugReport._BR_ForceHardCrash(1);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00053484 File Offset: 0x00051684
		public static void ForceHardCrash3()
		{
			BugReport._BR_ForceHardCrash(2);
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0005348C File Offset: 0x0005168C
		private static IEnumerator throwException()
		{
			if (BugReport._customExceptionHandlerObj != null)
			{
				BugReport._customExceptionHandlerObj.Call("throwException", new object[0]);
			}
			yield break;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x000534A0 File Offset: 0x000516A0
		public static void ThrowUncaughtExceptionOnThread()
		{
			Thread thread = new Thread(delegate()
			{
				throw new Exception("did this work?");
			});
			thread.Start();
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000534D8 File Offset: 0x000516D8
		public static void ThrowUncaughtNativeExceptionOnNativeThread()
		{
			if (BugReport._customExceptionHandlerObj == null)
			{
				Debug.Log("_customExceptionHandlerObj is null", new object[0]);
			}
			BugReport._customExceptionHandlerObj.Call("throwExceptionOnThread", new object[0]);
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x0005350C File Offset: 0x0005170C
		public static void ThrowUncaughtNativeExceptionOnThread()
		{
			Thread thread = new Thread(delegate()
			{
				Debug.Log("On new thread - going to have Java throw exception", new object[0]);
				if (BugReport._customExceptionHandlerObj == null)
				{
					Debug.Log("_customExceptionHandlerObj is null", new object[0]);
				}
				BugReport._customExceptionHandlerObj.Call("throwException", new object[0]);
			});
			thread.Start();
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00053544 File Offset: 0x00051744
		public static void ThrowUncaughtExceptionInCoroutine()
		{
			Coroutines.Run(BugReport.throwException());
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00053554 File Offset: 0x00051754
		public static void RaiseSignal()
		{
			BugReport._BR_ForceHardCrash(4);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0005355C File Offset: 0x0005175C
		public static void OutOfMemoryTest()
		{
			BugReport._BR_ForceHardCrash(5);
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00053564 File Offset: 0x00051764
		public static void ThrowApplicationException()
		{
			throw new ApplicationException();
		}

		// Token: 0x04000D67 RID: 3431
		private static AndroidJavaObject _customExceptionHandlerObj = null;

		// Token: 0x04000D68 RID: 3432
		private static string _url;

		// Token: 0x04000D69 RID: 3433
		private static Hashtable _data = new Hashtable();

		// Token: 0x04000D6A RID: 3434
		private static bool _sent;

		// Token: 0x04000D6B RID: 3435
		private static bool _sendPreviousSessionCrashLog = false;

		// Token: 0x0200033E RID: 830
		private enum CrashType
		{
			// Token: 0x04000D70 RID: 3440
			OUT_OF_RANGE_ARRAY_ACCESS,
			// Token: 0x04000D71 RID: 3441
			INVALID_MEM_ACCESS_1,
			// Token: 0x04000D72 RID: 3442
			INVALID_MEM_ACCESS_2,
			// Token: 0x04000D73 RID: 3443
			NON_NULL_DELIMLITED_ARRAY_BAD_ACCESS,
			// Token: 0x04000D74 RID: 3444
			RAISE_SIGNAL,
			// Token: 0x04000D75 RID: 3445
			OUT_OF_MEMORY
		}
	}
}
