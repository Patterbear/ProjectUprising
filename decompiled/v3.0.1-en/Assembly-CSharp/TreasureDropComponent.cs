using System;
using System.Collections.Generic;
using EB.Sparx;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x0200036A RID: 874
public class TreasureDropComponent : MonoBehaviour
{
	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06001F3D RID: 7997 RVA: 0x000C9C00 File Offset: 0x000C7E00
	// (set) Token: 0x06001F3E RID: 7998 RVA: 0x000C9C08 File Offset: 0x000C7E08
	public List<SocketData.DropData> PredeterminedDrops { get; set; }

	// Token: 0x06001F3F RID: 7999 RVA: 0x000C9C14 File Offset: 0x000C7E14
	public static void PreloadDrop(SocketData.DropData drop)
	{
		if (drop.Gold > 0)
		{
			ObjectManager.instance.Preload("Bundles/VFX/FX_Gold_Drop", string.Empty);
		}
		else if (drop.SpiritId == 0)
		{
			ItemCatalog.Instance.GetModel(drop.ItemId);
			ObjectManager.instance.Preload("Bundles/VFX/FX_Treasure_Flippy", string.Empty);
		}
		else
		{
			SpiritCatalog.Instance.GetModel(drop.SpiritId);
			ObjectManager.instance.Preload("Bundles/VFX/FX_Treasure_Flippy", string.Empty);
		}
	}

	// Token: 0x06001F40 RID: 8000 RVA: 0x000C9CA4 File Offset: 0x000C7EA4
	public void Preload()
	{
		if (this.PredeterminedDrops == null)
		{
			return;
		}
		foreach (SocketData.DropData drop in this.PredeterminedDrops)
		{
			TreasureDropComponent.PreloadDrop(drop);
		}
	}

	// Token: 0x06001F41 RID: 8001 RVA: 0x000C9D18 File Offset: 0x000C7F18
	private void Awake()
	{
		this._interactable = base.GetComponent<InteractableComponent>();
		this._destructible = base.GetComponent<DestructibleComponent>();
		if (this._interactable == null && this._destructible == null)
		{
			this._interactable = base.gameObject.AddComponent<InteractableComponent>();
		}
		if (this._interactable != null)
		{
			this._interactable.onInteract += this.Loot;
		}
		if (this._destructible != null)
		{
			this._destructible.onDestroy += this.Loot;
		}
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x000C9DC0 File Offset: 0x000C7FC0
	public void Loot(GameObject killer)
	{
		if (this._hasBeenOpened)
		{
			return;
		}
		if (this.PredeterminedDrops != null)
		{
			PlayerController playerController = global::PlayerManager.LocalPlayerController();
			if (playerController != null)
			{
				Simulator simulator = playerController.GetComponent<LocomotionComponentAPP>().Simulator;
				if (simulator != null)
				{
					LootListModel.DropLoot(this.PredeterminedDrops, base.transform, simulator, this.distributionArc, 6f);
				}
			}
		}
		this._hasBeenOpened = true;
		ParticleSystem componentInChildren = base.gameObject.GetComponentInChildren<ParticleSystem>();
		if (componentInChildren != null)
		{
			componentInChildren.Stop();
		}
		if (this._interactable != null)
		{
			this._interactable.disableInteraction = true;
		}
	}

	// Token: 0x040017D9 RID: 6105
	public FlippyComponent.FlippyDistributionArc distributionArc;

	// Token: 0x040017DA RID: 6106
	[HideInInspector]
	public List<int> lootListIDs = new List<int>();

	// Token: 0x040017DB RID: 6107
	private InteractableComponent _interactable;

	// Token: 0x040017DC RID: 6108
	private DestructibleComponent _destructible;

	// Token: 0x040017DD RID: 6109
	private bool _hasBeenOpened;
}
