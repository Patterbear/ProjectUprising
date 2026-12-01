using System;
using UnityEngine;

// Token: 0x02000308 RID: 776
public class InteractionSetGroupComponent : MonoBehaviour
{
	// Token: 0x060019D0 RID: 6608 RVA: 0x000B16E8 File Offset: 0x000AF8E8
	private void Awake()
	{
		this.LoadDefaultSet();
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x000B16F0 File Offset: 0x000AF8F0
	public void LoadDefaultSet()
	{
		this._interactionSets = base.GetComponentsInChildren<InteractionSetComponent>();
		if (this._interactionSets.Length == 0)
		{
			return;
		}
		if (this.defaultInteractionSet == null && this._interactionSets != null)
		{
			int num = 0;
			foreach (InteractionSetComponent interactionSetComponent in this._interactionSets)
			{
				if (interactionSetComponent.Weight >= num)
				{
					num = interactionSetComponent.Weight;
					this.defaultInteractionSet = interactionSetComponent;
				}
			}
		}
		if (this.defaultInteractionSet != null)
		{
			this.SetInteractionSet(this.defaultInteractionSet);
		}
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x000B178C File Offset: 0x000AF98C
	public void SetInteractionSet(InteractionSetComponent activeSet)
	{
		if (activeSet != null)
		{
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				renderer.enabled = renderer.gameObject.activeSelf;
			}
		}
		foreach (InteractionSetComponent interactionSetComponent in base.GetComponentsInChildren<InteractionSetComponent>())
		{
			if (interactionSetComponent != activeSet)
			{
				UnityEngine.Object.Destroy(interactionSetComponent.gameObject);
			}
		}
	}

	// Token: 0x040014A4 RID: 5284
	public InteractionSetComponent defaultInteractionSet;

	// Token: 0x040014A5 RID: 5285
	private InteractionSetComponent[] _interactionSets;
}
