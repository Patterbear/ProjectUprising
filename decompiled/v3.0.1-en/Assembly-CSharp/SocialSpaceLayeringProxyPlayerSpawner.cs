using System;
using EB.Replication;
using UnityEngine;

// Token: 0x02000351 RID: 849
public class SocialSpaceLayeringProxyPlayerSpawner : SocialSpaceLayeringSpawner
{
	// Token: 0x06001D0D RID: 7437 RVA: 0x000C2604 File Offset: 0x000C0804
	public override void PreSpawn()
	{
		if (null != this.fallBackSpawner)
		{
			this.fallBackSpawner.IsFallbackSpawner = true;
		}
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x000C2624 File Offset: 0x000C0824
	protected override void SpawnInternal()
	{
		if (!Manager.IsLocalGame)
		{
			return;
		}
		this._spawned = OverworldInfoHandler.Instance.Spawn(base.transform.position, base.transform.rotation);
		if (null != this._spawned)
		{
			this._animator = this._spawned.GetComponentInChildren<Animator>();
		}
		else if (null != this.fallBackSpawner)
		{
			this.fallBackSpawner.FallbackSpawn();
		}
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x000C26A8 File Offset: 0x000C08A8
	public override bool HasSpawningCompleted()
	{
		if (null != this._spawned && null != this._animator)
		{
			if (null == this._swapSys)
			{
				if (!AnimationController.IsAnimationPlaying(this._animator, 0))
				{
					return false;
				}
				this.SwapAnimation(this._spawned);
			}
			if (null != this._swapSys && !this._swapSys.IsOverrideAnimationReady("Player_Anim_Idle_Relaxed", this._clipRef))
			{
				return false;
			}
		}
		this._clipRef = null;
		this._swapSys = null;
		this._spawned = null;
		this._animator = null;
		return true;
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x000C2754 File Offset: 0x000C0954
	private void SwapAnimation(GameObject spawnedProxyPlayer)
	{
		PlayerProxyController component = spawnedProxyPlayer.GetComponent<PlayerProxyController>();
		if (null != component)
		{
			this._clipRef = ((component.PlayerInfo.Gender != eGender.Male) ? this.femaleCharacterAnim : this.maleCharacterAnim);
			AnimationClip animationClip = (this._clipRef == null) ? null : (this._clipRef.Value as AnimationClip);
			if (null != animationClip)
			{
				this._swapSys = spawnedProxyPlayer.GetComponentInChildren<AnimationSwapSystem>();
				if (null != this._swapSys)
				{
					this._swapSys.SwapAnimation("Player_Anim_Idle_Relaxed", animationClip, this._clipRef.fileName);
				}
				else
				{
					this._clipRef.UnloadAsset();
				}
			}
		}
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x000C2814 File Offset: 0x000C0A14
	private void OnEnable()
	{
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000C2818 File Offset: 0x000C0A18
	private void OnDisable()
	{
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000C281C File Offset: 0x000C0A1C
	private void Start()
	{
		Renderer component = base.GetComponent<Renderer>();
		if (component)
		{
			component.enabled = false;
		}
	}

	// Token: 0x040016CB RID: 5835
	public SocialSpaceLayeringSpawner fallBackSpawner;

	// Token: 0x040016CC RID: 5836
	[ResourcesReference(typeof(AnimationClip), false)]
	public ResourcesReference maleCharacterAnim = new ResourcesReference();

	// Token: 0x040016CD RID: 5837
	[ResourcesReference(typeof(AnimationClip), false)]
	public ResourcesReference femaleCharacterAnim = new ResourcesReference();

	// Token: 0x040016CE RID: 5838
	private ResourcesReference _clipRef;

	// Token: 0x040016CF RID: 5839
	private Animator _animator;

	// Token: 0x040016D0 RID: 5840
	private AnimationSwapSystem _swapSys;

	// Token: 0x040016D1 RID: 5841
	private GameObject _spawned;
}
