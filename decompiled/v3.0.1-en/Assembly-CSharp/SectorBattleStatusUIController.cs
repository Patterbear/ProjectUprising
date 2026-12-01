using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007AD RID: 1965
public class SectorBattleStatusUIController : MonoBehaviour
{
	// Token: 0x0600390D RID: 14605 RVA: 0x001421AC File Offset: 0x001403AC
	private void Awake()
	{
		BattleStatusVariationUIController[] componentsInChildren = base.GetComponentsInChildren<BattleStatusVariationUIController>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			this._statusToDisplay.Add(componentsInChildren[i].Status, componentsInChildren[i]);
			componentsInChildren[i].statusController = this;
		}
	}

	// Token: 0x0600390E RID: 14606 RVA: 0x001421F4 File Offset: 0x001403F4
	public void OnInfoButton()
	{
		string description = string.Concat(new string[]
		{
			GlobalStringData.GetLocalizedString("ID_UI_BATTLEREADINESS_DESCRIPTION_HEADER", false),
			GlobalStringData.GetLocalizedString("ID_UI_BATTLEREADINESS_DESCRIPTION_PART_1", false),
			GlobalStringData.GetLocalizedString("ID_UI_BATTLEREADINESS_DESCRIPTION_PART_2", false),
			GlobalStringData.GetLocalizedString("ID_UI_BATTLEREADINESS_DESCRIPTION_PART_3", false),
			GlobalStringData.GetLocalizedString("ID_UI_BATTLEREADINESS_DESCRIPTION_PART_4", false)
		});
		UIDescriptionModalModel model = new UIDescriptionModalModel(description);
		model.isSectorBattle = true;
		model.action = delegate(eModalButtons buttons)
		{
			model.CloseModalWindow();
		};
		model.CreateAndShow();
	}

	// Token: 0x0600390F RID: 14607 RVA: 0x00142294 File Offset: 0x00140494
	public void OnLeaderboardButton()
	{
		SectorMapBaseUIController<FusionStarSystem>.ShowBattleLeaderboard(this._starSystem, eBattleLeaderboardTime.Last, false);
	}

	// Token: 0x06003910 RID: 14608 RVA: 0x001422A4 File Offset: 0x001404A4
	public void SetBattleSystemAndStatus(MapElementBase currentMapElement, FusionStarSystem starSystem, eBattleStatusType status)
	{
		this._starSystem = starSystem;
		this.widgetTutorial.SetActive(status != eBattleStatusType.Locked);
		if (status == eBattleStatusType.FillingReadiness && starSystem != null && starSystem.SectorBattleInstances.Count == 0)
		{
			status = eBattleStatusType.None;
		}
		this._statusToDisplay[this._currentStatus].gameObject.SetActive(false);
		this._currentStatus = status;
		this._statusToDisplay[this._currentStatus].gameObject.SetActive(true);
		this._statusToDisplay[this._currentStatus].SetSystem(currentMapElement, starSystem);
		switch (status)
		{
		case eBattleStatusType.None:
		case eBattleStatusType.FillingReadiness:
			if (starSystem != null && starSystem.CounterAttackInProgress)
			{
				this.SetToImperial();
			}
			else
			{
				this.SetToUncertain();
			}
			break;
		case eBattleStatusType.Counterattack:
			this.SetToImperial();
			break;
		case eBattleStatusType.CountdownToStart:
		case eBattleStatusType.Live:
			if (SectorMapHelper.GetOngoingBattle().Type == eFusionSectorBattleInstanceType.Resistance)
			{
				this.SetToResistance();
			}
			else
			{
				this.SetToImperial();
			}
			break;
		}
	}

	// Token: 0x06003911 RID: 14609 RVA: 0x001423BC File Offset: 0x001405BC
	public void ClearBarsForAnimation()
	{
		this._statusToDisplay[this._currentStatus].ClearBarsForAnimation();
	}

	// Token: 0x06003912 RID: 14610 RVA: 0x001423D4 File Offset: 0x001405D4
	public IEnumerator AnimateBars()
	{
		yield return base.StartCoroutine(this._statusToDisplay[this._currentStatus].AnimateBars());
		yield break;
	}

	// Token: 0x06003913 RID: 14611 RVA: 0x001423F0 File Offset: 0x001405F0
	public void ShowPreBattleInfo()
	{
		this.preBattleInfoContainer.SetActive(true);
		this.readinessContributionLabel.LiteralText = SectorMapHelper.GetParticipant().ReadinessEarned.ToString();
		this.battlePlansConvertedLabel.LiteralText = SectorMapHelper.GetBattlePlansConverted().ToString();
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			if (currentCharacter.SparxCharacterData.Stamina == 0)
			{
				this.assaultMissionCountdown.gameObject.SetActive(true);
				this.assaultMissionsTitle.text = "ID_UI_ASSAULTMISSIONS";
				this.assaultMissionCountdown.SetExpiration("ID_UI_AVAILABLEIN", EB.Time.Now + currentCharacter.SparxCharacterData.GetTimeToNextStaminaUnit(), "ID_UI_AVAILABLE");
				this.assaultMissionsLabel.gameObject.SetActive(false);
			}
			else
			{
				this.assaultMissionsLabel.SetFormattedText("ID_UI_ASSAULTMISSIONS_COUNT", new object[]
				{
					currentCharacter.SparxCharacterData.Stamina,
					currentCharacter.SparxCharacterData.MaxStamina
				});
				this.assaultMissionsTitle.text = "ID_UI_ASSAULTMISSIONS_REMAINING";
				this.assaultMissionsLabel.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x06003914 RID: 14612 RVA: 0x0014251C File Offset: 0x0014071C
	public void HidePreBattleInfo()
	{
		this.preBattleInfoContainer.SetActive(false);
	}

	// Token: 0x06003915 RID: 14613 RVA: 0x0014252C File Offset: 0x0014072C
	private void SetToResistance()
	{
		this.iconResistance.SetActive(true);
		this.iconImperial.SetActive(false);
		this.iconUncertain.SetActive(false);
		foreach (UILabel uilabel in this._statusToDisplay[this._currentStatus].colorizedLabels)
		{
			uilabel.color = this.resistanceTextColor;
		}
		foreach (UISprite uisprite in this._statusToDisplay[this._currentStatus].colorizedSprites)
		{
			uisprite.color = this.resistanceBarColor;
		}
	}

	// Token: 0x06003916 RID: 14614 RVA: 0x001425DC File Offset: 0x001407DC
	private void SetToImperial()
	{
		this.iconResistance.SetActive(false);
		this.iconImperial.SetActive(true);
		this.iconUncertain.SetActive(false);
		foreach (UILabel uilabel in this._statusToDisplay[this._currentStatus].colorizedLabels)
		{
			uilabel.color = this.imperialTextColor;
		}
		foreach (UISprite uisprite in this._statusToDisplay[this._currentStatus].colorizedSprites)
		{
			uisprite.color = this.imperialBarColor;
		}
	}

	// Token: 0x06003917 RID: 14615 RVA: 0x0014268C File Offset: 0x0014088C
	private void SetToUncertain()
	{
		this.iconResistance.SetActive(false);
		this.iconImperial.SetActive(false);
		this.iconUncertain.SetActive(true);
		foreach (UILabel uilabel in this._statusToDisplay[this._currentStatus].colorizedLabels)
		{
			uilabel.color = this.uncertainTextColor;
		}
		foreach (UISprite uisprite in this._statusToDisplay[this._currentStatus].colorizedSprites)
		{
			uisprite.color = this.uncertainBarColor;
		}
	}

	// Token: 0x0400423B RID: 16955
	public UIWidget sizeWidget;

	// Token: 0x0400423C RID: 16956
	public GameObject iconResistance;

	// Token: 0x0400423D RID: 16957
	public GameObject iconImperial;

	// Token: 0x0400423E RID: 16958
	public GameObject iconUncertain;

	// Token: 0x0400423F RID: 16959
	private Dictionary<eBattleStatusType, BattleStatusVariationUIController> _statusToDisplay = new Dictionary<eBattleStatusType, BattleStatusVariationUIController>();

	// Token: 0x04004240 RID: 16960
	private eBattleStatusType _currentStatus = eBattleStatusType.None;

	// Token: 0x04004241 RID: 16961
	private FusionStarSystem _starSystem;

	// Token: 0x04004242 RID: 16962
	public GameObject preBattleInfoContainer;

	// Token: 0x04004243 RID: 16963
	public UILabel readinessContributionLabel;

	// Token: 0x04004244 RID: 16964
	public UILabel battlePlansConvertedLabel;

	// Token: 0x04004245 RID: 16965
	public UILabel assaultMissionsLabel;

	// Token: 0x04004246 RID: 16966
	public UILabel assaultMissionsTitle;

	// Token: 0x04004247 RID: 16967
	public UICountdown assaultMissionCountdown;

	// Token: 0x04004248 RID: 16968
	public GameObject widgetTutorial;

	// Token: 0x04004249 RID: 16969
	public Color uncertainBarColor;

	// Token: 0x0400424A RID: 16970
	public Color uncertainTextColor;

	// Token: 0x0400424B RID: 16971
	public Color imperialBarColor;

	// Token: 0x0400424C RID: 16972
	public Color imperialTextColor;

	// Token: 0x0400424D RID: 16973
	public Color resistanceBarColor;

	// Token: 0x0400424E RID: 16974
	public Color resistanceTextColor;
}
