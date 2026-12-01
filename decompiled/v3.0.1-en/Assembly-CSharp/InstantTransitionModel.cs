using System;
using UnityEngine;

// Token: 0x020007CE RID: 1998
public class InstantTransitionModel : TransitionModel
{
	// Token: 0x060039D5 RID: 14805 RVA: 0x0014607C File Offset: 0x0014427C
	public InstantTransitionModel()
	{
	}

	// Token: 0x060039D6 RID: 14806 RVA: 0x00146084 File Offset: 0x00144284
	public InstantTransitionModel(GameObject uiToBringToFront) : base(uiToBringToFront)
	{
	}

	// Token: 0x060039D7 RID: 14807 RVA: 0x00146090 File Offset: 0x00144290
	public InstantTransitionModel(string uiToLoad) : base(uiToLoad)
	{
	}

	// Token: 0x170007B7 RID: 1975
	// (get) Token: 0x060039D8 RID: 14808 RVA: 0x0014609C File Offset: 0x0014429C
	public override string TransitionPrefab
	{
		get
		{
			return "UIPrefabs/General/UI_InstantTransition";
		}
	}
}
