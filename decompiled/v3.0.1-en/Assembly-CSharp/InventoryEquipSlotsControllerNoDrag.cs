using System;

// Token: 0x020009D6 RID: 2518
public class InventoryEquipSlotsControllerNoDrag : InventoryEquipSlotsController
{
	// Token: 0x06004CD2 RID: 19666 RVA: 0x0018B244 File Offset: 0x00189444
	protected override void Awake()
	{
		base.Awake();
		base.MainDisplayMode = eGearDisplayMode.Reward;
	}
}
