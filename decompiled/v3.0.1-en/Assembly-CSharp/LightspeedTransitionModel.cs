using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007D0 RID: 2000
public class LightspeedTransitionModel : TransitionModel
{
	// Token: 0x060039DF RID: 14815 RVA: 0x00146108 File Offset: 0x00144308
	public LightspeedTransitionModel()
	{
	}

	// Token: 0x060039E0 RID: 14816 RVA: 0x00146110 File Offset: 0x00144310
	public LightspeedTransitionModel(FusionWorld world, GameObject uiToBringToFront) : base(uiToBringToFront)
	{
		this.world = world;
	}

	// Token: 0x060039E1 RID: 14817 RVA: 0x00146120 File Offset: 0x00144320
	public LightspeedTransitionModel(FusionWorld world, string uiToLoad) : base(uiToLoad)
	{
		this.world = world;
	}

	// Token: 0x170007B9 RID: 1977
	// (get) Token: 0x060039E2 RID: 14818 RVA: 0x00146130 File Offset: 0x00144330
	public override string TransitionPrefab
	{
		get
		{
			return "UIPrefabs/SectorMap/UI_LightspeedTransition";
		}
	}

	// Token: 0x04004303 RID: 17155
	public FusionWorld world;
}
