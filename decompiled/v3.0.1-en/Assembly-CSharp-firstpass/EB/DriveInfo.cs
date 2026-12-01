using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000356 RID: 854
	public static class DriveInfo
	{
		// Token: 0x060014F9 RID: 5369 RVA: 0x000562D4 File Offset: 0x000544D4
		public static decimal GetAvailableSpaceInBytes(string PathOnDrive)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.os.StatFs", new object[]
			{
				PathOnDrive
			});
			long num = (long)androidJavaObject.Call<int>("getAvailableBlocks", new object[0]);
			long num2 = (long)androidJavaObject.Call<int>("getBlockSize", new object[0]);
			return num * num2;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x00056324 File Offset: 0x00054524
		public static void ResetDataPaths()
		{
			DriveInfo._persistentPath = null;
			DriveInfo._temporaryCachePath = null;
			DriveInfo._publicTemporaryCachePath = null;
			DriveInfo._publicPersistentDataPath = null;
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x00056340 File Offset: 0x00054540
		public static string persistentDataPath
		{
			get
			{
				if (string.IsNullOrEmpty(DriveInfo._persistentPath))
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
						{
							try
							{
								DriveInfo._persistentPath = @static.Call<AndroidJavaObject>("getFilesDir", new object[0]).Call<string>("getCanonicalPath", new object[0]);
							}
							catch
							{
							}
						}
					}
				}
				if (string.IsNullOrEmpty(DriveInfo._persistentPath))
				{
					Debug.LogWarning("Failed to native getFilesDir", new object[0]);
					return Application.persistentDataPath;
				}
				return DriveInfo._persistentPath;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x00056440 File Offset: 0x00054640
		public static string publicPersistentDataPath
		{
			get
			{
				if (string.IsNullOrEmpty(DriveInfo._publicPersistentDataPath))
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
						{
							try
							{
								DriveInfo._publicPersistentDataPath = @static.Call<AndroidJavaObject>("getExternalFilesDir", null).Call<string>("getCanonicalPath", new object[0]);
							}
							catch
							{
							}
						}
					}
				}
				if (string.IsNullOrEmpty(DriveInfo._publicPersistentDataPath))
				{
					Debug.LogWarning("Failed to native getExternalFilesDir", new object[0]);
					return Application.persistentDataPath;
				}
				return DriveInfo._publicPersistentDataPath;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x0005653C File Offset: 0x0005473C
		public static string publicTemporaryCachePath
		{
			get
			{
				if (string.IsNullOrEmpty(DriveInfo._publicTemporaryCachePath))
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
						{
							try
							{
								DriveInfo._publicTemporaryCachePath = @static.Call<AndroidJavaObject>("getExternalCacheDir", new object[0]).Call<string>("getCanonicalPath", new object[0]);
							}
							catch
							{
							}
						}
					}
				}
				if (string.IsNullOrEmpty(DriveInfo._publicTemporaryCachePath))
				{
					Debug.LogWarning("Failed to native get externalCacheDir", new object[0]);
					return Application.temporaryCachePath;
				}
				return DriveInfo._publicTemporaryCachePath;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0005663C File Offset: 0x0005483C
		public static string temporaryCachePath
		{
			get
			{
				if (string.IsNullOrEmpty(DriveInfo._temporaryCachePath))
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
						{
							try
							{
								DriveInfo._temporaryCachePath = @static.Call<AndroidJavaObject>("getCacheDir", new object[0]).Call<string>("getCanonicalPath", new object[0]);
							}
							catch
							{
							}
						}
					}
				}
				if (string.IsNullOrEmpty(DriveInfo._temporaryCachePath))
				{
					Debug.LogWarning("Failed to native get tempCacheDir", new object[0]);
					return Application.temporaryCachePath;
				}
				return DriveInfo._temporaryCachePath;
			}
		}

		// Token: 0x04000DA4 RID: 3492
		private static string _persistentPath;

		// Token: 0x04000DA5 RID: 3493
		private static string _publicPersistentDataPath;

		// Token: 0x04000DA6 RID: 3494
		private static string _publicTemporaryCachePath;

		// Token: 0x04000DA7 RID: 3495
		private static string _temporaryCachePath;
	}
}
