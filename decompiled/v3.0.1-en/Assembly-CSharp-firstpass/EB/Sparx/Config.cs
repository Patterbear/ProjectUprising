using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004DD RID: 1245
	public class Config
	{
		// Token: 0x04001448 RID: 5192
		public string ApiEndpoint = string.Empty;

		// Token: 0x04001449 RID: 5193
		public Key ApiKey;

		// Token: 0x0400144A RID: 5194
		public int ApiKeepAlive = 45;

		// Token: 0x0400144B RID: 5195
		public string CertStore = "Certs";

		// Token: 0x0400144C RID: 5196
		public Language Locale = Language.English;

		// Token: 0x0400144D RID: 5197
		public bool LoadLocalizer = true;

		// Token: 0x0400144E RID: 5198
		public bool BackgroundOnPause = true;

		// Token: 0x0400144F RID: 5199
		public bool UsePush = true;

		// Token: 0x04001450 RID: 5200
		public SaveLoadManagerConfig SaveLoadConfig = new SaveLoadManagerConfig();

		// Token: 0x04001451 RID: 5201
		public PushManagerConfig PushManagerConfig = new PushManagerConfig();

		// Token: 0x04001452 RID: 5202
		public LoginConfig LoginConfig = new LoginConfig();

		// Token: 0x04001453 RID: 5203
		public GameManagerConfig GameManagerConfig = new GameManagerConfig();

		// Token: 0x04001454 RID: 5204
		public InventoryConfig InventoryConfig = new InventoryConfig();

		// Token: 0x04001455 RID: 5205
		public PaymentsConfig PaymentsConfig = new PaymentsConfig();

		// Token: 0x04001456 RID: 5206
		public PerformanceConfig PerformanceConfig = new PerformanceConfig();

		// Token: 0x04001457 RID: 5207
		public MOTDConfig MOTDConfig = new MOTDConfig();

		// Token: 0x04001458 RID: 5208
		public EventsConfig EventsConfig = new EventsConfig();

		// Token: 0x04001459 RID: 5209
		public AlliancesConfig AlliancesConfig = new AlliancesConfig();

		// Token: 0x0400145A RID: 5210
		public WebViewConfig WebViewConfig = new WebViewConfig();

		// Token: 0x0400145B RID: 5211
		public ChatConfig ChatConfig = new ChatConfig();

		// Token: 0x0400145C RID: 5212
		public RedeemerConfig RedeemerConfig = new RedeemerConfig();

		// Token: 0x0400145D RID: 5213
		public MessageConfig MessageConfig = new MessageConfig();

		// Token: 0x0400145E RID: 5214
		public AutoRefreshingConfig AutoRefreshingConfig = new AutoRefreshingConfig();

		// Token: 0x0400145F RID: 5215
		public GachaConfig GachaConfig = new GachaConfig();

		// Token: 0x04001460 RID: 5216
		public RateMyAppConfig RateMyAppConfig = new RateMyAppConfig();

		// Token: 0x04001461 RID: 5217
		public SkillTreesConfig SkillTreesConfig = new SkillTreesConfig();

		// Token: 0x04001462 RID: 5218
		public OTAConfig OTAConfig = new OTAConfig();

		// Token: 0x04001463 RID: 5219
		public GameStoreConfig GameStoreConfig = new GameStoreConfig();

		// Token: 0x04001464 RID: 5220
		public OffersConfig OffersConfig = new OffersConfig();

		// Token: 0x04001465 RID: 5221
		public NotificationConfig NotificationConfig = new NotificationConfig();

		// Token: 0x04001466 RID: 5222
		public AnnouncementConfig AnnouncementConfig = new AnnouncementConfig();

		// Token: 0x04001467 RID: 5223
		public PeriodicSubscriptionsConfig PeriodicSubscriptionsConfig = new PeriodicSubscriptionsConfig();

		// Token: 0x04001468 RID: 5224
		public LeaderboardS3Config LeaderboardsS3Config = new LeaderboardS3Config();

		// Token: 0x04001469 RID: 5225
		public bool UseGooglePlayGames = true;

		// Token: 0x0400146A RID: 5226
		public bool UseGameCenter = true;

		// Token: 0x0400146B RID: 5227
		public WalletConfig WalletConfig = new WalletConfig();

		// Token: 0x0400146C RID: 5228
		public Type HubType = typeof(SparxHub);

		// Token: 0x0400146D RID: 5229
		public List<Type> GameComponents = new List<Type>();
	}
}
