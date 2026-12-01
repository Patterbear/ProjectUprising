using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006C1 RID: 1729
	internal class OnStateResultProxy : AndroidJavaProxy
	{
		// Token: 0x06003007 RID: 12295 RVA: 0x000CB670 File Offset: 0x000C9870
		internal OnStateResultProxy(AndroidClient androidClient, OnStateLoadedListener listener) : base("com.google.android.gms.common.api.ResultCallback")
		{
			this.mListener = listener;
			this.mAndroidClient = androidClient;
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000CB68C File Offset: 0x000C988C
		private void OnStateConflict(int stateKey, string resolvedVersion, byte[] localData, byte[] serverData)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"OnStateResultProxy.onStateConflict called, stateKey=",
				stateKey,
				", resolvedVersion=",
				resolvedVersion
			}));
			this.debugLogData("localData", localData);
			this.debugLogData("serverData", serverData);
			if (this.mListener != null)
			{
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy.onStateConflict invoking conflict callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					byte[] resolvedData = this.mListener.OnStateConflict(stateKey, localData, serverData);
					this.mAndroidClient.ResolveState(stateKey, resolvedVersion, resolvedData, this.mListener);
				});
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.w("No conflict callback specified! Cannot resolve cloud save conflict.");
			}
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x000CB754 File Offset: 0x000C9954
		private void OnStateLoaded(int statusCode, int stateKey, byte[] localData)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"OnStateResultProxy.onStateLoaded called, status ",
				statusCode,
				", stateKey=",
				stateKey
			}));
			this.debugLogData("localData", localData);
			bool success = false;
			switch (statusCode)
			{
			case 0:
				GooglePlayGames.OurUtils.Logger.d("Status is OK, so success.");
				success = true;
				break;
			default:
				if (statusCode != 2002)
				{
					GooglePlayGames.OurUtils.Logger.e("Cloud load failed with status code " + statusCode);
					success = false;
					localData = null;
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.d("Status is KEY NOT FOUND, which is a success, but with no data.");
					success = true;
					localData = null;
				}
				break;
			case 3:
				GooglePlayGames.OurUtils.Logger.d("Status is STALE DATA, so considering as success.");
				success = true;
				break;
			case 4:
				GooglePlayGames.OurUtils.Logger.d("Status is NO DATA (no network?), so it's a failure.");
				success = false;
				localData = null;
				break;
			}
			if (this.mListener != null)
			{
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy.onStateLoaded invoking load callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnStateLoaded(success, stateKey, localData);
				});
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.w("No load callback specified!");
			}
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x000CB8BC File Offset: 0x000C9ABC
		private void debugLogData(string tag, byte[] data)
		{
			GooglePlayGames.OurUtils.Logger.d("   " + tag + ": " + GooglePlayGames.OurUtils.Logger.describe(data));
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000CB8DC File Offset: 0x000C9ADC
		public void onResult(AndroidJavaObject result)
		{
			GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy.onResult, result=" + result);
			int statusCode = JavaUtil.GetStatusCode(result);
			GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy: status code is " + statusCode);
			if (result == null)
			{
				GooglePlayGames.OurUtils.Logger.e("OnStateResultProxy: result is null.");
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("OnstateResultProxy: retrieving result objects...");
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getLoadedResult", new object[0]);
			AndroidJavaObject androidJavaObject2 = JavaUtil.CallNullSafeObjectMethod(result, "getConflictResult", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("Got result objects.");
			GooglePlayGames.OurUtils.Logger.d("loadedResult = " + androidJavaObject);
			GooglePlayGames.OurUtils.Logger.d("conflictResult = " + androidJavaObject2);
			if (androidJavaObject2 != null)
			{
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy: processing conflict.");
				int stateKey = androidJavaObject2.Call<int>("getStateKey", new object[0]);
				string resolvedVersion = androidJavaObject2.Call<string>("getResolvedVersion", new object[0]);
				byte[] localData = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject2, "getLocalData", new object[0]));
				byte[] serverData = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject2, "getServerData", new object[0]));
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy: conflict args parsed, calling.");
				this.OnStateConflict(stateKey, resolvedVersion, localData, serverData);
			}
			else if (androidJavaObject != null)
			{
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy: processing normal load.");
				int stateKey2 = androidJavaObject.Call<int>("getStateKey", new object[0]);
				byte[] localData2 = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject, "getLocalData", new object[0]));
				GooglePlayGames.OurUtils.Logger.d("OnStateResultProxy: loaded args parsed, calling.");
				this.OnStateLoaded(statusCode, stateKey2, localData2);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.e("OnStateResultProxy: both loadedResult and conflictResult are null!");
			}
		}

		// Token: 0x04001E9C RID: 7836
		private OnStateLoadedListener mListener;

		// Token: 0x04001E9D RID: 7837
		private AndroidClient mAndroidClient;
	}
}
