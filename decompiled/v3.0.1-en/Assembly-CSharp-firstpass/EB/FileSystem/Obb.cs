using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace EB.FileSystem
{
	// Token: 0x0200037A RID: 890
	public static class Obb
	{
		// Token: 0x060015DB RID: 5595 RVA: 0x0005BB10 File Offset: 0x00059D10
		public static Coroutine Mount(string publicKey, long sizeInBytes, long extractSizeInBytes, Action<Error> cb)
		{
			return Coroutines.Run(Obb._Mount(publicKey, sizeInBytes, extractSizeInBytes, cb));
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0005BB20 File Offset: 0x00059D20
		private static IEnumerator _Mount(string publicKey, long sizeInBytes, long extractSizeInBytes, Action<Error> cb)
		{
			if (Application.isEditor)
			{
				cb(Error.None);
				yield break;
			}
			Obb._environment = new AndroidJavaClass("android.os.Environment");
			using (AndroidJavaClass service = new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderService"))
			{
				service.SetStatic<string>("BASE64_PUBLIC_KEY", publicKey);
				service.SetStatic<byte[]>("SALT", new byte[]
				{
					1,
					43,
					244,
					byte.MaxValue,
					54,
					98,
					156,
					244,
					43,
					2,
					248,
					252,
					9,
					5,
					150,
					148,
					223,
					45,
					byte.MaxValue,
					84
				});
			}
			string expPath = Obb.GetExpansionFilePath();
			if (string.IsNullOrEmpty(expPath))
			{
				cb(Error.PathFailed);
				yield break;
			}
			string mainPath = Obb.GetMainOBBPath(expPath);
			decimal freeSpace = DriveInfo.GetAvailableSpaceInBytes(expPath);
			if (string.IsNullOrEmpty(mainPath))
			{
				if (!(freeSpace > sizeInBytes + extractSizeInBytes))
				{
					Debug.LogError(string.Concat(new object[]
					{
						"ObbManager > Not Enough disk space: ",
						expPath,
						", size: ",
						freeSpace,
						"/",
						sizeInBytes
					}), new object[0]);
					cb(Error.NoSpace);
					yield break;
				}
				Debug.Log(string.Concat(new object[]
				{
					"Obb > disk space availability: ",
					expPath,
					", size: ",
					freeSpace,
					"/",
					sizeInBytes
				}), new object[0]);
				Obb.FetchOBB();
				yield return new WaitForSeconds(1f);
			}
			mainPath = Obb.GetMainOBBPath(expPath);
			if (string.IsNullOrEmpty(mainPath))
			{
				cb(Error.DataDownloadFailed);
				yield break;
			}
			Debug.Log("ObbDriver: Obb Located at {0}", new object[]
			{
				mainPath
			});
			Manager.Instance.GetDriver<ZipDriver>().AddSearchPath(mainPath, string.Empty, SearchOrder.First);
			cb(Error.None);
			yield break;
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x0005BB6C File Offset: 0x00059D6C
		private static void populateOBBData()
		{
			if (Obb.obb_version != 0)
			{
				return;
			}
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				Obb.obb_package = @static.Call<string>("getPackageName", new object[0]);
				AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]).Call<AndroidJavaObject>("getPackageInfo", new object[]
				{
					Obb.obb_package,
					0
				});
				Obb.obb_version = androidJavaObject.Get<int>("versionCode");
			}
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x0005BC24 File Offset: 0x00059E24
		private static string GetExpansionFilePath()
		{
			Obb.populateOBBData();
			if (Obb._environment.CallStatic<string>("getExternalStorageState", new object[0]) != "mounted")
			{
				return null;
			}
			string result;
			using (AndroidJavaObject androidJavaObject = Obb._environment.CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]))
			{
				string arg = androidJavaObject.Call<string>("getPath", new object[0]);
				result = string.Format("{0}/{1}/{2}", arg, "Android/obb", Obb.obb_package);
			}
			return result;
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x0005BCD0 File Offset: 0x00059ED0
		private static string GetMainOBBPath(string expansionFilePath)
		{
			Obb.populateOBBData();
			if (expansionFilePath == null)
			{
				return null;
			}
			string text = string.Format("{0}/main.{1}.{2}.obb", expansionFilePath, Obb.obb_version, Obb.obb_package);
			Debug.Log("GooglePlayDownloader: Looking for file: " + text, new object[0]);
			if (!File.Exists(text))
			{
				return null;
			}
			return text;
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0005BD2C File Offset: 0x00059F2C
		private static string GetPatchOBBPath(string expansionFilePath)
		{
			Obb.populateOBBData();
			if (expansionFilePath == null)
			{
				return null;
			}
			string text = string.Format("{0}/patch.{1}.{2}.obb", expansionFilePath, Obb.obb_version, Obb.obb_package);
			if (!File.Exists(text))
			{
				return null;
			}
			return text;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x0005BD70 File Offset: 0x00059F70
		private static void FetchOBB()
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", new object[]
				{
					@static,
					new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderActivity")
				});
				int num = 65536;
				androidJavaObject.Call<AndroidJavaObject>("addFlags", new object[]
				{
					num
				});
				androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[]
				{
					"unityplayer.Activity",
					@static.Call<AndroidJavaObject>("getClass", new object[0]).Call<string>("getName", new object[0])
				});
				@static.Call("startActivity", new object[]
				{
					androidJavaObject
				});
				if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
				{
					Debug.LogError("Exception occurred while attempting to start DownloaderActivity - is the AndroidManifest.xml incorrect?", new object[0]);
					AndroidJNI.ExceptionDescribe();
					AndroidJNI.ExceptionClear();
				}
			}
		}

		// Token: 0x04000E6E RID: 3694
		private const string Environment_MEDIA_MOUNTED = "mounted";

		// Token: 0x04000E6F RID: 3695
		private static AndroidJavaClass _environment;

		// Token: 0x04000E70 RID: 3696
		private static string obb_package;

		// Token: 0x04000E71 RID: 3697
		private static int obb_version;
	}
}
