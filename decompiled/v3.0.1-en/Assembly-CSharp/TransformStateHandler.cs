using System;

// Token: 0x02000275 RID: 629
[CharacterStateHandler(eCharacterState.Transform)]
public class TransformStateHandler : CharacterStateHandler
{
	// Token: 0x170002EE RID: 750
	// (get) Token: 0x0600145C RID: 5212 RVA: 0x00095C84 File Offset: 0x00093E84
	public bool IsAnimationCompleted
	{
		get
		{
			return this._isAnimationCompleted;
		}
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x00095C8C File Offset: 0x00093E8C
	protected override void Reset()
	{
		base.Reset();
		this._isAnimationCompleted = false;
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x00095C9C File Offset: 0x00093E9C
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		base.SetDesiredAnimationState(eCharacterStateCommand.Transform);
		this._isAnimationCompleted = false;
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x00095CB4 File Offset: 0x00093EB4
	public override void Update()
	{
		base.Update();
		bool flag = base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Transform
		});
		if (flag && base.AnimController.HasAnimationFinished(0))
		{
			this._isAnimationCompleted = true;
		}
	}

	// Token: 0x0400111C RID: 4380
	private bool _isAnimationCompleted;
}
