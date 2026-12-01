using System;
using UnityEngine;

namespace ChartboostSDK
{
	// Token: 0x02000275 RID: 629
	public class CBSettings : ScriptableObject
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00027AAC File Offset: 0x00025CAC
		public static CBSettings Instance
		{
			get
			{
				if (CBSettings.instance == null)
				{
					CBSettings.instance = (Resources.Load("ChartboostSettings") as CBSettings);
					if (CBSettings.instance == null)
					{
						CBSettings.instance = ScriptableObject.CreateInstance<CBSettings>();
					}
				}
				return CBSettings.instance;
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00027AFC File Offset: 0x00025CFC
		public void SetAndroidPlatformIndex(int index)
		{
			if (this.selectedAndroidPlatformIndex != index)
			{
				this.selectedAndroidPlatformIndex = index;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x00027B18 File Offset: 0x00025D18
		public int SelectedAndroidPlatformIndex
		{
			get
			{
				return this.selectedAndroidPlatformIndex;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00027B20 File Offset: 0x00025D20
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00027B28 File Offset: 0x00025D28
		public string[] AndroidPlatformLabels
		{
			get
			{
				return this.androidPlatformLabels;
			}
			set
			{
				if (this.androidPlatformLabels != value)
				{
					this.androidPlatformLabels = value;
					CBSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00027B44 File Offset: 0x00025D44
		public void SetIOSAppId(string id)
		{
			if (CBSettings.Instance.iOSAppId != id)
			{
				CBSettings.Instance.iOSAppId = id;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00027B6C File Offset: 0x00025D6C
		public static string getIOSAppId()
		{
			return CBSettings.Instance.iOSAppId;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00027B78 File Offset: 0x00025D78
		public void SetIOSAppSecret(string secret)
		{
			if (CBSettings.Instance.iOSAppSecret != secret)
			{
				CBSettings.Instance.iOSAppSecret = secret;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00027BA0 File Offset: 0x00025DA0
		public static string getIOSAppSecret()
		{
			return CBSettings.Instance.iOSAppSecret;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00027BAC File Offset: 0x00025DAC
		public void SetAndroidAppId(string id)
		{
			if (CBSettings.Instance.androidAppId != id)
			{
				CBSettings.Instance.androidAppId = id;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00027BD4 File Offset: 0x00025DD4
		public static string getAndroidAppId()
		{
			return CBSettings.Instance.androidAppId;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00027BE0 File Offset: 0x00025DE0
		public void SetAndroidAppSecret(string secret)
		{
			if (CBSettings.Instance.androidAppSecret != secret)
			{
				CBSettings.Instance.androidAppSecret = secret;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00027C08 File Offset: 0x00025E08
		public static string getAndroidAppSecret()
		{
			return CBSettings.Instance.androidAppSecret;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00027C14 File Offset: 0x00025E14
		public void SetAmazonAppId(string id)
		{
			if (CBSettings.Instance.amazonAppId != id)
			{
				CBSettings.Instance.amazonAppId = id;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00027C3C File Offset: 0x00025E3C
		public static string getAmazonAppId()
		{
			return CBSettings.Instance.amazonAppId;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00027C48 File Offset: 0x00025E48
		public void SetAmazonAppSecret(string secret)
		{
			if (CBSettings.Instance.amazonAppSecret != secret)
			{
				CBSettings.Instance.amazonAppSecret = secret;
				CBSettings.DirtyEditor();
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00027C70 File Offset: 0x00025E70
		public static string getAmazonAppSecret()
		{
			return CBSettings.Instance.amazonAppSecret;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00027C7C File Offset: 0x00025E7C
		public static string getSelectAndroidAppId()
		{
			if (CBSettings.Instance.selectedAndroidPlatformIndex == 0)
			{
				return CBSettings.Instance.androidAppId;
			}
			return CBSettings.Instance.amazonAppId;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00027CB0 File Offset: 0x00025EB0
		public static string getSelectAndroidAppSecret()
		{
			if (CBSettings.Instance.selectedAndroidPlatformIndex == 0)
			{
				return CBSettings.Instance.androidAppSecret;
			}
			return CBSettings.Instance.amazonAppSecret;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00027CE4 File Offset: 0x00025EE4
		public static void enableLogging(bool enabled)
		{
			CBSettings.Instance.isLoggingEnabled = enabled;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00027CF4 File Offset: 0x00025EF4
		public static bool isLogging()
		{
			return CBSettings.Instance.isLoggingEnabled;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00027D00 File Offset: 0x00025F00
		private static void DirtyEditor()
		{
		}

		// Token: 0x0400083B RID: 2107
		private const string cbSettingsAssetName = "ChartboostSettings";

		// Token: 0x0400083C RID: 2108
		private const string cbSettingsPath = "Plugins/Chartboost/Resources";

		// Token: 0x0400083D RID: 2109
		private const string cbSettingsAssetExtension = ".asset";

		// Token: 0x0400083E RID: 2110
		private static CBSettings instance;

		// Token: 0x0400083F RID: 2111
		[SerializeField]
		public string iOSAppId = "0";

		// Token: 0x04000840 RID: 2112
		[SerializeField]
		public string iOSAppSecret = "0";

		// Token: 0x04000841 RID: 2113
		[SerializeField]
		public string androidAppId = "0";

		// Token: 0x04000842 RID: 2114
		[SerializeField]
		public string androidAppSecret = "0";

		// Token: 0x04000843 RID: 2115
		[SerializeField]
		public string amazonAppId = "0";

		// Token: 0x04000844 RID: 2116
		[SerializeField]
		public string amazonAppSecret = "0";

		// Token: 0x04000845 RID: 2117
		[SerializeField]
		public bool isLoggingEnabled;

		// Token: 0x04000846 RID: 2118
		[SerializeField]
		public string[] androidPlatformLabels = new string[]
		{
			"Google Play",
			"Amazon"
		};

		// Token: 0x04000847 RID: 2119
		[SerializeField]
		public int selectedAndroidPlatformIndex;
	}
}
