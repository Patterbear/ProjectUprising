using System;
using EB;

// Token: 0x02000AB5 RID: 2741
public class TierUnlockedUI
{
	// Token: 0x06005436 RID: 21558 RVA: 0x001B2B28 File Offset: 0x001B0D28
	public static void ShowTierUnlock(int tier)
	{
		if (!UIWindowingSystem.Instance.IsLocked)
		{
			new UIModalModel
			{
				duration = 3f,
				visualStyle = eModalVisualStyle.ToastIcon,
				textTitle = "ID_UI_TIER_UNLOCKED",
				PreLocalizedTextBody = Localizer.Format("ID_UI_TIER_ITEM_AVAILABLE", new object[]
				{
					tier
				}),
				queued = true,
				iconTexture = UIConstants.GetShopTextureByScreen(eShopScreen.Gacha)
			}.CreateAndShow();
		}
	}
}
