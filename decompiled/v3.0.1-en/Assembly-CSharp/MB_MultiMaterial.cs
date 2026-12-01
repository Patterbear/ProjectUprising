using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[Serializable]
public class MB_MultiMaterial
{
	// Token: 0x040005F1 RID: 1521
	public Material combinedMaterial;

	// Token: 0x040005F2 RID: 1522
	public List<Material> sourceMaterials = new List<Material>();
}
