using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;

// Token: 0x0200064D RID: 1613
[ActionCategory("Fusion AI")]
public class FUSION_CheckAbility : FUSION_AIAction
{
	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x0600332F RID: 13103 RVA: 0x001231E4 File Offset: 0x001213E4
	public Ability[] Abilities
	{
		get
		{
			return this._abilities;
		}
	}

	// Token: 0x06003330 RID: 13104 RVA: 0x001231EC File Offset: 0x001213EC
	public override void OnEnter()
	{
		base.OnEnter();
		if (this._abilityComp == null)
		{
			this._abilityComp = base.Owner.GetComponent<AbilityComponent>();
		}
		((EnemyController)this._controller).SelectedAbility = null;
		if (this._abilityComp != null && this._abilities == null)
		{
			List<Ability> list = new List<Ability>();
			for (int i = 0; i < this.abilityModels.Length; i++)
			{
				Ability ability = this._abilityComp.FindAbility(this.abilityModels[i].abilityName);
				if (ability != null)
				{
					list.Add(ability);
				}
			}
			this._abilities = list.ToArray();
		}
		if (this._abilities.Length == 0)
		{
			base.Finish();
			return;
		}
		AbilityHandlerContext currentContext = this.GetCurrentContext();
		if (this._selectionHandler == null && this.selectionHandlerType != eAbilitySelectionHandlers.None)
		{
			this._selectionHandler = (AbilitySelectionHandler)this.selectionHandlerType.GetAssociatedType().GetConstructor(new Type[]
			{
				typeof(AbilityHandlerContext)
			}).Invoke(new object[]
			{
				currentContext
			});
		}
		if (this._activeAvailabilityHandlers == null)
		{
			List<AbilityAvailabilityHandler> list2 = new List<AbilityAvailabilityHandler>();
			eAbilityAvailabilityHandlers[] array = (eAbilityAvailabilityHandlers[])Enum.GetValues(typeof(eAbilityAvailabilityHandlers));
			for (int j = 0; j < array.Length; j++)
			{
				if ((this.availabilityHandlerType & array[j]) != (eAbilityAvailabilityHandlers)0)
				{
					list2.Add((AbilityAvailabilityHandler)array[j].GetAssociatedType().GetConstructor(new Type[]
					{
						typeof(AbilityHandlerContext)
					}).Invoke(new object[]
					{
						currentContext
					}));
				}
			}
			this._activeAvailabilityHandlers = list2.ToArray();
		}
	}

	// Token: 0x06003331 RID: 13105 RVA: 0x001233B4 File Offset: 0x001215B4
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._selectionHandler != null)
		{
			this._selectionHandler.OnUpdate();
		}
		for (int i = 0; i < this._activeAvailabilityHandlers.Length; i++)
		{
			this._activeAvailabilityHandlers[i].OnUpdate();
		}
		Ability ability = (this._selectionHandler != null) ? this._selectionHandler.Select() : this._abilities[0];
		if (ability.IsAvailable() == Ability.eCastResult.ReadyToCast && this.CheckHandlers())
		{
			((EnemyController)this._controller).SelectedAbility = ability;
			base.Fsm.Event(this.onAbilityReady);
			if (this._selectionHandler != null)
			{
				this._selectionHandler.OnAbilityFired();
			}
			for (int j = 0; j < this._activeAvailabilityHandlers.Length; j++)
			{
				this._activeAvailabilityHandlers[j].OnAbilityFired();
			}
		}
	}

	// Token: 0x06003332 RID: 13106 RVA: 0x0012349C File Offset: 0x0012169C
	private bool CheckHandlers()
	{
		for (int i = 0; i < this._activeAvailabilityHandlers.Length; i++)
		{
			if (!this._activeAvailabilityHandlers[i].ShouldFireAbility())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003333 RID: 13107 RVA: 0x001234D8 File Offset: 0x001216D8
	private AbilityHandlerContext GetCurrentContext()
	{
		return new AbilityHandlerContext
		{
			controller = this._controller,
			target = this._aiTarget.Value,
			action = this
		};
	}

	// Token: 0x04003B1A RID: 15130
	public AbilityModel[] abilityModels;

	// Token: 0x04003B1B RID: 15131
	public eAbilitySelectionHandlers selectionHandlerType;

	// Token: 0x04003B1C RID: 15132
	public eAbilityAvailabilityHandlers availabilityHandlerType;

	// Token: 0x04003B1D RID: 15133
	public float minTimeBetweenAbilities = 10f;

	// Token: 0x04003B1E RID: 15134
	public float maxTimeBetweenAbilities = 20f;

	// Token: 0x04003B1F RID: 15135
	public float minDistance;

	// Token: 0x04003B20 RID: 15136
	public float maxDistance = 3f;

	// Token: 0x04003B21 RID: 15137
	public float minStartingBufferTime = 2f;

	// Token: 0x04003B22 RID: 15138
	public float maxStartingBufferTime = 5f;

	// Token: 0x04003B23 RID: 15139
	public int minAttackCount = 3;

	// Token: 0x04003B24 RID: 15140
	public int maxAttackCount = 5;

	// Token: 0x04003B25 RID: 15141
	public FsmEvent onAbilityReady;

	// Token: 0x04003B26 RID: 15142
	private AbilitySelectionHandler _selectionHandler;

	// Token: 0x04003B27 RID: 15143
	private AbilityAvailabilityHandler[] _activeAvailabilityHandlers;

	// Token: 0x04003B28 RID: 15144
	private Ability[] _abilities;

	// Token: 0x04003B29 RID: 15145
	private AbilityComponent _abilityComp;
}
