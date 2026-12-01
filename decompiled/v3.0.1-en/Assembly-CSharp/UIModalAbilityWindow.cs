using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000A26 RID: 2598
public class UIModalAbilityWindow : UIModalWindow
{
	// Token: 0x06004F27 RID: 20263 RVA: 0x00197034 File Offset: 0x00195234
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalAbilityModel uimodalAbilityModel = (UIModalAbilityModel)model;
		if (this.prefabContainer != null && !string.IsNullOrEmpty(uimodalAbilityModel.GesturePrefabPath))
		{
			this._contents = this.leftPanelInsert.LoadFromPrefab(uimodalAbilityModel.GesturePrefabPath);
			this._contents.transform.parent = this.prefabContainer.transform;
			this._contents.transform.localPosition = Vector3.zero;
			this._contents.transform.localScale = Vector3.one;
		}
		if (this.gestureSprite != null)
		{
			this.gestureSprite.spriteName = uimodalAbilityModel.GestureSpriteName;
		}
		if (this.abilityText != null)
		{
			this.abilityText.text = uimodalAbilityModel.AbilityText;
		}
		if (this.buttonText != null)
		{
			this.buttonText.text = uimodalAbilityModel.ButtonText;
		}
		this._slotNumber = uimodalAbilityModel.Slot;
		bool flag = this._slotNumber == eSlotNumber.Ultimate;
		AbilityComponent abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
		this.regularButtons.SetActive(!flag);
		if (flag)
		{
			int num = 4;
			if (this.autoAttackAndAbilitiesWidgets[num] != null)
			{
				this.autoAttackAndAbilitiesWidgets[num].LoadMainTexture(abilityComponent.GetAbilityInSlot(eSlotNumber.Ultimate).Model.BackgroundIconPath);
			}
		}
		else
		{
			if (this.autoAttackAndAbilitiesWidgets[0] != null)
			{
				this.autoAttackAndAbilitiesWidgets[0].LoadMainTexture(PlayerManager.LocalPlayerController().CharacterModel.autoAttack.IconPath);
			}
			for (int i = 1; i < 4; i++)
			{
				if (this.autoAttackAndAbilitiesWidgets[i] != null)
				{
					Ability abilityInSlot = abilityComponent.GetAbilityInSlot((eSlotNumber)i);
					if (abilityInSlot != null)
					{
						this.autoAttackAndAbilitiesWidgets[i].LoadMainTexture(abilityInSlot.Model.BackgroundIconPath);
					}
				}
			}
		}
		if (flag)
		{
			this._desaturationMaterial = Assets.Load<Material>("Materials/DesaturationTextureMaterial");
			this._prefabPath = "Bundles/VFX/FX_ultimateButton_Full";
			this._time = 0f;
		}
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x00197258 File Offset: 0x00195458
	public override void Update()
	{
		base.Update();
		if (this._slotNumber == eSlotNumber.Ultimate)
		{
			this._progress = Mathf.Repeat(this._time, 3f);
			if (this.progressBar != null)
			{
				this.progressBar.fillAmount = ((this._progress <= 1.5f) ? this._progress : 0f);
			}
			if (this._progress >= 1f && this._progress <= 1.5f)
			{
				if (this.abilityIcon != null)
				{
					this.abilityIcon.material = null;
				}
				if (!this._fxCreated && this.rightPanelInsert != null && this._prefabPath != null)
				{
					this._ultimateFx = this.rightPanelInsert.LoadFromPrefab(this._prefabPath);
					if (this._ultimateFx != null)
					{
						this._fxCreated = true;
						this._ultimateFx.transform.localScale = Vector3.one * 768f;
					}
				}
			}
			else
			{
				if (this._fxCreated)
				{
					this._fxCreated = false;
					UnityEngine.Object.Destroy(this._ultimateFx);
				}
				if (this.abilityIcon != null)
				{
					this.abilityIcon.material = this._desaturationMaterial;
				}
			}
			this._time += UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x06004F29 RID: 20265 RVA: 0x001973D4 File Offset: 0x001955D4
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		if (this.handAnimTarget != null && this._contents != null)
		{
			string prefabPath = null;
			switch (this._slotNumber)
			{
			case eSlotNumber.Charge:
				prefabPath = "UIPrefabs/General/AbilityModal_Contents_Hand_Finger_ChargeUp";
				goto IL_FF;
			case eSlotNumber.Ultimate:
				prefabPath = "UIPrefabs/General/AbilityModal_Contents_Hand_Finger_Ultimate";
				this.handAnimTarget.transform.parent.localPosition = new Vector3(-880f, 0f, 0f);
				goto IL_FF;
			}
			prefabPath = "UIPrefabs/General/AbilityModal_Contents_Hand_Finger";
			IL_FF:
			this.handAnimTarget.LoadFromPrefab(prefabPath);
			this.handAnimTarget.transform.localScale = Vector3.one;
			this.handAnimTarget.transform.parent.position = this.autoAttackAndAbilitiesWidgets[(int)((UIModalAbilityModel)this._model).Slot].transform.position;
		}
		yield break;
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x001973F0 File Offset: 0x001955F0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._desaturationMaterial);
	}

	// Token: 0x040053B8 RID: 21432
	public UISprite gestureSprite;

	// Token: 0x040053B9 RID: 21433
	public UITextureAsync abilityIcon;

	// Token: 0x040053BA RID: 21434
	public GameObject prefabContainer;

	// Token: 0x040053BB RID: 21435
	public GameObject abilityContainer;

	// Token: 0x040053BC RID: 21436
	public UILabel abilityText;

	// Token: 0x040053BD RID: 21437
	public UILabel buttonText;

	// Token: 0x040053BE RID: 21438
	public UILabel centerText;

	// Token: 0x040053BF RID: 21439
	public GameObject regularButtons;

	// Token: 0x040053C0 RID: 21440
	public UITextureAsync[] autoAttackAndAbilitiesWidgets = new UITextureAsync[5];

	// Token: 0x040053C1 RID: 21441
	public UISprite progressBar;

	// Token: 0x040053C2 RID: 21442
	public UIInsert handAnimTarget;

	// Token: 0x040053C3 RID: 21443
	public UIInsert leftPanelInsert;

	// Token: 0x040053C4 RID: 21444
	public UIInsert rightPanelInsert;

	// Token: 0x040053C5 RID: 21445
	private GameObject _contents;

	// Token: 0x040053C6 RID: 21446
	private eSlotNumber _slotNumber;

	// Token: 0x040053C7 RID: 21447
	private Material _desaturationMaterial;

	// Token: 0x040053C8 RID: 21448
	private float _time;

	// Token: 0x040053C9 RID: 21449
	private float _progress;

	// Token: 0x040053CA RID: 21450
	private GameObject _ultimateFx;

	// Token: 0x040053CB RID: 21451
	private string _prefabPath;

	// Token: 0x040053CC RID: 21452
	private bool _fxCreated;
}
