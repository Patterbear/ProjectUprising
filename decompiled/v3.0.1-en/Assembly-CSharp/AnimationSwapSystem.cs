using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001F9 RID: 505
public class AnimationSwapSystem : MonoBehaviour
{
	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06001151 RID: 4433 RVA: 0x00088068 File Offset: 0x00086268
	// (set) Token: 0x06001152 RID: 4434 RVA: 0x00088070 File Offset: 0x00086270
	public bool Initialized { get; protected set; }

	// Token: 0x06001153 RID: 4435 RVA: 0x0008807C File Offset: 0x0008627C
	public bool SwappingAnimations()
	{
		return this._swappingLock;
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x00088084 File Offset: 0x00086284
	public void SetLevelSpecificSpecialAnimation(AnimationClip clip, string animFilename)
	{
		this.SwapAnimation("Player_Anim_Level_Specific", clip, animFilename);
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x00088094 File Offset: 0x00086294
	public void SwapAnimation(string slotName, AnimationClip clip, string animFilename)
	{
		this.SerializeAnimatorAndUnloadSlot(clip, slotName);
		AnimatorStateInfo[] animatorStateInfo = this.GetAnimatorStateInfo();
		this._isOverrideAnimationReadyToUse[slotName] = false;
		this._overrideAnimationClip[slotName] = clip;
		this._overrideAnimFilename[slotName] = animFilename;
		AnimationSwapUtils.SetAnimation(slotName, this._playerOverrideController, clip);
		this.InitializeAndRestoreAnimator(this._playerAnimator, animatorStateInfo, delegate(bool success)
		{
			this._isOverrideAnimationReadyToUse[slotName] = success;
		});
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0008812C File Offset: 0x0008632C
	public void SetDialogueSpecificSpecialAnimation(AnimationClip clip, string animFilename, string swapSlot = "Player_Anim_Dialog_SetAnimation")
	{
		this.SerializeAnimatorAndUnloadSlot(clip, swapSlot);
		AnimatorStateInfo[] animatorStateInfo = this.GetAnimatorStateInfo();
		this._isOverrideAnimationReadyToUse[swapSlot] = false;
		this._overrideAnimationClip[swapSlot] = clip;
		this._overrideAnimFilename[swapSlot] = animFilename;
		AnimationSwapUtils.SetAnimation(swapSlot, this._playerOverrideController, clip);
		this.InitializeAndRestoreAnimator(this._playerAnimator, animatorStateInfo, delegate(bool success)
		{
			this._isOverrideAnimationReadyToUse["Player_Anim_Dialog_SetAnimation"] = success;
		});
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x00088198 File Offset: 0x00086398
	public void SetDialogueSpecificSpecialAnimation(AnimationClip clip, string animFilename, eDialogueAnimationSubState dialogueState)
	{
		if (dialogueState != eDialogueAnimationSubState.SetAnimationB)
		{
			if (dialogueState != eDialogueAnimationSubState.SetAnimationC)
			{
				if (dialogueState != eDialogueAnimationSubState.SetAnimation)
				{
				}
				this.SetDialogueSpecificSpecialAnimation(clip, animFilename, "Player_Anim_Dialog_SetAnimation");
			}
			else
			{
				this.SetDialogueSpecificSpecialAnimation(clip, animFilename, "Player_Anim_Dialog_SetAnimationC");
			}
		}
		else
		{
			this.SetDialogueSpecificSpecialAnimation(clip, animFilename, "Player_Anim_Dialog_SetAnimationB");
		}
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x00088200 File Offset: 0x00086400
	private void SerializeAnimatorAndUnloadSlot(AnimationClip clip, string slotName)
	{
		if (this._playerAnimator == null)
		{
			this._playerAnimator = base.GetComponent<Animator>();
		}
		string text;
		if (this._overrideAnimFilename.TryGetValue(slotName, out text) && !string.IsNullOrEmpty(text))
		{
			Assets.Unload(text);
		}
		this.SerializeAnimatorProperties();
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x00088258 File Offset: 0x00086458
	public bool CheckCachedLevelSpecificAnimation(ResourcesReference animation)
	{
		return this.IsOverrideAnimationReady("Player_Anim_Level_Specific", animation);
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x00088268 File Offset: 0x00086468
	public bool IsOverrideAnimationReady(string slotName, ResourcesReference animation)
	{
		string value;
		return animation != null && this._overrideAnimFilename.TryGetValue(slotName, out value) && !string.IsNullOrEmpty(value) && this._isOverrideAnimationReadyToUse[slotName] && animation.fileName.Contains(value);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x000882BC File Offset: 0x000864BC
	public void SetCustomInteractAnimation(AnimationClip clip)
	{
		this.SerializeAnimatorProperties();
		AnimatorStateInfo[] animatorStateInfo = this.GetAnimatorStateInfo();
		AnimationSwapUtils.SetCustomInteractAnimation(this._playerOverrideController, clip);
		this.InitializeAndRestoreAnimator(this._playerAnimator, animatorStateInfo, null);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x000882F0 File Offset: 0x000864F0
	protected virtual void SerializeAnimatorProperties()
	{
		this._cachedAnimatorProperties = new Hashtable();
		this._swappingLock = true;
		if (this._playerAnimator != null)
		{
			this._cachedAnimatorProperties = AnimationController.CacheAnimationParameters(this._cachedAnimatorProperties, this._playerAnimator);
		}
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x00088338 File Offset: 0x00086538
	protected virtual void RestoreAnimatorProperties()
	{
		this._swappingLock = false;
		if (this._playerAnimator != null && this._cachedAnimatorProperties != null)
		{
			AnimationController.RestoreAnimationParametersToAnimator(this._cachedAnimatorProperties, this._playerAnimator, this);
		}
		this._cachedAnimatorProperties = null;
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x00088384 File Offset: 0x00086584
	protected virtual eGender GetCharacterGender()
	{
		if (base.gameObject.transform.parent.GetComponent<PlayerController>() != null)
		{
			return base.gameObject.transform.parent.GetComponent<PlayerController>().Gender;
		}
		PlayerProxyController component = base.transform.parent.GetComponent<PlayerProxyController>();
		if (component != null)
		{
			return component.PlayerInfo.Gender;
		}
		DebugSystem.LogWarning("[AnimationSwapSystem] Can't determine gender for object: " + base.gameObject.name + ", default to male");
		return eGender.Male;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x00088418 File Offset: 0x00086618
	protected virtual void Initialize()
	{
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0008841C File Offset: 0x0008661C
	protected virtual bool ShouldUseOverworldPrefix()
	{
		return true;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x00088420 File Offset: 0x00086620
	protected virtual void OnWeaponTypeChanged(eWeaponVariety newType)
	{
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x00088424 File Offset: 0x00086624
	protected virtual string GetControllerPath(eWeaponVariety newType, eGender gender, bool defaultWeapon = false)
	{
		return null;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00088428 File Offset: 0x00086628
	protected virtual void StartMonitoringAnimation()
	{
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0008842C File Offset: 0x0008662C
	protected virtual void StopMonitoringAnimation()
	{
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x00088430 File Offset: 0x00086630
	protected virtual bool CheckAnimatorController()
	{
		if (this._playerAnimator.runtimeAnimatorController.name != "Base_Animator_Controller")
		{
			this._playerAnimator = null;
			UnityEngine.Object.Destroy(this);
			return false;
		}
		return true;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x00088464 File Offset: 0x00086664
	protected virtual void OnInitWeaponChange(Equipment weaponItem)
	{
		if (weaponItem == null)
		{
			this.ChangeWeaponType(eWeaponVariety.Pistol);
		}
		else
		{
			this.ChangeWeaponType(weaponItem.EquipmentModel.weaponVariety);
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0008848C File Offset: 0x0008668C
	protected virtual void OnDestroy()
	{
		this.StopMonitoringAnimation();
		this._playerOverrideController = null;
		this._srcController = null;
		if (this._playerAnimator != null)
		{
			this._playerAnimator.runtimeAnimatorController = null;
		}
		foreach (KeyValuePair<string, string> keyValuePair in this._overrideAnimFilename)
		{
			if (!string.IsNullOrEmpty(keyValuePair.Value))
			{
				Assets.Unload(keyValuePair.Value);
			}
		}
		this._overrideAnimFilename.Clear();
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent -= this.ChangeWeaponType;
		}
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x00088570 File Offset: 0x00086770
	private void OnEnable()
	{
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent -= this.ChangeWeaponType;
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent += this.ChangeWeaponType;
		}
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000885C0 File Offset: 0x000867C0
	private void OnDisable()
	{
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent -= this.ChangeWeaponType;
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x000885EC File Offset: 0x000867EC
	private void ResetAnimation()
	{
		foreach (KeyValuePair<string, AnimationClip> keyValuePair in this._overrideAnimationClip)
		{
			AnimationClip animationClip;
			if (this._overrideAnimationClip.TryGetValue(keyValuePair.Key, out animationClip) && null != animationClip)
			{
				AnimationSwapUtils.SetAnimation(keyValuePair.Key, this._playerOverrideController, animationClip);
			}
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x00088684 File Offset: 0x00086884
	public AnimatorStateInfo[] GetAnimatorStateInfo()
	{
		if (null != this._playerAnimator)
		{
			AnimatorStateInfo[] array = new AnimatorStateInfo[this._playerAnimator.layerCount];
			for (int i = 0; i < this._playerAnimator.layerCount; i++)
			{
				array[i] = this._playerAnimator.GetCurrentAnimatorStateInfo(i);
			}
			return array;
		}
		return null;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x000886EC File Offset: 0x000868EC
	protected virtual void ChangeWeaponType(eWeaponVariety newType)
	{
		if (this._loadedWeaponVariety != newType && this._playerAnimator != null)
		{
			this._loadedWeaponVariety = newType;
			string text = this.GetControllerPath(newType, this._playerGender, false);
			if (text != null)
			{
				this.SerializeAnimatorProperties();
				AnimatorStateInfo[] animatorStateInfo = this.GetAnimatorStateInfo();
				if (GameStateManager.Instance.State == eGameState.Overworld && this.ShouldUseOverworldPrefix())
				{
					text += "_OW";
				}
				this._srcController = Assets.Load<AnimatorOverrideController>(text);
				this._playerOverrideController = new AnimatorOverrideController();
				this._playerOverrideController.runtimeAnimatorController = this._srcController.runtimeAnimatorController;
				this._playerOverrideController.clips = this._srcController.clips;
				this._playerOverrideController.name = this._srcController.name + "(Clone)";
				this._playerAnimator.runtimeAnimatorController = this._playerOverrideController;
				this.OnWeaponTypeChanged(newType);
				this.ResetAnimation();
				this.InitializeAndRestoreAnimator(this._playerAnimator, animatorStateInfo, delegate(bool obj)
				{
					this.Initialized = true;
				});
			}
			else
			{
				DebugSystem.LogWarning(string.Concat(new string[]
				{
					"[AnimationSwapSystem] ChangeWeaponType was called on the swap system attached to ",
					base.gameObject.name,
					" but no controller path was returned for weapon variety: ",
					newType.ToString(),
					" and gender: ",
					this._playerGender.ToString()
				}));
			}
		}
		else
		{
			this.ChangeWeaponSameType();
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00088868 File Offset: 0x00086A68
	protected virtual void ChangeWeaponSameType()
	{
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0008886C File Offset: 0x00086A6C
	protected void InitializeAndRestoreAnimator(Animator animator, AnimatorStateInfo[] stateInfo, System.Action<bool> onAnimatorRestored = null)
	{
		this.StopMonitoringAnimation();
		this.InitializeAndRestoreAnimatorStateInfo(animator, stateInfo);
		Coroutines.NextFrame(delegate
		{
			Coroutines.Run(this.RestoreBaseAnimatorProperties(animator, onAnimatorRestored));
		});
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x000888BC File Offset: 0x00086ABC
	protected IEnumerator RestoreBaseAnimatorProperties(Animator animator, System.Action<bool> onAnimatorRestored = null)
	{
		if (animator == null)
		{
			if (onAnimatorRestored != null)
			{
				onAnimatorRestored(false);
			}
			yield break;
		}
		this.StartMonitoringAnimation();
		float startTime = UnityEngine.Time.realtimeSinceStartup;
		while (animator != null && !AnimationController.IsAnimationPlaying(animator, 0))
		{
			float elaspedTime = UnityEngine.Time.realtimeSinceStartup - startTime;
			if (elaspedTime > 10f)
			{
				if (onAnimatorRestored != null)
				{
					onAnimatorRestored(false);
				}
				DebugSystem.LogError("[AnimationSwapSystem] Animations did not restart playing. Waited for " + 10f + " seconds");
				yield break;
			}
			yield return null;
		}
		bool isAnimatorActive = animator != null && animator.isActiveAndEnabled;
		if (isAnimatorActive)
		{
			this.RestoreAnimatorProperties();
			if (GameStateManager.Instance.State == eGameState.Overworld)
			{
				animator.SetFloat("RunDistanceRemaining", 50f);
			}
		}
		if (onAnimatorRestored != null)
		{
			onAnimatorRestored(isAnimatorActive);
		}
		yield break;
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x000888F4 File Offset: 0x00086AF4
	public void InitializeAndRestoreAnimatorStateInfo(Animator animator, AnimatorStateInfo[] stateInfo)
	{
		if (null != animator)
		{
			if (stateInfo != null && animator.layerCount == stateInfo.Length)
			{
				for (int i = 0; i < animator.layerCount; i++)
				{
					animator.Play(stateInfo[i].fullPathHash, i, stateInfo[i].normalizedTime);
				}
			}
			animator.Update(0f);
		}
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x00088964 File Offset: 0x00086B64
	private void Start()
	{
		this.Initialized = false;
		if (CharacterManager.Instance.CurrentCharacter == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		this._playerAnimator = base.GetComponent<Animator>();
		if (this._playerAnimator == null)
		{
			DebugSystem.LogWarning("[AnimationSwapSystem] Animator Component on animation swap system (" + base.gameObject.name + ") was null, Destroying");
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!this.CheckAnimatorController())
		{
			return;
		}
		this._equipmentSwapSystem = base.GetComponent<EquipmentSwapSystem>();
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent -= this.ChangeWeaponType;
			this._equipmentSwapSystem.OnWeaponTypeChangedEvent += this.ChangeWeaponType;
		}
		this._playerOverrideController = (this._playerAnimator.runtimeAnimatorController as AnimatorOverrideController);
		this._playerGender = this.GetCharacterGender();
		this._playerAnimator.runtimeAnimatorController = this._playerOverrideController;
		this.InitializeController();
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00088A64 File Offset: 0x00086C64
	private void InitializeController()
	{
		this.Initialize();
		if (null != this._equipmentSwapSystem)
		{
			Equipment equipment = this._equipmentSwapSystem.GetEquipment(Equipment.eSlot.Weapon);
			this.OnInitWeaponChange(equipment);
		}
		else
		{
			this.Initialized = true;
		}
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x00088AA8 File Offset: 0x00086CA8
	public void PreloadAbilityAnimations(Ability ability)
	{
		AbilityModel abilityModel = null;
		EquipmentSwapSystem component = base.GetComponent<EquipmentSwapSystem>();
		if (ability != null)
		{
			abilityModel = ability.Model;
		}
		if (abilityModel == null || component == null)
		{
			return;
		}
		Equipment equipment = component.GetEquipment(Equipment.eSlot.Weapon);
		EquipmentModel equipmentModel;
		if (equipment == null)
		{
			equipmentModel = GlobalItemData.Instance.defaultBarbarianWeapon.itemArt;
		}
		else
		{
			equipmentModel = equipment.EquipmentModel;
		}
		abilityModel.abilityAnimations.Preload(equipmentModel.weaponVariety, this.GetCharacterGender());
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00088B28 File Offset: 0x00086D28
	public void Preload()
	{
		EquipmentSwapSystem component = base.GetComponent<EquipmentSwapSystem>();
		if (component == null)
		{
			return;
		}
		Equipment equipment = component.GetEquipment(Equipment.eSlot.Weapon);
		eWeaponVariety newType;
		if (equipment == null)
		{
			newType = eWeaponVariety.Pistol;
		}
		else
		{
			newType = equipment.EquipmentModel.weaponVariety;
		}
		string text = this.GetControllerPath(newType, this.GetCharacterGender(), false);
		if (GameStateManager.Instance.State == eGameState.Overworld && this.ShouldUseOverworldPrefix())
		{
			text += "_OW";
		}
		Assets.Load<AnimatorOverrideController>(text);
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x00088BA8 File Offset: 0x00086DA8
	public void CacheAnimatorInt(string property)
	{
		int integer = this._playerAnimator.GetInteger(property);
		this._cachedAnimatorProperties[property] = integer;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x00088BD4 File Offset: 0x00086DD4
	public void CacheAnimatorFloat(string property)
	{
		float @float = this._playerAnimator.GetFloat(property);
		this._cachedAnimatorProperties[property] = @float;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x00088C00 File Offset: 0x00086E00
	public void CacheAnimatorBool(string property)
	{
		bool @bool = this._playerAnimator.GetBool(property);
		this._cachedAnimatorProperties[property] = @bool;
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x00088C2C File Offset: 0x00086E2C
	public void CacheAnimatorInt(string property, int value)
	{
		this._cachedAnimatorProperties[property] = value;
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x00088C40 File Offset: 0x00086E40
	public void CacheAnimatorFloat(string property, float value)
	{
		this._cachedAnimatorProperties[property] = value;
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x00088C54 File Offset: 0x00086E54
	public void CacheAnimatorBool(string property, bool value)
	{
		this._cachedAnimatorProperties[property] = value;
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x00088C68 File Offset: 0x00086E68
	public bool CachedPropertiesContainsKey(string property)
	{
		return this._cachedAnimatorProperties != null && this._cachedAnimatorProperties.ContainsKey(property);
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x00088C90 File Offset: 0x00086E90
	public void ApplyCachedAnimatorFloat(string property)
	{
		if (this._cachedAnimatorProperties == null || this._playerAnimator == null)
		{
			return;
		}
		float value = (!this.CachedPropertiesContainsKey(property)) ? 0f : ((float)this._cachedAnimatorProperties[property]);
		this._playerAnimator.SetFloat(property, value);
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x00088CF0 File Offset: 0x00086EF0
	public void ApplyCachedAnimatorInt(string property)
	{
		if (this._cachedAnimatorProperties == null || this._playerAnimator == null)
		{
			return;
		}
		int value = (!this.CachedPropertiesContainsKey(property)) ? 0 : ((int)this._cachedAnimatorProperties[property]);
		this._playerAnimator.SetInteger(property, value);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x00088D4C File Offset: 0x00086F4C
	public void ApplyCachedAnimatorBool(string property)
	{
		if (this._cachedAnimatorProperties == null || this._playerAnimator == null)
		{
			return;
		}
		bool value = this.CachedPropertiesContainsKey(property) && (bool)this._cachedAnimatorProperties[property];
		this._playerAnimator.SetBool(property, value);
	}

	// Token: 0x04000DBA RID: 3514
	public EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x04000DBB RID: 3515
	protected Animator _playerAnimator;

	// Token: 0x04000DBC RID: 3516
	protected AnimationController _playerAnimationController;

	// Token: 0x04000DBD RID: 3517
	protected eGender _playerGender;

	// Token: 0x04000DBE RID: 3518
	protected AnimatorOverrideController _playerOverrideController;

	// Token: 0x04000DBF RID: 3519
	protected AnimatorOverrideController _srcController;

	// Token: 0x04000DC0 RID: 3520
	protected eWeaponVariety _loadedWeaponVariety = eWeaponVariety.None;

	// Token: 0x04000DC1 RID: 3521
	protected Hashtable _cachedAnimatorProperties;

	// Token: 0x04000DC2 RID: 3522
	protected bool _swappingLock;

	// Token: 0x04000DC3 RID: 3523
	private Dictionary<string, AnimationClip> _overrideAnimationClip = new Dictionary<string, AnimationClip>();

	// Token: 0x04000DC4 RID: 3524
	private Dictionary<string, string> _overrideAnimFilename = new Dictionary<string, string>();

	// Token: 0x04000DC5 RID: 3525
	private Dictionary<string, bool> _isOverrideAnimationReadyToUse = new Dictionary<string, bool>();
}
