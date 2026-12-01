using System;
using EB;
using UnityEngine;

// Token: 0x02000A4D RID: 2637
public class ProgressBarLogic : MonoBehaviour
{
	// Token: 0x0600502F RID: 20527 RVA: 0x0019BF2C File Offset: 0x0019A12C
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06005030 RID: 20528 RVA: 0x0019BF48 File Offset: 0x0019A148
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06005031 RID: 20529 RVA: 0x0019BF60 File Offset: 0x0019A160
	private void OnLevelStart(LevelStartEvent e)
	{
		this.ActivateProgressBar();
	}

	// Token: 0x06005032 RID: 20530 RVA: 0x0019BF68 File Offset: 0x0019A168
	public void ActivateProgressBar()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._statsComponent = playerController.Stats;
			if (null != this._statsComponent)
			{
				this._statsComponent.onEnergyChange += this.OnEnergyChange;
			}
			this._abilityComponent = playerController.AbilityComponent;
			if (null != this.foreground)
			{
				this.foreground.gameObject.SetActive(true);
			}
			if (null != this.background)
			{
				this.background.gameObject.SetActive(true);
			}
			this.UpdateValue();
			return;
		}
		EB.Debug.LogError("Could not obtain localPlayer GameObject", new object[0]);
	}

	// Token: 0x06005033 RID: 20531 RVA: 0x0019C028 File Offset: 0x0019A228
	public void OnEnergyChange(float newValue)
	{
		this.UpdateValue();
	}

	// Token: 0x06005034 RID: 20532 RVA: 0x0019C030 File Offset: 0x0019A230
	public void UpdateValue()
	{
		if (this._abilityComponent.ActiveAbilities[3] != null)
		{
			this.foreground.fillAmount = this._statsComponent.EnergyResource.Normalized;
		}
	}

	// Token: 0x040054C9 RID: 21705
	public UIBasicSprite foreground;

	// Token: 0x040054CA RID: 21706
	public UIBasicSprite background;

	// Token: 0x040054CB RID: 21707
	private StatsComponent _statsComponent;

	// Token: 0x040054CC RID: 21708
	private AbilityComponent _abilityComponent;
}
