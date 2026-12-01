using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005B5 RID: 1461
public class EnvironmentPlacement : ScriptableObject
{
	// Token: 0x170006BB RID: 1723
	// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x0010E178 File Offset: 0x0010C378
	public int totalObjectsCount
	{
		get
		{
			return this.interactiveObjects.Count + this.groundObjects.Count + this.columnObjects.Count + this.wallObjects.Count + this.miscellaneousObjects.Count;
		}
	}

	// Token: 0x0400378B RID: 14219
	public List<GameObject> interactiveObjects;

	// Token: 0x0400378C RID: 14220
	public List<GameObject> groundObjects;

	// Token: 0x0400378D RID: 14221
	public List<GameObject> columnObjects;

	// Token: 0x0400378E RID: 14222
	public List<GameObject> wallObjects;

	// Token: 0x0400378F RID: 14223
	public List<GameObject> miscellaneousObjects;
}
