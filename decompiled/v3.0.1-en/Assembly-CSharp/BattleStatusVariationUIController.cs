using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000793 RID: 1939
public class BattleStatusVariationUIController : MonoBehaviour
{
	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x060038A8 RID: 14504 RVA: 0x00140120 File Offset: 0x0013E320
	public virtual eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.None;
		}
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x00140124 File Offset: 0x0013E324
	public virtual void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		this._system = system;
	}

	// Token: 0x060038AA RID: 14506 RVA: 0x00140130 File Offset: 0x0013E330
	public virtual void ClearBarsForAnimation()
	{
	}

	// Token: 0x060038AB RID: 14507 RVA: 0x00140134 File Offset: 0x0013E334
	public virtual IEnumerator AnimateBars()
	{
		yield break;
	}

	// Token: 0x040041B2 RID: 16818
	protected FusionStarSystem _system;

	// Token: 0x040041B3 RID: 16819
	public SectorBattleStatusUIController statusController;

	// Token: 0x040041B4 RID: 16820
	public UILabel[] colorizedLabels;

	// Token: 0x040041B5 RID: 16821
	public UISprite[] colorizedSprites;
}
