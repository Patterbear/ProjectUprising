using System;
using EB;
using UnityEngine;

// Token: 0x020007CB RID: 1995
[ExecuteInEditMode]
public class TitleSequenceCrawler : MonoBehaviour
{
	// Token: 0x060039D0 RID: 14800 RVA: 0x00145F24 File Offset: 0x00144124
	private void Start()
	{
		base.gameObject.transform.localPosition = this.startPos;
		this.currentPos = this.startPos;
		this._crawlScaler = this.SetCrawlSpeed();
	}

	// Token: 0x060039D1 RID: 14801 RVA: 0x00145F60 File Offset: 0x00144160
	private void Update()
	{
		float t = this.crawlTime * this._crawlScaler;
		this.currentPos.x = Mathf.LerpUnclamped(this.startPos.x, this.endPos.x, t);
		this.currentPos.y = Mathf.LerpUnclamped(this.startPos.y, this.endPos.y, t);
		this.currentPos.z = Mathf.LerpUnclamped(this.startPos.z, this.endPos.z, t);
		base.gameObject.transform.localPosition = this.currentPos;
	}

	// Token: 0x060039D2 RID: 14802 RVA: 0x00146008 File Offset: 0x00144208
	private float SetCrawlSpeed()
	{
		Language localizationLanguage = Localizer.GetLocalizationLanguage();
		for (int i = 0; i < this.locSpeed.Length; i++)
		{
			if (this.locSpeed[i].loc == localizationLanguage)
			{
				return this.locSpeed[i].crawlScaler;
			}
		}
		return 1f;
	}

	// Token: 0x040042FA RID: 17146
	public Vector3 startPos;

	// Token: 0x040042FB RID: 17147
	public Vector3 endPos;

	// Token: 0x040042FC RID: 17148
	public float crawlTime;

	// Token: 0x040042FD RID: 17149
	private float _crawlScaler = 1f;

	// Token: 0x040042FE RID: 17150
	public TitleSequenceCrawler.LocCrawlSpeed[] locSpeed = new TitleSequenceCrawler.LocCrawlSpeed[]
	{
		new TitleSequenceCrawler.LocCrawlSpeed(1f, Language.Unknown)
	};

	// Token: 0x040042FF RID: 17151
	private Vector3 currentPos;

	// Token: 0x020007CC RID: 1996
	[System.Serializable]
	public struct LocCrawlSpeed
	{
		// Token: 0x060039D3 RID: 14803 RVA: 0x00146064 File Offset: 0x00144264
		public LocCrawlSpeed(float inScaler, Language inLoc)
		{
			this.crawlScaler = inScaler;
			this.loc = inLoc;
		}

		// Token: 0x04004300 RID: 17152
		public float crawlScaler;

		// Token: 0x04004301 RID: 17153
		public Language loc;
	}
}
