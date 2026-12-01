using System;
using UnityEngine;

// Token: 0x020002DB RID: 731
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionFacing : DialogueActionBase
{
	// Token: 0x06001859 RID: 6233 RVA: 0x000A8D90 File Offset: 0x000A6F90
	public override string GetDescriptionText()
	{
		string arg = "null";
		string arg2 = string.Empty;
		if (this.facing != null)
		{
			arg = ((!(this.facing.characterToOrient != null)) ? "null" : this.facing.characterToOrient.GetName());
			arg2 = this.facing.characterToOrientConversationTag.ToString();
		}
		return string.Format("Facing Action for character: {0} [{1}]", arg, arg2);
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x000A8E08 File Offset: 0x000A7008
	public override Color GetBackgroundColor()
	{
		return DialogueActionFacing._actionFacing;
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x000A8E10 File Offset: 0x000A7010
	protected override void Execute()
	{
		this.facing.Execute();
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x000A8E20 File Offset: 0x000A7020
	public override void Update()
	{
		this.facing.Update();
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x000A8E30 File Offset: 0x000A7030
	protected override void Stop()
	{
		this.facing.Stop();
	}

	// Token: 0x04001391 RID: 5009
	private static readonly Color _actionFacing = new Color(1f, 0.549f, 0f);

	// Token: 0x04001392 RID: 5010
	public DialogueActionFacing.FacingAction facing = new DialogueActionFacing.FacingAction();

	// Token: 0x020002DC RID: 732
	[Serializable]
	public class FacingAction
	{
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x000A8E7C File Offset: 0x000A707C
		// (set) Token: 0x06001860 RID: 6240 RVA: 0x000A8E84 File Offset: 0x000A7084
		public bool IsExpanded { get; set; }

		// Token: 0x06001861 RID: 6241 RVA: 0x000A8E90 File Offset: 0x000A7090
		public void Execute()
		{
			this._controllerToOrient = null;
			this.CasheRotationController();
			this.CacheLookAt();
			RotationOverrideData overrideData = this.GetOverrideData();
			if (this._controllerToOrient != null && overrideData != null)
			{
				this._controllerToOrient.SetRotationOverride(overrideData);
			}
			this.OrientCharacterFacing(true);
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000A8EE4 File Offset: 0x000A70E4
		public void Update()
		{
			this.OrientCharacterFacing(false);
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000A8EF0 File Offset: 0x000A70F0
		public void Stop()
		{
			if (null != this._controllerToOrient)
			{
				this._controllerToOrient.SetRotationOverride(null);
				this._controllerToOrient = null;
			}
			this._lookAt = null;
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000A8F20 File Offset: 0x000A7120
		private void OrientCharacterFacing(bool isStart)
		{
			if (null != this._controllerToOrient)
			{
				GameObject gameObject = (!this.lookAtCamera) ? this._lookAt : PlayerCameraComponent.Instance.gameObject;
				Vector3 vector = Vector3.forward;
				if (null != gameObject)
				{
					vector = gameObject.transform.position - this._controllerToOrient.transform.position;
				}
				if (GameUtils.NormalizeXZ(ref vector))
				{
					vector = Quaternion.Euler(0f, this.yawOffsetDegrees, 0f) * vector;
					Interaction activeInteraction = Dialogue.GetActiveInteraction();
					if (activeInteraction != null)
					{
						activeInteraction.LockCharacterRotation(this._controllerToOrient, this._controllerToOrient.transform.position + vector, isStart);
					}
				}
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000A8FEC File Offset: 0x000A71EC
		private RotationOverrideData GetOverrideData()
		{
			if (this.overrideRot)
			{
				return (!this.overrideTime) ? this.speedOverrideData : this.timeOverrideData;
			}
			return null;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x000A9018 File Offset: 0x000A7218
		private bool IsOverridingRotationTime()
		{
			return this.overrideRot && this.overrideTime;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x000A9030 File Offset: 0x000A7230
		private void CasheRotationController()
		{
			if (this.characterToOrient != null && this._controllerToOrient == null)
			{
				GameObject gameObject = CharacterComponent.FindCharacter(this.characterToOrient, this.characterToOrientConversationTag);
				if (gameObject != null)
				{
					this._controllerToOrient = gameObject.GetComponent<RotationController>();
				}
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x000A908C File Offset: 0x000A728C
		private void CacheLookAt()
		{
			if (this.characterToLookAt != null && this._lookAt == null)
			{
				this._lookAt = CharacterComponent.FindCharacter(this.characterToLookAt, this.characterToLookAtConversationTag);
			}
		}

		// Token: 0x04001393 RID: 5011
		public CharacterModel characterToOrient;

		// Token: 0x04001394 RID: 5012
		public SpawnerLocationComponent.eConversationTag characterToOrientConversationTag;

		// Token: 0x04001395 RID: 5013
		public CharacterModel characterToLookAt;

		// Token: 0x04001396 RID: 5014
		public SpawnerLocationComponent.eConversationTag characterToLookAtConversationTag;

		// Token: 0x04001397 RID: 5015
		public float yawOffsetDegrees;

		// Token: 0x04001398 RID: 5016
		public bool lookAtCamera;

		// Token: 0x04001399 RID: 5017
		public bool overrideRot;

		// Token: 0x0400139A RID: 5018
		public float rotRate = 1f;

		// Token: 0x0400139B RID: 5019
		public bool overrideTime = true;

		// Token: 0x0400139C RID: 5020
		public SpeedRotationOverrideData speedOverrideData = new SpeedRotationOverrideData();

		// Token: 0x0400139D RID: 5021
		public TimeRotationOverrideData timeOverrideData = new TimeRotationOverrideData();

		// Token: 0x0400139E RID: 5022
		private RotationController _controllerToOrient;

		// Token: 0x0400139F RID: 5023
		private GameObject _lookAt;
	}
}
