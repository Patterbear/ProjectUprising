using System;
using UnityEngine;

namespace ChartboostSDK
{
	// Token: 0x02000270 RID: 624
	public class CBInPlay
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x00026E58 File Offset: 0x00025058
		public CBInPlay(AndroidJavaObject inPlayAd, AndroidJavaObject plugin)
		{
			this.androidInPlayAd = inPlayAd;
			this.appName = this.androidInPlayAd.Call<string>("getAppName", new object[0]);
			string s = plugin.Call<string>("getBitmapAsString", new object[]
			{
				this.androidInPlayAd.Call<AndroidJavaObject>("getAppIcon", new object[0])
			});
			this.appIcon = new Texture2D(4, 4);
			this.appIcon.LoadImage(Convert.FromBase64String(s));
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00026ED8 File Offset: 0x000250D8
		public void show()
		{
			this.androidInPlayAd.Call("show", new object[0]);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00026EF0 File Offset: 0x000250F0
		public void click()
		{
			this.androidInPlayAd.Call("click", new object[0]);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00026F08 File Offset: 0x00025108
		~CBInPlay()
		{
		}

		// Token: 0x04000826 RID: 2086
		public Texture2D appIcon;

		// Token: 0x04000827 RID: 2087
		public string appName;

		// Token: 0x04000828 RID: 2088
		private IntPtr inPlayUniqueId;

		// Token: 0x04000829 RID: 2089
		private AndroidJavaObject androidInPlayAd;
	}
}
