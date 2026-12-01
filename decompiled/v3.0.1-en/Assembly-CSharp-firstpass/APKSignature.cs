using System;
using System.Collections;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

// Token: 0x0200003B RID: 59
public class APKSignature
{
	// Token: 0x1700005A RID: 90
	// (get) Token: 0x0600021C RID: 540 RVA: 0x00008BDC File Offset: 0x00006DDC
	public static bool IsValid
	{
		get
		{
			if (APKSignature.DetectAndroidJNI == null)
			{
				APKSignature.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return APKSignature.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x0600021D RID: 541
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start(string jarPath);

	// Token: 0x0600021E RID: 542
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start_Salt(string jarPath, string salt);

	// Token: 0x0600021F RID: 543
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Step(int maxBytesToRead, int maxFilesToExamine, int stepsBeforeLog);

	// Token: 0x06000220 RID: 544
	[DllImport("apkprotect")]
	private static extern string APK_Check_Complete(int v);

	// Token: 0x06000221 RID: 545
	[DllImport("apkprotect")]
	private static extern string APK_GetLibraries();

	// Token: 0x06000222 RID: 546 RVA: 0x00008C0C File Offset: 0x00006E0C
	public static IEnumerator SyncGenerateSHA1SignatureFromAPK(string jarPath, EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start(jarPath);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete(1);
		}
		callback(signature);
		yield break;
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00008C3C File Offset: 0x00006E3C
	public static IEnumerator SyncGenerateHMACSignatureFromAPK(string jarPath, string salt, EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start_Salt(jarPath, salt);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete(1);
		}
		callback(signature);
		yield break;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00008C7C File Offset: 0x00006E7C
	public static string GetNativeLibrarySignature()
	{
		return APKSignature.APK_GetLibraries();
	}

	// Token: 0x040000B0 RID: 176
	private static AndroidJavaClass DetectAndroidJNI;
}
