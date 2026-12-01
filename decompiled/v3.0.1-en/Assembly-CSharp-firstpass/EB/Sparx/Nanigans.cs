using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000605 RID: 1541
	public class Nanigans
	{
		// Token: 0x06002B11 RID: 11025 RVA: 0x000AD38C File Offset: 0x000AB58C
		public static void Init(string fbId)
		{
			Debug.Log("Nanigans Init: " + fbId, new object[0]);
			if (!Nanigans._init)
			{
				Nanigans._init = true;
				Nanigans._class.CallStatic("Init", new object[]
				{
					fbId
				});
			}
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000AD3D8 File Offset: 0x000AB5D8
		public static void Install(string uid)
		{
			if (!Nanigans._init)
			{
				return;
			}
			Debug.Log("Nanigans Install: " + uid, new object[0]);
			Nanigans._class.CallStatic("Install", new object[]
			{
				uid
			});
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000AD420 File Offset: 0x000AB620
		public static void Visit(string uid)
		{
			if (!Nanigans._init)
			{
				return;
			}
			Debug.Log("Nanigans Visit: " + uid, new object[0]);
			Nanigans._class.CallStatic("Visit", new object[]
			{
				uid
			});
		}

		// Token: 0x04001A01 RID: 6657
		private static bool _init = false;

		// Token: 0x04001A02 RID: 6658
		private static AndroidJavaClass _class = new AndroidJavaClass("com.explodingbarrel.nanigans.Manager");
	}
}
