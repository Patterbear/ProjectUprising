using System;
using EB;
using UnityEngine;

// Token: 0x0200074A RID: 1866
public class CrewRunSlotUIComponent : SpiritMissionSlotUIComponent
{
	// Token: 0x060036A1 RID: 13985 RVA: 0x001336EC File Offset: 0x001318EC
	protected override void Awake()
	{
		if (this.gearController == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewItem_Container");
			this.gearController = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<SpiritItemController>();
			this.gearController.GetComponent<SpiritItemController>().selectedFrame.gameObject.SetActive(false);
			this.gearController.gameObject.SetActive(false);
			Assets.Unload(gameObject);
		}
		base.Awake();
	}
}
