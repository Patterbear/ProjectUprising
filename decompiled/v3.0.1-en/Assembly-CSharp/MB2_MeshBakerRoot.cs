using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DE RID: 222
public class MB2_MeshBakerRoot : MonoBehaviour
{
	// Token: 0x060007D4 RID: 2004 RVA: 0x00046FE4 File Offset: 0x000451E4
	public virtual List<GameObject> GetObjectsToCombine()
	{
		return null;
	}

	// Token: 0x0400060B RID: 1547
	[HideInInspector]
	public MB2_TextureBakeResults textureBakeResults;
}
