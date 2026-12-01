using System;
using UnityEngine;

// Token: 0x020003ED RID: 1005
public class OnSpiritSelectedEvent : GameEvent
{
	// Token: 0x06002152 RID: 8530 RVA: 0x000D08AC File Offset: 0x000CEAAC
	public OnSpiritSelectedEvent(SpiritInstance spirit, bool isItemSelected, GameObject spiritObj)
	{
		this.spirit = spirit;
		this.isItemSelected = isItemSelected;
		this.spiritObj = spiritObj;
	}

	// Token: 0x04001949 RID: 6473
	public SpiritInstance spirit;

	// Token: 0x0400194A RID: 6474
	public bool isItemSelected;

	// Token: 0x0400194B RID: 6475
	public GameObject spiritObj;
}
