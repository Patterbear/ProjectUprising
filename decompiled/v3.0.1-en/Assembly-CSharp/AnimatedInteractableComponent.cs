using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class AnimatedInteractableComponent : InteractableComponent
{
	// Token: 0x06001547 RID: 5447 RVA: 0x0009BBE8 File Offset: 0x00099DE8
	public override void Awake()
	{
		base.Awake();
		this._animator = base.GetComponent<Animator>();
		this._triggerString = this.interactAnimation.ToString();
		string interactionPointsPrefab = this.GetInteractionPointsPrefab();
		this.interactionRange = 1f;
		if (!string.IsNullOrEmpty(interactionPointsPrefab))
		{
			foreach (Transform transform in this.interactionPoints)
			{
				if (transform != null && transform.gameObject != null)
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
			this.interactionPoints.Clear();
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(FusionLoader.Load<GameObject>("Anim/" + interactionPointsPrefab, eFileExtension.PREFAB), base.transform.position, base.transform.rotation);
			gameObject.transform.parent = base.transform;
			foreach (object obj in gameObject.transform)
			{
				Transform item = (Transform)obj;
				this.interactionPoints.Add(item);
			}
		}
		if (this.startEffect != 0)
		{
			this._startEffect = TrapEffectCatalog.Instance.GetModel(this.startEffect);
			if (this._startEffect != null)
			{
				this._startEffect.effect.Preload();
			}
		}
		if (this.hitEffect != 0)
		{
			this._hitEffect = TrapEffectCatalog.Instance.GetModel(this.hitEffect);
			if (this._hitEffect != null)
			{
				this._hitEffect.effect.Preload();
			}
		}
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0009BE0C File Offset: 0x0009A00C
	private void OnLevelStart(LevelStartEvent evt)
	{
		this.PreloadCustomAnimations();
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0009BE14 File Offset: 0x0009A014
	protected virtual void OnDestroy()
	{
		string interactionPointsPrefab = this.GetInteractionPointsPrefab();
		Assets.Unload("Anim/" + interactionPointsPrefab);
		if (this._cachedMaleClip != null)
		{
			Assets.Unload(this._cachedMaleClip);
		}
		if (this._cachedFemaleClip != null)
		{
			Assets.Unload(this._cachedFemaleClip);
		}
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x0009BE8C File Offset: 0x0009A08C
	public void Update()
	{
		if (this._waitingController != null && this._waitingController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Interact
		}))
		{
			if (null != this._animator)
			{
				this._animator.SetTrigger(this._triggerString);
				this._hasTriggeredAnimation = true;
			}
			this._waitingController = null;
		}
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x0009BEF8 File Offset: 0x0009A0F8
	public override void Interact(GameObject player)
	{
		this._isInteracting = true;
		this._currentPlayer = player;
		if (this.lockInput)
		{
			GameUtils.RestrictGameplayInteraction(true, true, false, true, false);
		}
		PlayerController component = player.GetComponent<PlayerController>();
		eGender gender = component.Gender;
		FusionAudio.eEvent eEvent = FusionAudio.eEvent.None;
		string text = null;
		if (this.interactAnimation == eInteractVariety.OpenChest)
		{
			eEvent = FusionAudio.eEvent.SFX_Interact_ChestOpen;
			text = "SFX_{0}_{1}_Interact_ChestOpen";
		}
		else if (this.interactAnimation == eInteractVariety.Digging)
		{
			text = "SFX_{0}_{1}_Interact_Dig";
		}
		if (text != null)
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			eClass characterClass = currentCharacter.GeneralRecord.characterClass;
			text = string.Format(text, characterClass.ToString(), gender.ToString());
		}
		if (eEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(eEvent, player);
		}
		if (!string.IsNullOrEmpty(text))
		{
			FusionAudio.PostEventStr(text, player, true);
		}
		Transform closestInteractionPointTransform = base.GetClosestInteractionPointTransform(player.transform.position);
		base.StartCoroutine(this.LerpToInteractionPoint(player, player.transform.position, closestInteractionPointTransform.position));
		if (this.rotationType == AnimatedInteractableComponent.eRotationType.UseLocatorRotation)
		{
			player.transform.rotation = closestInteractionPointTransform.rotation;
		}
		else
		{
			Vector3 forward = Vector3.zero;
			if (base.transform != closestInteractionPointTransform)
			{
				forward = base.transform.position - closestInteractionPointTransform.position;
			}
			else
			{
				forward = base.transform.position - player.transform.position;
			}
			if (GameUtils.NormalizeXZ(ref forward))
			{
				player.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
			}
		}
		RotationController component2 = player.GetComponent<RotationController>();
		if (null != component2)
		{
			component2.StartLookingAtPosition(null, RotationController.eRemovalStratagy.OnAlignment);
		}
		if (this.interactAnimation == eInteractVariety.Custom)
		{
			AnimationSwapSystem componentInChildren = player.GetComponentInChildren<AnimationSwapSystem>();
			if (componentInChildren != null)
			{
				componentInChildren.SetCustomInteractAnimation(this.GetClipForGender(gender));
			}
		}
		if (this.holsterWeapon)
		{
			WeaponController componentInChildren2 = player.GetComponentInChildren<WeaponController>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.WeaponSpecialOff(false);
			}
			Holstering componentInChildren3 = player.GetComponentInChildren<Holstering>();
			if (componentInChildren3 != null)
			{
				componentInChildren3.Holster();
			}
		}
		CharacterComponent component3 = player.GetComponent<CharacterComponent>();
		component3.Interact(this);
		this._waitingController = component3.AnimController;
		this.CastEffect(player, this._startEffect);
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x0009C15C File Offset: 0x0009A35C
	public virtual bool CanBeCancelled()
	{
		return false;
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x0009C160 File Offset: 0x0009A360
	public virtual void FinishInteract()
	{
		if (this._isInteracting)
		{
			this._isInteracting = false;
			if (this.lockInput)
			{
				GameUtils.RestrictGameplayInteraction(false, false, false, false, false);
			}
			if (null != this._animator && !this._hasTriggeredAnimation)
			{
				this._animator.SetTrigger(this._triggerString);
			}
			this._hasTriggeredAnimation = false;
			this.CastEffect(this._currentPlayer, this._hitEffect);
			base.FinishInteractInternal(this._currentPlayer);
		}
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x0009C1E8 File Offset: 0x0009A3E8
	public void OnInteractAnimationEnded()
	{
		if (this.holsterWeapon)
		{
			Holstering componentInChildren = this._currentPlayer.GetComponentInChildren<Holstering>();
			if (componentInChildren != null)
			{
				componentInChildren.Unholster();
			}
			WeaponController componentInChildren2 = this._currentPlayer.GetComponentInChildren<WeaponController>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.WeaponSpecialOn(false);
			}
		}
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x0009C240 File Offset: 0x0009A440
	public virtual void CancelInteract()
	{
		if (this._isInteracting && null != this._animator && this._animator.enabled && base.gameObject.activeInHierarchy)
		{
			this._isInteracting = false;
			this._animator.SetTrigger("Cancel");
		}
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x0009C2A0 File Offset: 0x0009A4A0
	public virtual float GetInteractVariety()
	{
		return (float)this.interactAnimation;
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x0009C2AC File Offset: 0x0009A4AC
	protected virtual string GetInteractionPointsPrefab()
	{
		eInteractVariety eInteractVariety = this.interactAnimation;
		if (eInteractVariety != eInteractVariety.OpenChest)
		{
			return string.Empty;
		}
		return "Prop_Chest_Locators";
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0009C2D8 File Offset: 0x0009A4D8
	private IEnumerator LerpToInteractionPoint(GameObject player, Vector3 startPosition, Vector3 targetPosition)
	{
		float timePassed = 0f;
		while (timePassed < 0.25f)
		{
			timePassed += UnityEngine.Time.deltaTime;
			if (!(player != null) || !this._isInteracting)
			{
				yield break;
			}
			player.transform.position = Vector3.Lerp(startPosition, targetPosition, timePassed / 0.25f);
			yield return null;
		}
		player.transform.position = targetPosition;
		yield break;
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x0009C320 File Offset: 0x0009A520
	private void PreloadCustomAnimations()
	{
		if (this.interactAnimation == eInteractVariety.Custom)
		{
			foreach (PlayerController playerController in PlayerManager.sPlayerControllers)
			{
				if (playerController != null)
				{
					if (playerController.Gender == eGender.Male && !this._cachedMaleClip)
					{
						this._cachedMaleClip = (AnimationClip)this.maleAnimation.Value;
					}
					else if (playerController.Gender == eGender.Female && !this._cachedFemaleClip)
					{
						this._cachedFemaleClip = (AnimationClip)this.femaleAnimation.Value;
					}
				}
			}
		}
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x0009C404 File Offset: 0x0009A604
	private AnimationClip GetClipForGender(eGender gender)
	{
		if (gender == eGender.Male)
		{
			return this._cachedMaleClip;
		}
		if (gender == eGender.Female)
		{
			return this._cachedFemaleClip;
		}
		return null;
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x0009C424 File Offset: 0x0009A624
	private void CastEffect(GameObject player, TrapEffectModel trap)
	{
		if (trap != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(player, base.gameObject, null);
			trap.effect.CreateAndCast(player, base.gameObject, effectContext);
		}
	}

	// Token: 0x040011BA RID: 4538
	private const float kLerpDuration = 0.25f;

	// Token: 0x040011BB RID: 4539
	[Parameter("Interact Animation", "Animation")]
	public eInteractVariety interactAnimation;

	// Token: 0x040011BC RID: 4540
	[Parameter("Rotation Type", "Animation")]
	public AnimatedInteractableComponent.eRotationType rotationType;

	// Token: 0x040011BD RID: 4541
	[Parameter("Holster Weapon", "Animation")]
	public bool holsterWeapon;

	// Token: 0x040011BE RID: 4542
	[ResourcesReference(typeof(AnimationClip), false)]
	[Parameter("Male Animation", "Custom Animation")]
	public ResourcesReference maleAnimation;

	// Token: 0x040011BF RID: 4543
	[ResourcesReference(typeof(AnimationClip), false)]
	[Parameter("Female Animation", "Custom Animation")]
	public ResourcesReference femaleAnimation;

	// Token: 0x040011C0 RID: 4544
	[Parameter("Lock input during interaction", "Miscellaneous")]
	public bool lockInput;

	// Token: 0x040011C1 RID: 4545
	public int startEffect;

	// Token: 0x040011C2 RID: 4546
	public int hitEffect;

	// Token: 0x040011C3 RID: 4547
	protected Animator _animator;

	// Token: 0x040011C4 RID: 4548
	protected GameObject _currentPlayer;

	// Token: 0x040011C5 RID: 4549
	private AnimationController _waitingController;

	// Token: 0x040011C6 RID: 4550
	protected bool _isInteracting;

	// Token: 0x040011C7 RID: 4551
	protected bool _hasTriggeredAnimation;

	// Token: 0x040011C8 RID: 4552
	protected string _triggerString;

	// Token: 0x040011C9 RID: 4553
	private AnimationClip _cachedMaleClip;

	// Token: 0x040011CA RID: 4554
	private AnimationClip _cachedFemaleClip;

	// Token: 0x040011CB RID: 4555
	private TrapEffectModel _startEffect;

	// Token: 0x040011CC RID: 4556
	private TrapEffectModel _hitEffect;

	// Token: 0x0200028E RID: 654
	public enum eRotationType
	{
		// Token: 0x040011CE RID: 4558
		UseLocatorRotation,
		// Token: 0x040011CF RID: 4559
		PointTowardsObject,
		// Token: 0x040011D0 RID: 4560
		None
	}
}
