using System;
using EB;
using UnityEngine;

// Token: 0x02000A5A RID: 2650
public class ResourceBarLogic : MonoBehaviour
{
	// Token: 0x06005110 RID: 20752 RVA: 0x001A0CFC File Offset: 0x0019EEFC
	private void Awake()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06005111 RID: 20753 RVA: 0x001A0D18 File Offset: 0x0019EF18
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		if (this._statsComponent != null)
		{
			this._statsComponent.onManaChange -= this.OnManaChange;
			this._statsComponent.onPickupManaOrb -= this.Flash;
		}
		if (this._playerController)
		{
			this._playerController.RemoveOnAbilityCastFailureLowManaCallback(new PlayerController.AbilityCastFailureLowManaDelegate(this.OnAbilityCastFailureDueToLowMana));
		}
	}

	// Token: 0x06005112 RID: 20754 RVA: 0x001A0DA4 File Offset: 0x0019EFA4
	private void OnLevelStart(LevelStartEvent e)
	{
		this.ActivateResourceBar();
	}

	// Token: 0x06005113 RID: 20755 RVA: 0x001A0DAC File Offset: 0x0019EFAC
	public void ActivateResourceBar()
	{
		this._playerController = PlayerManager.LocalPlayerController();
		if (this._playerController != null)
		{
			this._statsComponent = this._playerController.Stats;
			this._statsComponent.onManaChange += this.OnManaChange;
			this._statsComponent.onPickupManaOrb += this.Flash;
			this._playerController.AddOnAbilityCastFailureLowManaCallback(new PlayerController.AbilityCastFailureLowManaDelegate(this.OnAbilityCastFailureDueToLowMana));
			this._uiSlider.gameObject.SetActive(true);
			this.UpdateValue();
			return;
		}
		EB.Debug.LogError("Could not obtain localPlayer GameObject", new object[0]);
	}

	// Token: 0x06005114 RID: 20756 RVA: 0x001A0E58 File Offset: 0x0019F058
	public void OnManaChange(float newValue)
	{
		this.UpdateValue();
	}

	// Token: 0x06005115 RID: 20757 RVA: 0x001A0E60 File Offset: 0x0019F060
	public void OnAbilityCastFailureDueToLowMana()
	{
		if (this.abilityCastLowManaScaleTween)
		{
			this.abilityCastLowManaScaleTween.tweenFactor = 0f;
			this.abilityCastLowManaScaleTween.PlayForward();
		}
		if (this.abilityCastLowManaColorTween)
		{
			this.abilityCastLowManaColorTween.tweenFactor = 0f;
			this.abilityCastLowManaColorTween.PlayForward();
		}
	}

	// Token: 0x06005116 RID: 20758 RVA: 0x001A0EC4 File Offset: 0x0019F0C4
	public void UpdateValue()
	{
		this._uiSlider.value = this._statsComponent.ManaResource.Normalized;
		if (this.uiLabel != null)
		{
			this._statsComponent.ManaResource.SetLabelText(this.uiLabel);
		}
	}

	// Token: 0x06005117 RID: 20759 RVA: 0x001A0F14 File Offset: 0x0019F114
	private void Flash()
	{
		if (this.barFlash != null)
		{
			this.barFlash.gameObject.SetActive(false);
			this.barFlash.gameObject.SetActive(true);
		}
	}

	// Token: 0x040055B1 RID: 21937
	public UILabel uiLabel;

	// Token: 0x040055B2 RID: 21938
	public UISlider _uiSlider;

	// Token: 0x040055B3 RID: 21939
	public Animator barFlash;

	// Token: 0x040055B4 RID: 21940
	public TweenScale abilityCastLowManaScaleTween;

	// Token: 0x040055B5 RID: 21941
	public TweenColor abilityCastLowManaColorTween;

	// Token: 0x040055B6 RID: 21942
	private StatsComponent _statsComponent;

	// Token: 0x040055B7 RID: 21943
	private PlayerController _playerController;

	// Token: 0x040055B8 RID: 21944
	private StatsComponent _vitalsComponent;
}
