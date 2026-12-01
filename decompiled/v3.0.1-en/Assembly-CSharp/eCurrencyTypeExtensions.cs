using System;

// Token: 0x020005F6 RID: 1526
public static class eCurrencyTypeExtensions
{
	// Token: 0x0600308C RID: 12428 RVA: 0x00116A78 File Offset: 0x00114C78
	public static long GetCurrentAmount(this ProfileManager.eCurrencyType currency)
	{
		switch (currency)
		{
		case ProfileManager.eCurrencyType.Hard:
			return (long)ProfileManager.Instance.HardCurrency;
		case ProfileManager.eCurrencyType.Gold:
			return CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold;
		case ProfileManager.eCurrencyType.Social:
			return (long)ProfileManager.Instance.SocialCurrency;
		default:
			return 0L;
		}
	}

	// Token: 0x0600308D RID: 12429 RVA: 0x00116AD0 File Offset: 0x00114CD0
	public static bool HasEnoughCurrency(this ProfileManager.eCurrencyType currency, int quantity)
	{
		return currency.GetCurrentAmount() >= (long)quantity;
	}

	// Token: 0x0600308E RID: 12430 RVA: 0x00116AE0 File Offset: 0x00114CE0
	public static string GetLocalizedCurrencyName(this ProfileManager.eCurrencyType currency)
	{
		switch (currency)
		{
		case ProfileManager.eCurrencyType.Hard:
			return GlobalStringData.GetLocalizedString("ID_UIPREFAB_MOONSTONES", true);
		case ProfileManager.eCurrencyType.Gold:
			return GlobalStringData.GetLocalizedString("ID_UI_PRIZE_NAME_CHARACTERGOLD", true);
		case ProfileManager.eCurrencyType.Social:
			return GlobalStringData.GetLocalizedString("ID_UIPREFAB_Tickets", true);
		default:
			return string.Empty;
		}
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x00116B30 File Offset: 0x00114D30
	public static string GetLocalizedCurrencyAmount(this ProfileManager.eCurrencyType currency, int quantity)
	{
		string format = "ID_UI_{0}_Amount_{1}";
		string format2 = string.Empty;
		format = string.Format(format, "{0}", (quantity != 1) ? "Plural" : "Singular");
		switch (currency)
		{
		case ProfileManager.eCurrencyType.Hard:
			format2 = GlobalStringData.GetLocalizedString(string.Format(format, "Moonstone"), true);
			break;
		case ProfileManager.eCurrencyType.Gold:
			format2 = GlobalStringData.GetLocalizedString(string.Format(format, "Gold"), true);
			break;
		case ProfileManager.eCurrencyType.Social:
			format2 = GlobalStringData.GetLocalizedString(string.Format(format, "Ticket"), true);
			break;
		}
		return string.Format(format2, quantity.ToString());
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x00116BD8 File Offset: 0x00114DD8
	public static string GetSpriteName(this ProfileManager.eCurrencyType currency)
	{
		switch (currency)
		{
		case ProfileManager.eCurrencyType.Hard:
			return "SWK_Icon_Currency_MoonStone";
		case ProfileManager.eCurrencyType.Gold:
			return "SWK_Icon_Currency_Gold";
		case ProfileManager.eCurrencyType.Social:
			return "Icon_RequisitionTicket";
		default:
			return string.Empty;
		}
	}
}
