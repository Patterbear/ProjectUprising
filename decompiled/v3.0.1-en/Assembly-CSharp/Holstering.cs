using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000303 RID: 771
public class Holstering : MonoBehaviour
{
	// Token: 0x17000370 RID: 880
	// (get) Token: 0x0600198F RID: 6543 RVA: 0x000B0C68 File Offset: 0x000AEE68
	// (set) Token: 0x06001990 RID: 6544 RVA: 0x000B0C70 File Offset: 0x000AEE70
	public bool AreHolsteringStateChangesAllowed
	{
		get
		{
			return this._areHolsteringStateChangesAllowed;
		}
		set
		{
			this._areHolsteringStateChangesAllowed = value;
		}
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06001991 RID: 6545 RVA: 0x000B0C7C File Offset: 0x000AEE7C
	private Transform WeaponBone
	{
		get
		{
			return this.FindBone(ref this._weaponBone, eSkeletonBone.Weapon);
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06001992 RID: 6546 RVA: 0x000B0C8C File Offset: 0x000AEE8C
	private Transform WeaponBoneSecondary
	{
		get
		{
			return this.FindBone(ref this._weaponBoneSecondary, eSkeletonBone.Weapon2);
		}
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x000B0C9C File Offset: 0x000AEE9C
	public void Holster()
	{
		this.ChangeHolsteringState(true);
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x000B0CA8 File Offset: 0x000AEEA8
	public void Unholster()
	{
		this.ChangeHolsteringState(false);
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x000B0CB4 File Offset: 0x000AEEB4
	public void OnSpawn()
	{
		this.Cache();
		this._gender = GameUtils.GetGender(this._characterComp);
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			this.Holster();
		}
		else
		{
			this.Unholster();
		}
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x000B0CFC File Offset: 0x000AEEFC
	private void ChangeHolsteringState(bool state)
	{
		if (this.AreHolsteringStateChangesAllowed)
		{
			this._isHolstered = state;
			this.UpdateHolstering();
		}
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000B0D18 File Offset: 0x000AEF18
	private void UpdateHolstering()
	{
		if (null != this._equipmentSwapSystem)
		{
			this.UpdateUsingEquipmentSwapSystem();
		}
		else
		{
			this.UpdateWithoutEquipmentSwapSystem();
		}
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			WeaponController componentInChildren = base.gameObject.GetComponentInChildren<WeaponController>();
			if (componentInChildren != null)
			{
				this._isHolstered = true;
				componentInChildren.WeaponSpecialOff(true);
			}
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x000B0D80 File Offset: 0x000AEF80
	private void Cache()
	{
		this._characterController = base.GetComponent<Controller>();
		this._characterComp = base.GetComponent<CharacterComponent>();
		this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.onEquipmentChange += this.OnEquipmentChange;
		}
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x000B0DDC File Offset: 0x000AEFDC
	private void OnDestroy()
	{
		if (null != this._equipmentSwapSystem)
		{
			this._equipmentSwapSystem.onEquipmentChange -= this.OnEquipmentChange;
		}
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x000B0E14 File Offset: 0x000AF014
	private void UpdateUsingEquipmentSwapSystem()
	{
		if (null != this._equipmentSwapSystem)
		{
			if (this._isHolstered)
			{
				this.HolsterUsingEquipmentSwapSystem();
			}
			else
			{
				this._equipmentSwapSystem.ForceReparentWeaponDefault();
			}
		}
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x000B0E54 File Offset: 0x000AF054
	private void HolsterUsingEquipmentSwapSystem()
	{
		GlobalHolsteringData.HolsteredPosition holsteredPosition = this._equipmentSwapSystem.GetHolsteredPosition(this._gender);
		if (holsteredPosition != null && null != this._characterController && null != this._characterController.SkinnedRigPrefab)
		{
			Transform transform = this._characterController.SkinnedRigPrefab.transform.Find(holsteredPosition.attachmentBone.SkeletonPath());
			if (null != transform)
			{
				this._equipmentSwapSystem.ForceReparentWeapon(transform, holsteredPosition.positionLocalToAttachementBone, Quaternion.Euler(holsteredPosition.eulerRotationLocalToAttachementBone));
			}
		}
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x000B0EEC File Offset: 0x000AF0EC
	private void UpdateWithoutEquipmentSwapSystem()
	{
		if (null == this._equipmentSwapSystem && null != this._characterComp)
		{
			if (this._isHolstered)
			{
				if (this._holsteredFromWeaponBoneSecondary.Count == 0 && this._holsteredFromWeaponBone.Count == 0 && null != this._characterComp.Model)
				{
					GlobalHolsteringData.HolsteredPosition holsteredPosition = this._characterComp.Model.GetHolsteredPosition();
					if (holsteredPosition != null && null != this._characterController && null != this._characterController.SkinnedRigPrefab)
					{
						Transform transform = this._characterController.SkinnedRigPrefab.transform.Find(holsteredPosition.attachmentBone.SkeletonPath());
						if (null != transform)
						{
							GameUtils.GetWeaponRenderersForBone(this.WeaponBone, ref this._holsteredFromWeaponBone);
							Holstering.AttachHolsteredWeaponsTo(this._holsteredFromWeaponBone, transform, holsteredPosition.positionLocalToAttachementBone, Quaternion.Euler(holsteredPosition.eulerRotationLocalToAttachementBone));
							GameUtils.GetWeaponRenderersForBone(this.WeaponBoneSecondary, ref this._holsteredFromWeaponBoneSecondary);
							Holstering.AttachHolsteredWeaponsTo(this._holsteredFromWeaponBoneSecondary, transform, holsteredPosition.positionLocalToAttachementBone, Quaternion.Euler(holsteredPosition.eulerRotationLocalToAttachementBone));
						}
					}
				}
			}
			else
			{
				Holstering.AttachHolsteredWeaponsTo(this._holsteredFromWeaponBone, this.WeaponBone, Vector3.zero, Quaternion.identity);
				this._holsteredFromWeaponBone.Clear();
				Holstering.AttachHolsteredWeaponsTo(this._holsteredFromWeaponBoneSecondary, this.WeaponBoneSecondary, Vector3.zero, Quaternion.identity);
				this._holsteredFromWeaponBoneSecondary.Clear();
			}
		}
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x000B1074 File Offset: 0x000AF274
	private static void AttachHolsteredWeaponsTo(List<Renderer> weaponsToAttach, Transform attachTo, Vector3 localPosition, Quaternion localRotation)
	{
		if (weaponsToAttach != null)
		{
			for (int i = 0; i < weaponsToAttach.Count; i++)
			{
				Transform transform = (!(null != weaponsToAttach[i])) ? null : weaponsToAttach[i].transform;
				if (null != transform)
				{
					transform.parent = attachTo;
					transform.localPosition = localPosition;
					transform.localRotation = localRotation;
				}
			}
		}
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x000B10E4 File Offset: 0x000AF2E4
	private void OnEquipmentChange(Equipment inNewEquipment, Equipment.eSlot inEquipmentSlot)
	{
		if (inEquipmentSlot == Equipment.eSlot.Weapon)
		{
			this.UpdateHolstering();
		}
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x000B110C File Offset: 0x000AF30C
	private Transform FindBone(ref Transform bone, eSkeletonBone skeletonBone)
	{
		if (null == bone && null != this._characterController && null != this._characterController.SkinnedRigPrefab)
		{
			bone = this._characterController.SkinnedRigPrefab.transform.Find(skeletonBone.SkeletonPath());
		}
		return bone;
	}

	// Token: 0x04001489 RID: 5257
	private bool _isHolstered;

	// Token: 0x0400148A RID: 5258
	private eGender _gender;

	// Token: 0x0400148B RID: 5259
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x0400148C RID: 5260
	private Controller _characterController;

	// Token: 0x0400148D RID: 5261
	private CharacterComponent _characterComp;

	// Token: 0x0400148E RID: 5262
	private Transform _weaponBone;

	// Token: 0x0400148F RID: 5263
	private Transform _weaponBoneSecondary;

	// Token: 0x04001490 RID: 5264
	private List<Renderer> _holsteredFromWeaponBone = new List<Renderer>();

	// Token: 0x04001491 RID: 5265
	private List<Renderer> _holsteredFromWeaponBoneSecondary = new List<Renderer>();

	// Token: 0x04001492 RID: 5266
	private bool _areHolsteringStateChangesAllowed = true;
}
