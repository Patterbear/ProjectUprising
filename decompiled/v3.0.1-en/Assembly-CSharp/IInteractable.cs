using System;
using UnityEngine;

// Token: 0x02000304 RID: 772
public interface IInteractable
{
	// Token: 0x17000373 RID: 883
	// (get) Token: 0x060019A0 RID: 6560
	float InteractionRangeSq { get; }

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x060019A1 RID: 6561
	InteractableComponent Interactable { get; }

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x060019A2 RID: 6562
	// (set) Token: 0x060019A3 RID: 6563
	bool ShouldOutline { get; set; }

	// Token: 0x060019A4 RID: 6564
	bool IsInRange(Transform character);

	// Token: 0x060019A5 RID: 6565
	float GetTriggerRangeSqr();

	// Token: 0x060019A6 RID: 6566
	void Interact(GameObject player);
}
