using System;
using UnityEngine;

// Token: 0x02000A30 RID: 2608
public class NewBannerContainer : MonoBehaviour
{
	// Token: 0x06004F72 RID: 20338 RVA: 0x001988BC File Offset: 0x00196ABC
	private void Awake()
	{
		EventManager.instance.AddListener<TierUnlockedEvent>(new EventManager.EventDelegate<TierUnlockedEvent>(this.ShowBanner), 0);
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x001988D8 File Offset: 0x00196AD8
	public void ShowBanner(TierUnlockedEvent evt)
	{
		if (this._banner != null)
		{
			this._banner.SetActive(true);
		}
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x001988F8 File Offset: 0x00196AF8
	public void HideBanner()
	{
		if (this._banner != null)
		{
			this._banner.SetActive(false);
		}
	}

	// Token: 0x0400541C RID: 21532
	[SerializeField]
	private GameObject _banner;
}
