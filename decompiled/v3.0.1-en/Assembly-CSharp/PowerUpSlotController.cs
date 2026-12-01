using System;
using EB;
using UnityEngine;

// Token: 0x020009E5 RID: 2533
public class PowerUpSlotController : SlotController<SpiritInstance>
{
	// Token: 0x17000C9F RID: 3231
	// (get) Token: 0x06004D43 RID: 19779 RVA: 0x0018CBF0 File Offset: 0x0018ADF0
	public override int SlotNumber
	{
		get
		{
			return this.slotNumber;
		}
	}

	// Token: 0x06004D44 RID: 19780 RVA: 0x0018CBF8 File Offset: 0x0018ADF8
	public override bool IsRelevantForGear(SpiritInstance gearInstance)
	{
		return base.GearInstance == null;
	}

	// Token: 0x06004D45 RID: 19781 RVA: 0x0018CC04 File Offset: 0x0018AE04
	protected override void Awake()
	{
		base.Awake();
		if (this.gearController == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_SpiritItem_Container");
			this.gearController = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<SpiritItemController>();
			this.gearController.gameObject.SetActive(false);
			Assets.Unload(gameObject);
		}
	}

	// Token: 0x040051B8 RID: 20920
	public int slotNumber;
}
