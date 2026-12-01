using System;

// Token: 0x02000A9B RID: 2715
public static class eShopScreenExtensions
{
	// Token: 0x0600536F RID: 21359 RVA: 0x001AE8D0 File Offset: 0x001ACAD0
	public static string GetNameID(this eShopScreen screen)
	{
		switch (screen)
		{
		case eShopScreen.Main:
			return "ID_UIPREFAB_STORE";
		case eShopScreen.Featured:
			return "ID_UIPREFAB_FEATUREDITEMS";
		case eShopScreen.Moonstones:
			return "ID_UIPREFAB_MOONSTONES";
		case eShopScreen.Shards:
			return "ID_UIPREFAB_MASTERSHARDS";
		case eShopScreen.NatureShards:
			return "ID_UIPREFAB_NATURESHARDS";
		case eShopScreen.IceShards:
			return "ID_UIPREFAB_ICESHARDS";
		case eShopScreen.FireShards:
			return "ID_UIPREFAB_FIRESHARDS";
		case eShopScreen.ArcaneShards:
			return "ID_UIPREFAB_ARCANESHARDS";
		case eShopScreen.VoidShards:
			return "ID_UIPREFAB_VOIDSHARDS";
		case eShopScreen.Gacha:
			return "ID_UIPREFAB_SUPPLIES";
		default:
			return "ID_UIPREFAB_STORE";
		}
	}

	// Token: 0x06005370 RID: 21360 RVA: 0x001AE958 File Offset: 0x001ACB58
	public static eShopScreen GetPreviousScreen(this eShopScreen screen)
	{
		switch (screen)
		{
		case eShopScreen.NatureShards:
		case eShopScreen.IceShards:
		case eShopScreen.FireShards:
		case eShopScreen.ArcaneShards:
		case eShopScreen.VoidShards:
			return eShopScreen.Shards;
		}
		return eShopScreen.None;
	}

	// Token: 0x06005371 RID: 21361 RVA: 0x001AE9A0 File Offset: 0x001ACBA0
	public static string GetCategoryName(this eShopScreen screen)
	{
		switch (screen)
		{
		case eShopScreen.Featured:
			return "featured";
		case eShopScreen.Shards:
			return "shards";
		case eShopScreen.NatureShards:
			return "shards_nature";
		case eShopScreen.IceShards:
			return "shards_ice";
		case eShopScreen.FireShards:
			return "shards_fire";
		case eShopScreen.ArcaneShards:
			return "shards_arcane";
		case eShopScreen.VoidShards:
			return "shards_void";
		}
		return string.Empty;
	}

	// Token: 0x06005372 RID: 21362 RVA: 0x001AEA0C File Offset: 0x001ACC0C
	public static string GetArtPath(this eShopScreen screen)
	{
		foreach (eShopScreen eShopScreen in UIConstants.ShopStates)
		{
			if (screen == eShopScreen)
			{
				return UIConstants.GetShopTextureByScreen(screen);
			}
		}
		switch (screen)
		{
		case eShopScreen.Featured:
			return "Bundles/UI/UI_Rewards/Shop_Featured.png";
		case eShopScreen.Shards:
			return "Bundles/UI/UI_Dungeon_LargeTextures/ShopItem_Shards.png";
		case eShopScreen.NatureShards:
			return "Bundles/UI/UI_SpiritRealm_Icons/Icon_Shards_Nature_3.png";
		case eShopScreen.IceShards:
			return "Bundles/UI/UI_SpiritRealm_Icons/Icon_Shards_Water_3.png";
		case eShopScreen.FireShards:
			return "Bundles/UI/UI_SpiritRealm_Icons/Icon_Shards_Fire_3.png";
		case eShopScreen.ArcaneShards:
			return "Bundles/UI/UI_SpiritRealm_Icons/Icon_Shards_Arcane_3.png";
		case eShopScreen.VoidShards:
			return "Bundles/UI/UI_SpiritRealm_Icons/Icon_Shards_Void_3.png";
		case eShopScreen.Gacha:
			return "Bundles/UI/UI_Rewards/Shop_Gacha.png";
		}
		return string.Empty;
	}
}
