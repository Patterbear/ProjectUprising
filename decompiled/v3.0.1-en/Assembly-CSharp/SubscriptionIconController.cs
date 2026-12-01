using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A99 RID: 2713
public class SubscriptionIconController : MonoBehaviour, ITooltippable<string>, ITooltippable
{
	// Token: 0x17000D65 RID: 3429
	// (get) Token: 0x0600536A RID: 21354 RVA: 0x001AE804 File Offset: 0x001ACA04
	public string TooltipData
	{
		get
		{
			FusionGlobalSettingsData settings = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings;
			return string.Format(GlobalStringData.GetLocalizedString("ID_UI_SUBSCRIPTION_HINT", true), settings.SubscriptionDailyAmount, settings.SubscriptionDurationInDays);
		}
	}

	// Token: 0x0600536B RID: 21355 RVA: 0x001AE848 File Offset: 0x001ACA48
	public void ShowSubscriptionInStore()
	{
		StoreUIController.ShowStoreOnItem(eShopScreen.Moonstones, 0);
	}

	// Token: 0x0600536C RID: 21356 RVA: 0x001AE854 File Offset: 0x001ACA54
	private void Awake()
	{
		this.Update();
	}

	// Token: 0x0600536D RID: 21357 RVA: 0x001AE85C File Offset: 0x001ACA5C
	private void Update()
	{
		int subscriptionCooldownEnd = ProfileManager.Instance.SubscriptionCooldownEnd;
		if (subscriptionCooldownEnd > EB.Time.Now)
		{
			this.subscriptionTexture.color = Color.white;
			this.subscriptionLabel.LiteralText = UIUtils.GetLocalizedEndsInText(EB.Time.FromPosixTime(subscriptionCooldownEnd), true);
		}
		else
		{
			this.subscriptionTexture.color = Color.grey;
			this.subscriptionLabel.LiteralText = string.Empty;
		}
	}

	// Token: 0x0600536E RID: 21358 RVA: 0x001AE8CC File Offset: 0x001ACACC
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x040057F6 RID: 22518
	public UITextureAsync subscriptionTexture;

	// Token: 0x040057F7 RID: 22519
	public UILabel subscriptionLabel;
}
