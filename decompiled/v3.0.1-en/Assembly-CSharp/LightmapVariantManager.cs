using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005CD RID: 1485
[Serializable]
public class LightmapVariantManager : MonoBehaviour
{
	// Token: 0x04003829 RID: 14377
	public TextAsset NeutralPreset = new TextAsset();

	// Token: 0x0400382A RID: 14378
	public TextAsset FirePreset = new TextAsset();

	// Token: 0x0400382B RID: 14379
	public TextAsset IcePreset = new TextAsset();

	// Token: 0x0400382C RID: 14380
	public TextAsset NaturePreset = new TextAsset();

	// Token: 0x0400382D RID: 14381
	public TextAsset ArcanePreset = new TextAsset();

	// Token: 0x0400382E RID: 14382
	public TextAsset VoidPreset = new TextAsset();

	// Token: 0x0400382F RID: 14383
	public List<StorableLightmapPassData> StoredLightmapPassData = new List<StorableLightmapPassData>();
}
