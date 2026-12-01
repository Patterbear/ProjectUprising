using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[Serializable]
public class MB_AtlasesAndRects
{
	// Token: 0x04000669 RID: 1641
	public Texture2D[] atlases;

	// Token: 0x0400066A RID: 1642
	public Dictionary<Material, Rect> mat2rect_map;

	// Token: 0x0400066B RID: 1643
	public string[] texPropertyNames;
}
