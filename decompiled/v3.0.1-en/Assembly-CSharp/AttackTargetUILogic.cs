using System;
using UnityEngine;

// Token: 0x0200092F RID: 2351
public class AttackTargetUILogic : MonoBehaviour
{
	// Token: 0x060046E1 RID: 18145 RVA: 0x0016E028 File Offset: 0x0016C228
	private void Awake()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		if (this._panel != null)
		{
			this._panel.SetActive(false);
		}
	}

	// Token: 0x060046E2 RID: 18146 RVA: 0x0016E06C File Offset: 0x0016C26C
	private void OnLevelStart(LevelStartEvent evt)
	{
		if (PlayerManager.LocalPlayerGameObject() != null)
		{
			this._localPlayerTargetingComponent = PlayerManager.LocalPlayerGameObject().GetComponent<CharacterTargetingComponent>();
		}
		if (this._panel != null)
		{
			this._panel.SetActive(false);
		}
	}

	// Token: 0x060046E3 RID: 18147 RVA: 0x0016E0B8 File Offset: 0x0016C2B8
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x060046E4 RID: 18148 RVA: 0x0016E0D0 File Offset: 0x0016C2D0
	private void Update()
	{
		if (this._localPlayerTargetingComponent != null && this._currentTarget != this._localPlayerTargetingComponent.AttackTarget && this._panel != null)
		{
			this._currentTarget = this._localPlayerTargetingComponent.AttackTarget;
			if (this._currentTarget != null)
			{
				this._currentTargetStatsComponent = this._currentTarget.GetComponent<StatsComponent>();
				CharacterComponent component = this._localPlayerTargetingComponent.AttackTarget.GetComponent<CharacterComponent>();
				bool flag = component != null && (component.Model.team == eTeamId.Enemy || component.Model.team == eTeamId.Interactable);
				if (flag)
				{
					string displayName = component.Model.displayNamesLevelSpecific.GetCurrent().displayName;
					this._targetName.text = ((!(displayName == string.Empty)) ? displayName : component.Model.name);
					this._targetIcon.enabled = true;
					this._targetIcon.LoadMainTexture(component.Model.ResourcePortraitPath);
				}
				NGUITools.SetActive(this._targetName.gameObject, flag);
				bool flag2 = flag && component.Model.team == eTeamId.Enemy;
				if (flag2)
				{
					this._targetHealthBar.SetCharacter(this._currentTarget);
				}
				NGUITools.SetActive(this._targetHealthBar.gameObject, flag2);
			}
			this._panel.SetActive(this._currentTarget != null && this._currentTargetStatsComponent != null && this._currentTargetStatsComponent.IsAlive);
		}
	}

	// Token: 0x060046E5 RID: 18149 RVA: 0x0016E288 File Offset: 0x0016C488
	public void OnRemoveClick()
	{
		if (this._localPlayerTargetingComponent != null)
		{
			this._localPlayerTargetingComponent.SetAttackTarget(null, false);
		}
	}

	// Token: 0x04004C6E RID: 19566
	public UILabel _targetName;

	// Token: 0x04004C6F RID: 19567
	public UITextureAsync _targetIcon;

	// Token: 0x04004C70 RID: 19568
	public HealthBarLogic _targetHealthBar;

	// Token: 0x04004C71 RID: 19569
	public GameObject _panel;

	// Token: 0x04004C72 RID: 19570
	public GameObject _elementalIcon;

	// Token: 0x04004C73 RID: 19571
	public UISprite _elementalSprite;

	// Token: 0x04004C74 RID: 19572
	private CharacterTargetingComponent _localPlayerTargetingComponent;

	// Token: 0x04004C75 RID: 19573
	private GameObject _currentTarget;

	// Token: 0x04004C76 RID: 19574
	private StatsComponent _currentTargetStatsComponent;
}
