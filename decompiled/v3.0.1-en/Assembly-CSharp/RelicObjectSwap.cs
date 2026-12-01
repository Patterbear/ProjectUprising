using System;
using UnityEngine;

// Token: 0x02000A56 RID: 2646
public class RelicObjectSwap : MonoBehaviour
{
	// Token: 0x060050AD RID: 20653 RVA: 0x0019E9EC File Offset: 0x0019CBEC
	public void SpawnItem()
	{
		this.spawnItem = true;
	}

	// Token: 0x04005541 RID: 21825
	[NonSerialized]
	public bool spawnItem;
}
