using System;
using UnityEngine;

// Token: 0x02000A65 RID: 2661
public class SpiritItemTooltipController : MonoBehaviour
{
	// Token: 0x0600517E RID: 20862 RVA: 0x001A2AE4 File Offset: 0x001A0CE4
	public void SetSpirit(SpiritInstance spirit)
	{
		this.spiritInstance = spirit;
	}

	// Token: 0x04005604 RID: 22020
	public SpiritInstance spiritInstance;
}
