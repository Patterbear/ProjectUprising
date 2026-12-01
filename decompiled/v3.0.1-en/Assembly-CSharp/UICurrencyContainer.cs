using System;
using UnityEngine;

// Token: 0x02000AE9 RID: 2793
public class UICurrencyContainer : FusionScreenUI
{
	// Token: 0x06005580 RID: 21888 RVA: 0x001B8748 File Offset: 0x001B6948
	public void Awake()
	{
		this.SetupCurrencyPage();
		this.SetTab(UICurrencyContainer.eCurrencyTab.General);
	}

	// Token: 0x06005581 RID: 21889 RVA: 0x001B8758 File Offset: 0x001B6958
	public void SetupCurrencyPage()
	{
		if (this._launchParameter == "trainer")
		{
			this.returnButton.isEnabled = false;
		}
		for (int i = 0; i <= 2; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.generalCurrencyGrid.gameObject, this.generalCurrencyPrefab);
			gameObject.GetComponent<GeneralCurrencyPanelUI>().SetCurrency((ProfileManager.eCurrencyType)i);
		}
		GameObject gameObject2 = NGUITools.AddChild(this.generalCurrencyGrid.gameObject, this.generalCurrencyPrefab);
		gameObject2.GetComponent<RecurringOfferPanelUI>().SetRecurringOffer(RecurringOfferPanelUI.eRecurringOfferType.Subscription);
		GameObject gameObject3 = NGUITools.AddChild(this.generalCurrencyGrid.gameObject, this.generalCurrencyPrefab);
		gameObject3.GetComponent<RecurringOfferPanelUI>().SetRecurringOffer(RecurringOfferPanelUI.eRecurringOfferType.CreditExchange);
		GameObject gameObject4 = NGUITools.AddChild(this.generalCurrencyGrid.gameObject, this.generalCurrencyPrefab);
		gameObject4.GetComponent<GeneralCurrencyPanelUI>().SetBattlePlans();
		for (int j = 0; j <= 6; j++)
		{
			eFaction eFaction = (eFaction)j;
			if (eFaction != eFaction.CodeEnd && eFaction != eFaction.Neutral)
			{
				if (eFaction != eFaction.GalacticEmpire)
				{
					GameObject gameObject5 = NGUITools.AddChild(this.factionCurrencyGrid.gameObject, this.factionCurrencyPrefab);
					gameObject5.GetComponent<FactionCurrencyPanelUI>().SetFaction(eFaction);
				}
				GameObject gameObject6 = NGUITools.AddChild(this.medalsCurrencyGrid.gameObject, this.medalsCurrencyPrefab);
				gameObject6.GetComponent<MedalsCurrencyPanelUI>().SetFaction(eFaction);
			}
		}
		GameObject gameObject7 = NGUITools.AddChild(this.factionCurrencyGrid.gameObject, this.generalCurrencyPrefab);
		gameObject7.GetComponent<GeneralCurrencyPanelUI>().SetHoloDisc();
		foreach (object obj in Enum.GetValues(typeof(eTrophyType)))
		{
			GameObject gameObject8 = NGUITools.AddChild(this.trophiesCurrencyGrid.gameObject, this.generalCurrencyPrefab);
			gameObject8.GetComponent<GeneralCurrencyPanelUI>().SetTrophyType((eTrophyType)((int)obj));
		}
	}

	// Token: 0x06005582 RID: 21890 RVA: 0x001B895C File Offset: 0x001B6B5C
	public void SetTab(UICurrencyContainer.eCurrencyTab tab)
	{
		if (tab == UICurrencyContainer.eCurrencyTab.None)
		{
			tab = UICurrencyContainer.eCurrencyTab.General;
		}
		if (this._currentTab == tab)
		{
			return;
		}
		UICurrencyContainer.eCurrencyTab lastTab = this._currentTab;
		base.PushStackAction(delegate
		{
			this.SetTab(lastTab);
		});
		this._currentTab = tab;
		this.titleLabel.text = tab.GetTitle();
		UIUtils.SetChildSpritesColor(this.generalCurrencyButton, this.GetButtonColor(tab == UICurrencyContainer.eCurrencyTab.General));
		this.generalCurrencyGrid.gameObject.SetActive(tab == UICurrencyContainer.eCurrencyTab.General);
		UIUtils.SetChildSpritesColor(this.factionCurrencyButton, this.GetButtonColor(tab == UICurrencyContainer.eCurrencyTab.Faction));
		this.factionCurrencyGrid.gameObject.SetActive(tab == UICurrencyContainer.eCurrencyTab.Faction);
		UIUtils.SetChildSpritesColor(this.medalsCurrencyButton, this.GetButtonColor(tab == UICurrencyContainer.eCurrencyTab.Medals));
		this.medalsCurrencyGrid.gameObject.SetActive(tab == UICurrencyContainer.eCurrencyTab.Medals);
		UIUtils.SetChildSpritesColor(this.trophiesCurrencyButton, this.GetButtonColor(tab == UICurrencyContainer.eCurrencyTab.Trophies));
		this.trophiesCurrencyGrid.gameObject.SetActive(tab == UICurrencyContainer.eCurrencyTab.Trophies);
	}

	// Token: 0x06005583 RID: 21891 RVA: 0x001B8A68 File Offset: 0x001B6C68
	public void ShowGeneralCurrencies()
	{
		this.SetTab(UICurrencyContainer.eCurrencyTab.General);
	}

	// Token: 0x06005584 RID: 21892 RVA: 0x001B8A74 File Offset: 0x001B6C74
	public void ShowFactionCurrencies()
	{
		this.SetTab(UICurrencyContainer.eCurrencyTab.Faction);
	}

	// Token: 0x06005585 RID: 21893 RVA: 0x001B8A80 File Offset: 0x001B6C80
	public void ShowMedalsCurrencies()
	{
		this.SetTab(UICurrencyContainer.eCurrencyTab.Medals);
	}

	// Token: 0x06005586 RID: 21894 RVA: 0x001B8A8C File Offset: 0x001B6C8C
	public void ShowTrophiesCurrencies()
	{
		this.SetTab(UICurrencyContainer.eCurrencyTab.Trophies);
	}

	// Token: 0x06005587 RID: 21895 RVA: 0x001B8A98 File Offset: 0x001B6C98
	private Color GetButtonColor(bool enabled)
	{
		return (!enabled) ? this.disableColor : this.enableColor;
	}

	// Token: 0x04005A62 RID: 23138
	public UILabel titleLabel;

	// Token: 0x04005A63 RID: 23139
	public GameObject generalCurrencyPrefab;

	// Token: 0x04005A64 RID: 23140
	public GameObject factionCurrencyPrefab;

	// Token: 0x04005A65 RID: 23141
	public GameObject medalsCurrencyPrefab;

	// Token: 0x04005A66 RID: 23142
	public UIButton generalCurrencyButton;

	// Token: 0x04005A67 RID: 23143
	public UIButton factionCurrencyButton;

	// Token: 0x04005A68 RID: 23144
	public UIButton medalsCurrencyButton;

	// Token: 0x04005A69 RID: 23145
	public UIButton trophiesCurrencyButton;

	// Token: 0x04005A6A RID: 23146
	public UIGrid generalCurrencyGrid;

	// Token: 0x04005A6B RID: 23147
	public UIGrid factionCurrencyGrid;

	// Token: 0x04005A6C RID: 23148
	public UIGrid medalsCurrencyGrid;

	// Token: 0x04005A6D RID: 23149
	public UIGrid trophiesCurrencyGrid;

	// Token: 0x04005A6E RID: 23150
	public Color enableColor = new Color(0.8984375f, 0.8984375f, 0.33984375f);

	// Token: 0x04005A6F RID: 23151
	public Color disableColor = new Color(0.28125f, 0.5078125f, 0.98828125f);

	// Token: 0x04005A70 RID: 23152
	public UIButton returnButton;

	// Token: 0x04005A71 RID: 23153
	private UICurrencyContainer.eCurrencyTab _currentTab;

	// Token: 0x02000AEA RID: 2794
	public enum eCurrencyTab
	{
		// Token: 0x04005A73 RID: 23155
		None,
		// Token: 0x04005A74 RID: 23156
		General,
		// Token: 0x04005A75 RID: 23157
		Faction,
		// Token: 0x04005A76 RID: 23158
		Medals,
		// Token: 0x04005A77 RID: 23159
		Trophies
	}
}
