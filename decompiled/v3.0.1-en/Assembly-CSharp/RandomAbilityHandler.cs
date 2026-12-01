using System;
using UnityEngine;

// Token: 0x02000647 RID: 1607
[AbilitySelectionHandler(eAbilitySelectionHandlers.Random)]
public class RandomAbilityHandler : AbilitySelectionHandler
{
	// Token: 0x0600330F RID: 13071 RVA: 0x00122B34 File Offset: 0x00120D34
	public RandomAbilityHandler(AbilityHandlerContext context) : base(context)
	{
		this._choices = base.Action.Abilities;
		this.ChooseAbility();
	}

	// Token: 0x06003310 RID: 13072 RVA: 0x00122B54 File Offset: 0x00120D54
	public override Ability Select()
	{
		return this._currentlySelectedAbility;
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x00122B5C File Offset: 0x00120D5C
	public override void OnUpdate()
	{
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x00122B60 File Offset: 0x00120D60
	public override void OnAbilityFired()
	{
		this.ChooseAbility();
	}

	// Token: 0x06003313 RID: 13075 RVA: 0x00122B68 File Offset: 0x00120D68
	private void ChooseAbility()
	{
		if (this._choices != null && this._choices.Length > 0)
		{
			this._currentlySelectedAbility = this._choices[UnityEngine.Random.Range(0, this._choices.Length)];
		}
	}

	// Token: 0x04003B0A RID: 15114
	private Ability[] _choices;

	// Token: 0x04003B0B RID: 15115
	private Ability _currentlySelectedAbility;
}
