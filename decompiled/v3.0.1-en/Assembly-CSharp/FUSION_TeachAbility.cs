using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006BF RID: 1727
[ActionCategory("Fusion")]
[HutongGames.PlayMaker.Tooltip("Enables the gesture if it is disabled.")]
public class FUSION_TeachAbility : FsmStateAction
{
	// Token: 0x06003469 RID: 13417 RVA: 0x00128538 File Offset: 0x00126738
	public override void OnEnter()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (null != gameObject)
		{
			this._abilityComponent = gameObject.GetComponent<AbilityComponent>();
			this._abilityComponent.SetGestureEnabled(this.slot, true);
			this._abilityComponent.SetAbilitiesEnabled(true);
			if (null != this._abilityComponent)
			{
				this._ability = this._abilityComponent.GetAbilityInSlot(this.slot);
				if (this._ability == null)
				{
					Debug.LogError("FUSION_TeachAbility: No ability found for gesture " + this.slot.ToString());
					base.Finish();
					return;
				}
				this.TeachPractice();
			}
		}
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x001285E0 File Offset: 0x001267E0
	private void TeachPractice()
	{
		if (!this.waitUntilAbilityFires.Value)
		{
			base.Finish();
			return;
		}
		EventManager.instance.AddListener<OnAbilityEvent>(new EventManager.EventDelegate<OnAbilityEvent>(this.OnAbility), 0);
		if (this.slot == eSlotNumber.Charge)
		{
			this._teachVFX = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_FX_FTE_Hand", UIHierarchyHelper.eUIType.Dynamic, null, false);
			this._teachVFX.AddComponent<UnitHUD>().target = PlayerManager.LocalPlayerGameObject().transform;
		}
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x00128664 File Offset: 0x00126864
	private void OnAbility(OnAbilityEvent evt)
	{
		if (evt.ability == this._ability)
		{
			EventManager.instance.RemoveListener<OnAbilityEvent>(new EventManager.EventDelegate<OnAbilityEvent>(this.OnAbility));
			if (this._teachVFX != null)
			{
				UnityEngine.Object.Destroy(this._teachVFX);
			}
			this._abilityComponent.SetUIEnabled(this.slot, true);
			this._abilityComponent.FlourishAbilityButton(this._ability.Index);
			base.Finish();
		}
	}

	// Token: 0x04003C7A RID: 15482
	public eSlotNumber slot;

	// Token: 0x04003C7B RID: 15483
	public FsmBool waitUntilAbilityFires;

	// Token: 0x04003C7C RID: 15484
	private Ability _ability;

	// Token: 0x04003C7D RID: 15485
	private AbilityComponent _abilityComponent;

	// Token: 0x04003C7E RID: 15486
	private GameObject _teachVFX;
}
