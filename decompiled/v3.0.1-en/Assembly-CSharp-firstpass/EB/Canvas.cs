using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000340 RID: 832
	public class Canvas
	{
		// Token: 0x0600144E RID: 5198 RVA: 0x00053B08 File Offset: 0x00051D08
		public static void OpenURL(string url)
		{
			if (!string.IsNullOrEmpty(url))
			{
				Application.OpenURL(url);
				Debug.Log("EB.Canvas > OpenURL: " + url, new object[0]);
			}
		}
	}
}
