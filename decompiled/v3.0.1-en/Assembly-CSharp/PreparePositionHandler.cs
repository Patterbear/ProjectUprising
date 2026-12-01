using System;
using UnityEngine;

// Token: 0x02000646 RID: 1606
[AbilityPreparationHandler(eAbilityPreparationHandlers.Position)]
public class PreparePositionHandler : AbilityPreparationHandler
{
	// Token: 0x06003309 RID: 13065 RVA: 0x00122980 File Offset: 0x00120B80
	public PreparePositionHandler(AbilityHandlerContext context) : base(context)
	{
		this._locomotionComp = context.controller.GetComponent<LocomotionComponentAPP>();
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x0012299C File Offset: 0x00120B9C
	public override void OnUpdate()
	{
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x001229A0 File Offset: 0x00120BA0
	public override void Prepare()
	{
		EventManager.instance.AddListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnTargetReached), 0);
		LocomotionComponentAPP locomotionComp = this._locomotionComp;
		locomotionComp.onStop = (LocomotionComponentAPP.OnStopDelegate)Delegate.Combine(locomotionComp.onStop, new LocomotionComponentAPP.OnStopDelegate(this.OnStop));
		AbilityHandlerContext abilityHandlerContext = default(AbilityHandlerContext);
		abilityHandlerContext.action = null;
		abilityHandlerContext.controller = this._context.controller;
		abilityHandlerContext.target = this._context.target;
		abilityHandlerContext.targetPosition = this._context.targetPosition;
		eAbilityTargetHandlers targetHandlerType = base.Action.targetHandlerType;
		AbilityTargetHandler abilityTargetHandler = (AbilityTargetHandler)targetHandlerType.GetAssociatedType().GetConstructor(new Type[]
		{
			typeof(AbilityHandlerContext)
		}).Invoke(new object[]
		{
			abilityHandlerContext
		});
		this._targetPosition = abilityTargetHandler.GetTargetPosition();
		((EnemyController)this._context.controller).MoveToPosition(new Vector3?(this._targetPosition), true, false);
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x00122AA4 File Offset: 0x00120CA4
	private void OnTargetReached(PathTargetReachedEvent e)
	{
		if (e.pather == this._context.controller.gameObject)
		{
			EventManager.instance.RemoveListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnTargetReached));
			this.OnStop();
		}
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x00122AF0 File Offset: 0x00120CF0
	private void OnStop()
	{
		LocomotionComponentAPP locomotionComp = this._locomotionComp;
		locomotionComp.onStop = (LocomotionComponentAPP.OnStopDelegate)Delegate.Remove(locomotionComp.onStop, new LocomotionComponentAPP.OnStopDelegate(this.OnStop));
		if (this.OnPreparationOver != null)
		{
			this.OnPreparationOver();
		}
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x00122B30 File Offset: 0x00120D30
	public override void OnAbilityFired()
	{
	}

	// Token: 0x04003B08 RID: 15112
	private Vector3 _targetPosition;

	// Token: 0x04003B09 RID: 15113
	private LocomotionComponentAPP _locomotionComp;
}
