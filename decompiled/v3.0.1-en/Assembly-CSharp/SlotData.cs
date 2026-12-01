using System;
using UnityEngine;

// Token: 0x020004A5 RID: 1189
public class SlotData
{
	// Token: 0x060026B3 RID: 9907 RVA: 0x000E7730 File Offset: 0x000E5930
	public SlotData(Controller attacker, Vector3 position)
	{
		this.Attacker = attacker;
		this.PositionFromPlayer = position;
	}

	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x060026B4 RID: 9908 RVA: 0x000E7748 File Offset: 0x000E5948
	// (set) Token: 0x060026B5 RID: 9909 RVA: 0x000E7750 File Offset: 0x000E5950
	public Controller Attacker { get; private set; }

	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000E775C File Offset: 0x000E595C
	// (set) Token: 0x060026B7 RID: 9911 RVA: 0x000E7764 File Offset: 0x000E5964
	public Vector3 PositionFromPlayer { get; set; }

	// Token: 0x060026B8 RID: 9912 RVA: 0x000E7770 File Offset: 0x000E5970
	public Vector3 GetTargetSlotPosition(GameObject target)
	{
		return target.transform.position + 0.8f * this.PositionFromPlayer;
	}

	// Token: 0x04003138 RID: 12600
	private const float _offset = 0.8f;
}
