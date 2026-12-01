using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006A2 RID: 1698
[ActionCategory("Fusion")]
public class FUSION_SetLevelSpecificPlayerAnimation : FsmStateAction
{
	// Token: 0x06003417 RID: 13335 RVA: 0x0012702C File Offset: 0x0012522C
	public static GameObject GetCharacter(bool player, GameObject targetGameObject)
	{
		if (player)
		{
			return PlayerManager.LocalPlayerGameObject();
		}
		if (null != targetGameObject)
		{
			return targetGameObject;
		}
		return PlayerManager.LocalPlayerGameObject();
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x00127050 File Offset: 0x00125250
	public override void OnEnter()
	{
		base.OnEnter();
		bool flag = false;
		GameObject character = FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject));
		if (null != character)
		{
			this.CacheClip(character);
			if (null != this._cachedAnimation)
			{
				AnimationSwapSystem animationSwapSystem = (!(null != character)) ? null : character.GetComponentInChildren<AnimationSwapSystem>();
				if (null != animationSwapSystem)
				{
					flag = true;
					animationSwapSystem.SetLevelSpecificSpecialAnimation(this._cachedAnimation, this._cachedAnimRef.fileName);
				}
			}
		}
		if (!flag && null != this._cachedAnimation)
		{
			this._cachedAnimRef.UnloadAsset();
		}
		base.Finish();
	}

	// Token: 0x06003419 RID: 13337 RVA: 0x0012710C File Offset: 0x0012530C
	public override void Awake()
	{
		base.Awake();
		this.CacheClip(FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject)));
	}

	// Token: 0x0600341A RID: 13338 RVA: 0x00127144 File Offset: 0x00125344
	public override void Init(FsmState state)
	{
		base.Init(state);
		this.CacheClip(FUSION_SetLevelSpecificPlayerAnimation.GetCharacter(this.useLocalPlayer, base.Fsm.GetOwnerDefaultTarget(this.characterGameObject)));
	}

	// Token: 0x0600341B RID: 13339 RVA: 0x0012717C File Offset: 0x0012537C
	private void CacheClip(GameObject targetGameObject)
	{
		if (this._cachedAnimRef == null || (this._cachedAnimRef != this.maleAnimRef && this._cachedAnimRef != this.femaleAnimRef && this._cachedAnimRef != this.NPCAnimRef))
		{
			if (this._cachedAnimRef != null)
			{
				this._cachedAnimRef.UnloadAsset();
			}
			this._cachedAnimRef = null;
			this._cachedAnimation = null;
		}
		if (null == this._cachedAnimation && null != targetGameObject)
		{
			PlayerController component = targetGameObject.GetComponent<PlayerController>();
			if (null != component)
			{
				eGender gender = component.Gender;
				if (gender != eGender.Male)
				{
					if (gender == eGender.Female)
					{
						this._cachedAnimation = ((this.femaleAnimRef == null) ? null : (this.femaleAnimRef.Value as AnimationClip));
						this._cachedAnimRef = this.femaleAnimRef;
					}
				}
				else
				{
					this._cachedAnimation = ((this.maleAnimRef == null) ? null : (this.maleAnimRef.Value as AnimationClip));
					this._cachedAnimRef = this.maleAnimRef;
				}
			}
			else
			{
				this._cachedAnimation = ((this.NPCAnimRef == null) ? null : (this.NPCAnimRef.Value as AnimationClip));
				this._cachedAnimRef = this.NPCAnimRef;
			}
		}
	}

	// Token: 0x04003C2A RID: 15402
	[RequiredField]
	public FsmOwnerDefault characterGameObject;

	// Token: 0x04003C2B RID: 15403
	public bool useLocalPlayer = true;

	// Token: 0x04003C2C RID: 15404
	public ResourcesReference maleAnimRef = new ResourcesReference();

	// Token: 0x04003C2D RID: 15405
	public ResourcesReference femaleAnimRef = new ResourcesReference();

	// Token: 0x04003C2E RID: 15406
	public ResourcesReference NPCAnimRef = new ResourcesReference();

	// Token: 0x04003C2F RID: 15407
	private AnimationClip _cachedAnimation;

	// Token: 0x04003C30 RID: 15408
	private ResourcesReference _cachedAnimRef;
}
