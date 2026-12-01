using System;
using UnityEngine;

// Token: 0x02000344 RID: 836
public class Selectable : MonoBehaviour
{
	// Token: 0x06001CD7 RID: 7383 RVA: 0x000C1998 File Offset: 0x000BFB98
	private void Start()
	{
	}

	// Token: 0x06001CD8 RID: 7384 RVA: 0x000C199C File Offset: 0x000BFB9C
	private void OnDestroy()
	{
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x000C19A0 File Offset: 0x000BFBA0
	public bool IsCurrentlySelectable()
	{
		this.CacheComponents();
		return null == this._charComp || (null != this._charComp.Model && this._charComp.Model.team != eTeamId.NonInteractable);
	}

	// Token: 0x06001CDA RID: 7386 RVA: 0x000C19F8 File Offset: 0x000BFBF8
	public bool IsCurrentlyBroadPhaseSelectable(out int broadPhaseSelectionPriority)
	{
		if (!this.IsCurrentlySelectable())
		{
			broadPhaseSelectionPriority = -1;
			return false;
		}
		broadPhaseSelectionPriority = this.CalculateCurrentBroadPhaseSelectionPriority();
		return -1 != broadPhaseSelectionPriority;
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x000C1A28 File Offset: 0x000BFC28
	private int CalculateCurrentBroadPhaseSelectionPriority()
	{
		if (PlayerManager.IsPlayer(base.gameObject))
		{
			return Selectable.GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory.Player);
		}
		if (CharacterComponent.IsNPC(base.gameObject))
		{
			return Selectable.GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory.NPC);
		}
		if (CharacterComponent.IsCharacter(base.gameObject))
		{
			return Selectable.GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory.Enemy);
		}
		if (InteractableComponent.IsGameObjectInteractable(base.gameObject))
		{
			return Selectable.GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory.Interactable);
		}
		return Selectable.GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory.Other);
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x000C1A98 File Offset: 0x000BFC98
	private static int GetCurrentBroadPhaseSelectionPriority(Selectable.eBroadPhasePriorityCatagory catagory)
	{
		Selectable.eBroadPhasePriorityCatagory[] currentBroadPhaseSelectionPriorityArray = Selectable.GetCurrentBroadPhaseSelectionPriorityArray();
		return Array.FindIndex<Selectable.eBroadPhasePriorityCatagory>(currentBroadPhaseSelectionPriorityArray, (Selectable.eBroadPhasePriorityCatagory priorityCatagory) => priorityCatagory == catagory);
	}

	// Token: 0x06001CDD RID: 7389 RVA: 0x000C1ACC File Offset: 0x000BFCCC
	private static Selectable.eBroadPhasePriorityCatagory[] GetCurrentBroadPhaseSelectionPriorityArray()
	{
		if (GameStateManager.Instance.GetGameState<GameStateOverworld>() != null)
		{
			return Selectable._priorityOrderSocialSpace;
		}
		PlayerController playerController = PlayerManager.LocalPlayerController();
		bool flag = null != playerController && null != playerController.Targeting && playerController.Targeting.AttackEnabled;
		if (flag)
		{
			return Selectable._priorityOrderAttackEnabled;
		}
		return Selectable._priorityOrder;
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x000C1B34 File Offset: 0x000BFD34
	private void CacheComponents()
	{
		if (!this._componentsHaveBeenCached)
		{
			this._charComp = base.GetComponent<CharacterComponent>();
			this._componentsHaveBeenCached = true;
		}
	}

	// Token: 0x040016A1 RID: 5793
	private bool _componentsHaveBeenCached;

	// Token: 0x040016A2 RID: 5794
	private CharacterComponent _charComp;

	// Token: 0x040016A3 RID: 5795
	private static Selectable.eBroadPhasePriorityCatagory[] _priorityOrderSocialSpace = new Selectable.eBroadPhasePriorityCatagory[]
	{
		Selectable.eBroadPhasePriorityCatagory.Other,
		Selectable.eBroadPhasePriorityCatagory.Interactable,
		Selectable.eBroadPhasePriorityCatagory.NPC,
		Selectable.eBroadPhasePriorityCatagory.Enemy
	};

	// Token: 0x040016A4 RID: 5796
	private static Selectable.eBroadPhasePriorityCatagory[] _priorityOrderAttackEnabled = new Selectable.eBroadPhasePriorityCatagory[]
	{
		Selectable.eBroadPhasePriorityCatagory.Other,
		Selectable.eBroadPhasePriorityCatagory.Interactable,
		Selectable.eBroadPhasePriorityCatagory.NPC,
		Selectable.eBroadPhasePriorityCatagory.Enemy,
		Selectable.eBroadPhasePriorityCatagory.Player
	};

	// Token: 0x040016A5 RID: 5797
	private static Selectable.eBroadPhasePriorityCatagory[] _priorityOrder = new Selectable.eBroadPhasePriorityCatagory[]
	{
		Selectable.eBroadPhasePriorityCatagory.Enemy,
		Selectable.eBroadPhasePriorityCatagory.Other,
		Selectable.eBroadPhasePriorityCatagory.Interactable,
		Selectable.eBroadPhasePriorityCatagory.NPC,
		Selectable.eBroadPhasePriorityCatagory.Player
	};

	// Token: 0x02000345 RID: 837
	private enum eBroadPhasePriorityCatagory
	{
		// Token: 0x040016A7 RID: 5799
		Other,
		// Token: 0x040016A8 RID: 5800
		Interactable,
		// Token: 0x040016A9 RID: 5801
		NPC,
		// Token: 0x040016AA RID: 5802
		Enemy,
		// Token: 0x040016AB RID: 5803
		Player,
		// Token: 0x040016AC RID: 5804
		NumCatagories
	}
}
