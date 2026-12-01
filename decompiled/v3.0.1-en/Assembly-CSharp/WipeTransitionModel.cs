using System;
using UnityEngine;

// Token: 0x020007D6 RID: 2006
public class WipeTransitionModel : TransitionModel
{
	// Token: 0x06003A08 RID: 14856 RVA: 0x0014661C File Offset: 0x0014481C
	public WipeTransitionModel()
	{
		this.direction = WipeTransitionUIController.eDirection.RightToLeft;
	}

	// Token: 0x06003A09 RID: 14857 RVA: 0x0014662C File Offset: 0x0014482C
	public WipeTransitionModel(WipeTransitionUIController.eDirection direction, GameObject uiToBringToFront) : base(uiToBringToFront)
	{
		this.direction = direction;
	}

	// Token: 0x06003A0A RID: 14858 RVA: 0x0014663C File Offset: 0x0014483C
	public WipeTransitionModel(WipeTransitionUIController.eDirection direction, string uiToLoad) : base(uiToLoad)
	{
		this.direction = direction;
	}

	// Token: 0x170007C0 RID: 1984
	// (get) Token: 0x06003A0B RID: 14859 RVA: 0x0014664C File Offset: 0x0014484C
	public override string TransitionPrefab
	{
		get
		{
			return "UIPrefabs/SectorMap/UI_WipeTransition";
		}
	}

	// Token: 0x04004314 RID: 17172
	public WipeTransitionUIController.eDirection direction;
}
