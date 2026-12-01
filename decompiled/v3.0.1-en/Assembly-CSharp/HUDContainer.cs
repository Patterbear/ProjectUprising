using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009BC RID: 2492
public class HUDContainer : MonoBehaviour
{
	// Token: 0x17000C61 RID: 3169
	// (get) Token: 0x06004B8A RID: 19338 RVA: 0x001858DC File Offset: 0x00183ADC
	public static GameObject instance
	{
		get
		{
			if (HUDContainer.instanceInternal == null)
			{
				HUDContainer.instanceInternal = GameObject.Find("HUDContainer");
				if (!HUDContainer.instanceInternal)
				{
					DebugSystem.Log("There is no Gmae Object call HUDContainer, please add one under UI", LogType.Log);
				}
			}
			return HUDContainer.instanceInternal;
		}
	}

	// Token: 0x06004B8B RID: 19339 RVA: 0x00185928 File Offset: 0x00183B28
	public static void SaftGetHUDContainer(HUDContainer.SafeInit inSaftInit)
	{
		if (inSaftInit == null)
		{
			return;
		}
		if (HUDContainer.instanceInternal != null)
		{
			inSaftInit();
		}
		else
		{
			HUDContainer.safeInitList.Add(inSaftInit);
		}
	}

	// Token: 0x06004B8C RID: 19340 RVA: 0x00185958 File Offset: 0x00183B58
	private void Awake()
	{
		HUDContainer.instanceInternal = base.gameObject;
		foreach (HUDContainer.SafeInit safeInit in HUDContainer.safeInitList)
		{
			if (safeInit != null)
			{
				safeInit();
			}
		}
		HUDContainer.safeInitList.Clear();
	}

	// Token: 0x0400507E RID: 20606
	private static GameObject instanceInternal = null;

	// Token: 0x0400507F RID: 20607
	private static List<HUDContainer.SafeInit> safeInitList = new List<HUDContainer.SafeInit>();

	// Token: 0x02000BAA RID: 2986
	// (Invoke) Token: 0x060059E4 RID: 23012
	public delegate void SafeInit();
}
