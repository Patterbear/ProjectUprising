using System;
using UnityEngine;

// Token: 0x020007D3 RID: 2003
public abstract class TransitionModel
{
	// Token: 0x060039F0 RID: 14832 RVA: 0x0014633C File Offset: 0x0014453C
	public TransitionModel()
	{
	}

	// Token: 0x060039F1 RID: 14833 RVA: 0x00146344 File Offset: 0x00144544
	public TransitionModel(GameObject uiToBringToFront)
	{
		this.uiToBringToFront = uiToBringToFront;
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x00146354 File Offset: 0x00144554
	public TransitionModel(string uiToLoad)
	{
		this.uiToLoad = uiToLoad;
	}

	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x060039F3 RID: 14835
	public abstract string TransitionPrefab { get; }

	// Token: 0x04004307 RID: 17159
	public string uiToLoad;

	// Token: 0x04004308 RID: 17160
	public GameObject uiToBringToFront;
}
