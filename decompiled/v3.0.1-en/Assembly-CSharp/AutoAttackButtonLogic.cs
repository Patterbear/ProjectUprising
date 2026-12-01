using System;
using UnityEngine;

// Token: 0x02000936 RID: 2358
public class AutoAttackButtonLogic : MonoBehaviour
{
	// Token: 0x0600470F RID: 18191 RVA: 0x0016E9E0 File Offset: 0x0016CBE0
	private void Awake()
	{
		this._btnSprite = base.GetComponent<UITextureAsync>();
		this.GetInventoryComponent();
		this.GetCombatController();
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x0016E9FC File Offset: 0x0016CBFC
	private void GetInventoryComponent()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._spiritInventoryComponent = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
			this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent += this.OnAutoAttackChanged;
			this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent += this.UpdateBtnImage;
			playerController.CombatController.AutoAttackChangedEvent += this.UpdateBtnImage;
		}
	}

	// Token: 0x06004711 RID: 18193 RVA: 0x0016EA74 File Offset: 0x0016CC74
	private void GetCombatController()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			this._combatController = playerController.CombatController;
		}
	}

	// Token: 0x06004712 RID: 18194 RVA: 0x0016EAA0 File Offset: 0x0016CCA0
	private void OnDestroy()
	{
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent -= this.OnAutoAttackChanged;
			this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent -= this.UpdateBtnImage;
			this._spiritInventoryComponent.GetComponent<CombatController>().AutoAttackChangedEvent -= this.UpdateBtnImage;
		}
	}

	// Token: 0x06004713 RID: 18195 RVA: 0x0016EB08 File Offset: 0x0016CD08
	private void Start()
	{
		this.UpdateBtnImage();
	}

	// Token: 0x06004714 RID: 18196 RVA: 0x0016EB10 File Offset: 0x0016CD10
	private void Update()
	{
		if (null == this._spiritInventoryComponent)
		{
			this.GetInventoryComponent();
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			this.OnPress(true);
		}
		if (Input.GetKeyUp(KeyCode.A))
		{
			this.OnPress(false);
		}
		if (this._isDown)
		{
			this._pressTime += Time.deltaTime;
			if (this._pressTime > 0.25f)
			{
				EventManager.instance.Raise(new AutoAttackButtonEvent(AbilityButtonEvent.eType.Update));
			}
		}
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x0016EB98 File Offset: 0x0016CD98
	private void UpdateBtnImage()
	{
		if (null == this._combatController)
		{
			this.GetCombatController();
			if (null == this._combatController)
			{
				return;
			}
		}
		this._btnSprite.LoadMainTexture(this._combatController.AttackSet.IconPath);
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x0016EBEC File Offset: 0x0016CDEC
	private void OnPress(bool isDown)
	{
		if (GameVars.paused)
		{
			return;
		}
		this._isDown = isDown;
		this._pressTime = 0f;
		EventManager.instance.Raise(new AutoAttackButtonEvent((!isDown) ? AbilityButtonEvent.eType.Release : AbilityButtonEvent.eType.Press));
	}

	// Token: 0x06004717 RID: 18199 RVA: 0x0016EC28 File Offset: 0x0016CE28
	private void OnAutoAttackChanged(SpiritInstance spirit)
	{
		this.UpdateBtnImage();
	}

	// Token: 0x04004C88 RID: 19592
	private const float TimeBeforeLongPressStarts = 0.25f;

	// Token: 0x04004C89 RID: 19593
	private UITextureAsync _btnSprite;

	// Token: 0x04004C8A RID: 19594
	private CombatController _combatController;

	// Token: 0x04004C8B RID: 19595
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x04004C8C RID: 19596
	private bool _isDown;

	// Token: 0x04004C8D RID: 19597
	private float _pressTime;
}
