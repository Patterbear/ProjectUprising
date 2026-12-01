using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB
{
	// Token: 0x0200037C RID: 892
	public class Permissions : MonoBehaviour
	{
		// Token: 0x060015F0 RID: 5616 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
		public static bool IsDisallowedPermission(string permissionKey)
		{
			KeyValuePair<string, Permissions.RequestResult>[] array = Permissions.DisallowedPermissionsWithInfo(new string[]
			{
				permissionKey
			});
			return array != null && array.Length == 1;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x0005BFF0 File Offset: 0x0005A1F0
		[Obsolete("Use DisallowedPermissionsWithInfo()")]
		public static string[] DisallowedPermission(string permissionKey)
		{
			return Permissions.DisallowedPermissions(new string[]
			{
				permissionKey
			});
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0005C004 File Offset: 0x0005A204
		[Obsolete("Use DisallowedPermissionsWithInfo()")]
		public static string[] DisallowedPermissions(string[] permissionKeys)
		{
			return Permissions.Instance.DisallowedPermissionsInternal(permissionKeys);
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0005C014 File Offset: 0x0005A214
		private string[] DisallowedPermissionsInternal(string[] permissionKeys)
		{
			if (permissionKeys != null && permissionKeys.Length > 0)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(permissionKeys[0]);
				for (int i = 1; i < permissionKeys.Length; i++)
				{
					stringBuilder.Append("," + permissionKeys[i]);
				}
				string text = @static.Call<string>("checkPermissionsArray", new object[]
				{
					stringBuilder.ToString(),
					0
				});
				if (!string.IsNullOrEmpty(text))
				{
					return text.Split(new char[]
					{
						','
					});
				}
			}
			return new string[0];
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0005C0CC File Offset: 0x0005A2CC
		public static KeyValuePair<string, Permissions.RequestResult>[] DisallowedPermissionWithInfo(string permissionKey)
		{
			return Permissions.DisallowedPermissionsWithInfo(new string[]
			{
				permissionKey
			});
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0005C0E0 File Offset: 0x0005A2E0
		public static KeyValuePair<string, Permissions.RequestResult>[] DisallowedPermissionsWithInfo(string[] permissionKeys)
		{
			return Permissions.Instance.DisallowedPermissionsWithInfoInternal(permissionKeys);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0005C0F0 File Offset: 0x0005A2F0
		private KeyValuePair<string, Permissions.RequestResult>[] DisallowedPermissionsWithInfoInternal(string[] permissionKeys)
		{
			if (permissionKeys != null && permissionKeys.Length > 0)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(permissionKeys[0]);
				for (int i = 1; i < permissionKeys.Length; i++)
				{
					stringBuilder.Append("," + permissionKeys[i]);
				}
				int num = 1;
				string text = @static.Call<string>("checkPermissionsArray", new object[]
				{
					stringBuilder.ToString(),
					num
				});
				List<KeyValuePair<string, Permissions.RequestResult>> list = new List<KeyValuePair<string, Permissions.RequestResult>>();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						' '
					});
					for (int j = 0; j < array.Length; j++)
					{
						string[] array2 = array[j].Split(new char[]
						{
							','
						});
						if (array2.Length == 2)
						{
							list.Add(new KeyValuePair<string, Permissions.RequestResult>(array2[0], (Permissions.RequestResult)((int)Enum.Parse(typeof(Permissions.RequestResult), array2[1]))));
						}
					}
				}
				return list.ToArray();
			}
			return new KeyValuePair<string, Permissions.RequestResult>[0];
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0005C21C File Offset: 0x0005A41C
		public static void RequestPermission(string permissionKey, Permissions.OnPermissionResult fnCallback, int requestCode)
		{
			Permissions.RequestPermissions(new string[]
			{
				permissionKey
			}, fnCallback, requestCode);
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x0005C230 File Offset: 0x0005A430
		public static void RequestPermissions(string[] permissionKeys, Permissions.OnPermissionResult fnCallback, int requestCode)
		{
			Permissions.Instance.RequestPermissionsInternal(permissionKeys, fnCallback, requestCode);
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0005C240 File Offset: 0x0005A440
		private void RequestPermissionsInternal(string[] permissionKeys, Permissions.OnPermissionResult fnCallback, int requestCode)
		{
			if (permissionKeys.Length > 0 && !this._requestMap.ContainsKey(requestCode))
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(permissionKeys[0]);
				for (int i = 1; i < permissionKeys.Length; i++)
				{
					stringBuilder.Append("," + permissionKeys[i]);
				}
				this._requestMap[requestCode] = fnCallback;
				@static.Call("requestAppPermissionsArray", new object[]
				{
					stringBuilder.ToString(),
					base.name,
					requestCode
				});
			}
			else
			{
				Debug.LogWarning("Permission request ignored for code " + requestCode, new object[0]);
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0005C310 File Offset: 0x0005A510
		public void OnPermissionDenied(string requestCode)
		{
			this.OnPermissionResponse(requestCode, false);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0005C31C File Offset: 0x0005A51C
		public void OnPermissionGranted(string requestCode)
		{
			this.OnPermissionResponse(requestCode, true);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x0005C328 File Offset: 0x0005A528
		public void OnPermissionDeniedEmphatically(string requestCode)
		{
			this.OnPermissionResponse(requestCode, false);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x0005C334 File Offset: 0x0005A534
		private void OnPermissionResponse(string requestCode, bool granted)
		{
			int num = int.Parse(requestCode);
			Permissions.OnPermissionResult onPermissionResult;
			if (this._requestMap.TryGetValue(num, out onPermissionResult))
			{
				this._requestMap.Remove(num);
				onPermissionResult(granted, num);
			}
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x0005C370 File Offset: 0x0005A570
		public static void LaunchAppSettings()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			@static.Call("launchAppSettings", new object[0]);
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x0005C3A8 File Offset: 0x0005A5A8
		private static Permissions Instance
		{
			get
			{
				if (Permissions._instance == null)
				{
					GameObject gameObject = new GameObject("Permissions");
					Permissions._instance = gameObject.AddComponent<Permissions>();
				}
				return Permissions._instance;
			}
		}

		// Token: 0x04000E74 RID: 3700
		private static Permissions _instance;

		// Token: 0x04000E75 RID: 3701
		private Dictionary<int, Permissions.OnPermissionResult> _requestMap = new Dictionary<int, Permissions.OnPermissionResult>();

		// Token: 0x0200037D RID: 893
		public enum RequestResult
		{
			// Token: 0x04000E77 RID: 3703
			Granted,
			// Token: 0x04000E78 RID: 3704
			Ungranted,
			// Token: 0x04000E79 RID: 3705
			UngrantedWithoutPermissionRationale
		}

		// Token: 0x0200091B RID: 2331
		// (Invoke) Token: 0x06003C3D RID: 15421
		public delegate void OnPermissionResult(bool granted, int requestCode);
	}
}
