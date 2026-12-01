using System;
using System.Text;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000649 RID: 1609
public abstract class FUSION_AIAction : FUSION_EventListener<TargetChangedEvent>, FUSION_AIDebug.IAIDebug
{
	// Token: 0x0600331A RID: 13082 RVA: 0x00122C24 File Offset: 0x00120E24
	public override void Awake()
	{
		base.Awake();
		this.ignoreRelevance = false;
		if (Application.isPlaying)
		{
			this._aiTarget = (FsmGameObject)base.Fsm.Variables.FindVariable("AITarget");
		}
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x00122C68 File Offset: 0x00120E68
	public override void OnEnter()
	{
		base.OnEnter();
		this._controller = base.Owner.GetComponent<Controller>();
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x00122C84 File Offset: 0x00120E84
	public override void OnExit()
	{
		base.OnExit();
		base.State.Description = string.Empty;
	}

	// Token: 0x0600331D RID: 13085 RVA: 0x00122C9C File Offset: 0x00120E9C
	protected override void OnEventReceived()
	{
		if (this._aiTarget.Value != this.evt.newTarget)
		{
			this._aiTarget.Value = this.evt.newTarget;
			this.OnTargetChanged();
		}
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x00122CE8 File Offset: 0x00120EE8
	protected virtual void OnTargetChanged()
	{
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x00122CEC File Offset: 0x00120EEC
	public virtual void GetDescriptionString(StringBuilder sb)
	{
		sb.Append("Target: " + ((!(this._aiTarget.Value == null)) ? this._aiTarget.Value.name : "None"));
	}

	// Token: 0x04003B0C RID: 15116
	public const string AITargetVariableName = "AITarget";

	// Token: 0x04003B0D RID: 15117
	protected FsmGameObject _aiTarget;

	// Token: 0x04003B0E RID: 15118
	protected Controller _controller;
}
