using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200069F RID: 1695
[ActionCategory("Fusion AI")]
public class FUSION_RotateTowards : FsmStateAction
{
	// Token: 0x0600340F RID: 13327 RVA: 0x00126E0C File Offset: 0x0012500C
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject gameObject = CharacterComponent.FindCharacter(CharacterCatalog.Instance.GetModel(this.characterToRotate), SpawnerLocationComponent.eConversationTag.None);
		if (null != gameObject)
		{
			this._rotation = gameObject.GetComponent<RotationController>();
		}
		else
		{
			this._rotation = base.Owner.GetComponent<RotationController>();
		}
		if (this._rotation == null)
		{
			base.Finish();
			return;
		}
		this.SendRotateCommand();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x06003410 RID: 13328 RVA: 0x00126E98 File Offset: 0x00125098
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (null != this._rotation && this.everyFrame.Value)
		{
			this.SendRotateCommand();
		}
		else
		{
			base.Finish();
		}
	}

	// Token: 0x06003411 RID: 13329 RVA: 0x00126EE0 File Offset: 0x001250E0
	private void SendRotateCommand()
	{
		if (!this._rotation.IsBeingExclusivlyRotated())
		{
			this._rotation.StartLookingAtPosition(new Vector3?((!(this.target.Value != null)) ? this.position.Value : this.target.Value.transform.position), RotationController.eRemovalStratagy.OnAlignment);
		}
	}

	// Token: 0x06003412 RID: 13330 RVA: 0x00126F4C File Offset: 0x0012514C
	public override void OnExit()
	{
		base.OnExit();
	}

	// Token: 0x04003C1F RID: 15391
	public FsmGameObject target;

	// Token: 0x04003C20 RID: 15392
	public FsmVector3 position;

	// Token: 0x04003C21 RID: 15393
	public FsmBool everyFrame;

	// Token: 0x04003C22 RID: 15394
	public int characterToRotate;

	// Token: 0x04003C23 RID: 15395
	private RotationController _rotation;
}
