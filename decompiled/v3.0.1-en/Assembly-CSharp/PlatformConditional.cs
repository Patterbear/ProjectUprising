using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A46 RID: 2630
public class PlatformConditional : MonoBehaviour
{
	// Token: 0x06005015 RID: 20501 RVA: 0x0019B670 File Offset: 0x00199870
	public void Start()
	{
		GameObject gameObject = (!(this.targetOverride != null)) ? base.gameObject : this.targetOverride;
		if (!this.IsPlatformValid())
		{
			if (this.doNotDestroy)
			{
				gameObject.SetActive(false);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		else
		{
			gameObject.SetActive(true);
		}
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x0019B6D4 File Offset: 0x001998D4
	private bool IsPlatformValid()
	{
		foreach (RuntimePlatform runtimePlatform in this.platforms)
		{
			if (Application.platform == runtimePlatform)
			{
				return true;
			}
		}
		return this.mobilePlatforms != null && this.mobilePlatforms.Contains(Device.MobilePlatform);
	}

	// Token: 0x040054AB RID: 21675
	public List<RuntimePlatform> platforms;

	// Token: 0x040054AC RID: 21676
	public List<string> mobilePlatforms;

	// Token: 0x040054AD RID: 21677
	public bool doNotDestroy;

	// Token: 0x040054AE RID: 21678
	public GameObject targetOverride;
}
