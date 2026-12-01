using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002DD RID: 733
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionHeadLookAt : DialogueActionBase
{
	// Token: 0x0600186B RID: 6251 RVA: 0x000A90F8 File Offset: 0x000A72F8
	public override string GetDescriptionText()
	{
		string text = "null";
		string text2 = string.Empty;
		string text3 = "null";
		string text4 = string.Empty;
		if (this.headLookAt != null)
		{
			text = ((!(this.headLookAt.characterToOrient != null)) ? "null" : this.headLookAt.characterToOrient.GetName());
			text2 = this.headLookAt.characterToOrientConversationTag.ToString();
			text3 = ((!(this.headLookAt.characterToLookAt != null)) ? "null" : this.headLookAt.characterToLookAt.GetName());
			text4 = this.headLookAt.characterToLookAtConversationTag.ToString();
		}
		return string.Format("Head Look At character: {0} [{1}] looking at {2} [{3}]", new object[]
		{
			text,
			text2,
			text3,
			text4
		});
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x000A91D8 File Offset: 0x000A73D8
	public override Color GetBackgroundColor()
	{
		return DialogueActionHeadLookAt._actionHeadLookAt;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x000A91E0 File Offset: 0x000A73E0
	public override void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
		if (charactersOut == null)
		{
			base.CharactersUsed(charactersOut);
		}
		else
		{
			if (this.headLookAt.characterToLookAt != null)
			{
				charactersOut.Add(this.headLookAt.characterToLookAt);
			}
			if (this.headLookAt.characterToOrient != null)
			{
				charactersOut.Add(this.headLookAt.characterToOrient);
			}
		}
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x000A9250 File Offset: 0x000A7450
	protected override void Execute()
	{
		this.headLookAt.Execute();
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x000A9260 File Offset: 0x000A7460
	public override void Update()
	{
		this.headLookAt.Update();
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x000A9270 File Offset: 0x000A7470
	protected override void Stop()
	{
		this.headLookAt.Stop();
	}

	// Token: 0x040013A1 RID: 5025
	private static readonly Color _actionHeadLookAt = new Color(1f, 0.537f, 0.875f);

	// Token: 0x040013A2 RID: 5026
	public DialogueActionHeadLookAt.HeadLookAtAction headLookAt = new DialogueActionHeadLookAt.HeadLookAtAction();

	// Token: 0x020002DE RID: 734
	[Serializable]
	public class HeadLookAtAction
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000A929C File Offset: 0x000A749C
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x000A92A4 File Offset: 0x000A74A4
		[HideInInspector]
		public bool IsExpanded { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000A92B0 File Offset: 0x000A74B0
		private Transform toLookAtTransform
		{
			get
			{
				if (this._toLookAtTransform == null)
				{
					if (this.characterToLookAt != null)
					{
						GameObject gameObject = CharacterComponent.FindCharacter(this.characterToLookAt, this.characterToLookAtConversationTag);
						if (gameObject != null)
						{
							Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
							this._toLookAtTransform = componentInChildren.transform.FindChild(this.targetBone.ToString());
							if (this._toLookAtTransform == null)
							{
								this._toLookAtTransform = componentInChildren.transform.FindChild(this.targetBone.SkeletonPath());
								if (this._toLookAtTransform == null)
								{
									this._toLookAtTransform = gameObject.transform;
								}
							}
						}
					}
					else if (!string.IsNullOrEmpty(this.targetToLookAtName))
					{
						this._toLookAtTransform = HeadLookAtTarget.FindByName(this.targetToLookAtName).transform;
						if (null == this._toLookAtTransform)
						{
							DebugSystem.LogError("HeadLookAtAction.toLookAtTransform._set: Couldn't find targetToLookAtName");
						}
					}
					else
					{
						DebugSystem.LogError("HeadLookAtAction: No valid target provided");
					}
				}
				return this._toLookAtTransform;
			}
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x000A93CC File Offset: 0x000A75CC
		public void Execute()
		{
			if (this.characterToOrient != null)
			{
				GameObject gameObject = CharacterComponent.FindCharacter(this.characterToOrient, this.characterToOrientConversationTag);
				if (gameObject != null)
				{
					this._characterToOrientLookAtController = gameObject.GetComponentInChildren<HeadLookAtController>();
					this._characterToOrientLookAtController.EnableLookAt = true;
					this._characterToOrientLookAtController.SetHeadLookAtAction(this);
					this._characterToOrientLookAtController.SetLookAtTarget(this.toLookAtTransform, this.targetOffset);
				}
			}
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000A9444 File Offset: 0x000A7644
		public void Update()
		{
			if (this._characterToOrientLookAtController != null)
			{
				this._characterToOrientLookAtController.SetLookAtTarget(this.toLookAtTransform, this.targetOffset);
			}
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000A947C File Offset: 0x000A767C
		public void Stop()
		{
			if (this._characterToOrientLookAtController != null)
			{
				this._characterToOrientLookAtController.SetHeadLookAtAction(null);
				this._characterToOrientLookAtController.SetLookAtTarget(null, default(Vector3));
			}
			this._toLookAtTransform = null;
			this._characterToOrientLookAtController = null;
		}

		// Token: 0x040013A3 RID: 5027
		public CharacterModel characterToOrient;

		// Token: 0x040013A4 RID: 5028
		public SpawnerLocationComponent.eConversationTag characterToOrientConversationTag;

		// Token: 0x040013A5 RID: 5029
		public CharacterModel characterToLookAt;

		// Token: 0x040013A6 RID: 5030
		public SpawnerLocationComponent.eConversationTag characterToLookAtConversationTag;

		// Token: 0x040013A7 RID: 5031
		public eSkeletonBone targetBone = eSkeletonBone.Neck;

		// Token: 0x040013A8 RID: 5032
		public string targetToLookAtName;

		// Token: 0x040013A9 RID: 5033
		public Vector3 targetOffset;

		// Token: 0x040013AA RID: 5034
		public bool overrideAngularSpeed;

		// Token: 0x040013AB RID: 5035
		public float angularSpeed = 6.5f;

		// Token: 0x040013AC RID: 5036
		private HeadLookAtController _characterToOrientLookAtController;

		// Token: 0x040013AD RID: 5037
		private Transform _toLookAtTransform;
	}
}
