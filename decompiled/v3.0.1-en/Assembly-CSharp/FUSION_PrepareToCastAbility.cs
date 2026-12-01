using System;
using HutongGames.PlayMaker;

// Token: 0x02000654 RID: 1620
[ActionCategory("Fusion AI")]
public class FUSION_PrepareToCastAbility : FUSION_AIAction
{
	// Token: 0x0600334D RID: 13133 RVA: 0x001241FC File Offset: 0x001223FC
	public override void OnEnter()
	{
		base.OnEnter();
		AbilityHandlerContext currentContext = this.GetCurrentContext();
		if (this._prepHandler == null)
		{
			this._prepHandler = (AbilityPreparationHandler)this.handlerType.GetAssociatedType().GetConstructor(new Type[]
			{
				typeof(AbilityHandlerContext)
			}).Invoke(new object[]
			{
				currentContext
			});
		}
		this._prepHandler.OnPreparationOver = new Action(this.OnPreparationOver);
		this._prepHandler.Prepare();
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x00124288 File Offset: 0x00122488
	public override void OnUpdate()
	{
		base.OnUpdate();
		this._prepHandler.OnUpdate();
	}

	// Token: 0x0600334F RID: 13135 RVA: 0x0012429C File Offset: 0x0012249C
	private void OnPreparationOver()
	{
		this._prepHandler.OnAbilityFired();
		base.Finish();
	}

	// Token: 0x06003350 RID: 13136 RVA: 0x001242B0 File Offset: 0x001224B0
	private AbilityHandlerContext GetCurrentContext()
	{
		return new AbilityHandlerContext
		{
			controller = this._controller,
			target = this._aiTarget.Value,
			action = this
		};
	}

	// Token: 0x04003B45 RID: 15173
	public eAbilityPreparationHandlers handlerType;

	// Token: 0x04003B46 RID: 15174
	public eAbilityTargetHandlers targetHandlerType;

	// Token: 0x04003B47 RID: 15175
	private AbilityPreparationHandler _prepHandler;
}
