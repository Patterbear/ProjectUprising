using System;

// Token: 0x02000AEB RID: 2795
public static class CurrencyTabExtensions
{
	// Token: 0x06005588 RID: 21896 RVA: 0x001B8AB4 File Offset: 0x001B6CB4
	public static string GetTitle(this UICurrencyContainer.eCurrencyTab tab)
	{
		switch (tab)
		{
		case UICurrencyContainer.eCurrencyTab.Faction:
			return "ID_UIPREFAB_FactionCurrencies";
		case UICurrencyContainer.eCurrencyTab.Medals:
			return "ID_UIPREFAB_MedalsCurrencies";
		case UICurrencyContainer.eCurrencyTab.Trophies:
			return "ID_UIPREFAB_TrophiesCurrencies";
		}
		return "ID_UIPREFAB_GeneralCurrencies";
	}

	// Token: 0x04005A78 RID: 23160
	private const string ID_UIPREFAB_GeneralCurrencies = "ID_UIPREFAB_GeneralCurrencies";

	// Token: 0x04005A79 RID: 23161
	private const string ID_UIPREFAB_FactionCurrencies = "ID_UIPREFAB_FactionCurrencies";

	// Token: 0x04005A7A RID: 23162
	private const string ID_UIPREFAB_MedalsCurrencies = "ID_UIPREFAB_MedalsCurrencies";

	// Token: 0x04005A7B RID: 23163
	private const string ID_UIPREFAB_TrophiesCurrencies = "ID_UIPREFAB_TrophiesCurrencies";
}
