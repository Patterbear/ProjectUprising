using System;
using UnityEngine;

// Token: 0x02000966 RID: 2406
public class CurrencyHUDLogic : MonoBehaviour
{
	// Token: 0x06004873 RID: 18547 RVA: 0x0017528C File Offset: 0x0017348C
	public void GetMoreOfThatPlease()
	{
		ProfileManager.eCurrencyType currencyType = this._currencyType;
		if (currencyType != ProfileManager.eCurrencyType.Hard)
		{
			if (currencyType == ProfileManager.eCurrencyType.Gold)
			{
				StoreUIController.ShowStoreOnItem(eShopScreen.Moonstones, -1);
			}
		}
		else
		{
			StoreUIController.ShowStoreOnItem(eShopScreen.Moonstones, 0);
		}
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x001752CC File Offset: 0x001734CC
	private void Start()
	{
		this._uiLabel = base.gameObject.GetComponent<UILabel>();
		this.GetCurrency();
		UIFusionWidgetContainer componentInParent = base.transform.GetComponentInParent<UIFusionWidgetContainer>();
		if (componentInParent != null)
		{
			componentInParent.Center();
		}
		if (this._currencyType == ProfileManager.eCurrencyType.Gold)
		{
			EventManager.instance.AddListener<GoldChangedEvent>(new EventManager.EventDelegate<GoldChangedEvent>(this.OnGoldChange), 0);
		}
		else
		{
			ProfileManager.Instance.onCurrencyChange += this.OnCurrencyChange;
		}
		UIHierarchyHelper.Instance.onHudCurrenciesUnfrozen += this.GetCurrency;
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x00175364 File Offset: 0x00173564
	private void GetCurrency()
	{
		if (this._uiLabel != null)
		{
			switch (this._currencyType)
			{
			case ProfileManager.eCurrencyType.Hard:
				this._uiLabel.SetLiteralText(ProfileManager.Instance.HardCurrency.ToString());
				break;
			case ProfileManager.eCurrencyType.Gold:
				if (CharacterManager.Instance.CurrentCharacter != null)
				{
					this._uiLabel.SetLiteralText(CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold.ToString());
				}
				break;
			case ProfileManager.eCurrencyType.Social:
				if (this._valueOnly)
				{
					this._uiLabel.SetLiteralText(ProfileManager.Instance.SocialCurrency.ToString());
				}
				else
				{
					this._uiLabel.SetFormattedText("ID_UI_SOCIAL_CURRENCY", new object[]
					{
						ProfileManager.Instance.SocialCurrency
					});
				}
				break;
			}
		}
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x00175458 File Offset: 0x00173658
	private void OnDestroy()
	{
		if (this._currencyType == ProfileManager.eCurrencyType.Gold)
		{
			EventManager.instance.RemoveListener<GoldChangedEvent>(new EventManager.EventDelegate<GoldChangedEvent>(this.OnGoldChange));
		}
		else
		{
			ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
		}
		if (UIHierarchyHelper.Instance != null)
		{
			UIHierarchyHelper.Instance.onHudCurrenciesUnfrozen -= this.GetCurrency;
		}
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x001754C8 File Offset: 0x001736C8
	private void OnCurrencyChange(ProfileManager.eCurrencyType type, int newValue)
	{
		if (UIHierarchyHelper.Instance.AreHudCurrenciesFrozen)
		{
			return;
		}
		if (type == this._currencyType)
		{
			this.GetCurrency();
		}
	}

	// Token: 0x06004878 RID: 18552 RVA: 0x001754F8 File Offset: 0x001736F8
	private void OnGoldChange(GoldChangedEvent e)
	{
		if (UIHierarchyHelper.Instance.AreHudCurrenciesFrozen)
		{
			return;
		}
		if (this._currencyType == ProfileManager.eCurrencyType.Gold)
		{
			this.GetCurrency();
		}
	}

	// Token: 0x04004DBC RID: 19900
	public ProfileManager.eCurrencyType _currencyType;

	// Token: 0x04004DBD RID: 19901
	public bool _valueOnly;

	// Token: 0x04004DBE RID: 19902
	private UILabel _uiLabel;
}
