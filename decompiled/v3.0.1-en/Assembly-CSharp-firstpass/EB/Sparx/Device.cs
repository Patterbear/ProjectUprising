using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000602 RID: 1538
	public static class Device
	{
		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x000ACFD8 File Offset: 0x000AB1D8
		// (set) Token: 0x06002AFB RID: 11003 RVA: 0x000AD024 File Offset: 0x000AB224
		public static string UniqueIdentifier
		{
			get
			{
				string text = PlayerPrefs.GetString("udid", string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					text = Version.GetUDID();
					if (string.IsNullOrEmpty(text))
					{
						text = Device.NewUniqueIdentifier();
					}
					else
					{
						Device._SaveUDID(text);
					}
				}
				return text;
			}
			set
			{
				Device._SaveUDID(value);
				Debug.Log("Setting udid: " + value, new object[0]);
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000AD044 File Offset: 0x000AB244
		private static void _SaveUDID(string udid)
		{
			PlayerPrefs.SetString("udid", udid);
			PlayerPrefs.Save();
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000AD058 File Offset: 0x000AB258
		public static string NewUniqueIdentifier()
		{
			string text = Guid.NewGuid().ToString();
			Device._SaveUDID(text);
			return text;
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000AD07C File Offset: 0x000AB27C
		public static string Platform
		{
			get
			{
				return "android";
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x000AD084 File Offset: 0x000AB284
		public static string DeviceModel
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x000AD08C File Offset: 0x000AB28C
		public static string DeviceGPU
		{
			get
			{
				return SystemInfo.graphicsDeviceName;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002B01 RID: 11009 RVA: 0x000AD094 File Offset: 0x000AB294
		public static string DeviceCaps
		{
			get
			{
				return SystemInfo.graphicsDeviceVersion;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x000AD09C File Offset: 0x000AB29C
		public static string MobilePlatform
		{
			get
			{
				return "android";
			}
		}
	}
}
