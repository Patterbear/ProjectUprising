using System;
using EB;
using UnityEngine;

// Token: 0x02000A6C RID: 2668
public class SpiritMissionSlotUIComponent : SlotController<SpiritInstance>
{
	// Token: 0x17000D17 RID: 3351
	// (get) Token: 0x060051F0 RID: 20976 RVA: 0x001A5D0C File Offset: 0x001A3F0C
	public override int SlotNumber
	{
		get
		{
			return this.slotNumber;
		}
	}

	// Token: 0x060051F1 RID: 20977 RVA: 0x001A5D14 File Offset: 0x001A3F14
	public override bool IsRelevantForGear(SpiritInstance newGearInstance)
	{
		return base.gameObject.activeInHierarchy && newGearInstance != null && !newGearInstance.IsOnMission;
	}

	// Token: 0x060051F2 RID: 20978 RVA: 0x001A5D44 File Offset: 0x001A3F44
	protected override void Awake()
	{
		base.Awake();
		if (this.gearController == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewItem_Container");
			this.gearController = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<SpiritItemController>();
			this.gearController.gameObject.SetActive(false);
			Assets.Unload(gameObject);
		}
	}

	// Token: 0x0400566F RID: 22127
	public int slotNumber;
}
