using System;
using System.Collections.Generic;
using EB.Net;
using GooglePlayGames.Android;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020004DF RID: 1247
	public class Hub : MonoBehaviour
	{
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001F5A RID: 8026 RVA: 0x000826BC File Offset: 0x000808BC
		// (remove) Token: 0x06001F5B RID: 8027 RVA: 0x000826D8 File Offset: 0x000808D8
		public event Action OnUpdate;

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x000826F4 File Offset: 0x000808F4
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x000826FC File Offset: 0x000808FC
		public static Hub Instance { get; private set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x00082704 File Offset: 0x00080904
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x0008270C File Offset: 0x0008090C
		public Config Config { get; private set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x00082718 File Offset: 0x00080918
		// (set) Token: 0x06001F61 RID: 8033 RVA: 0x00082720 File Offset: 0x00080920
		public HubState State { get; private set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0008272C File Offset: 0x0008092C
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x00082734 File Offset: 0x00080934
		public BenchmarkManager BenchmarkManager { get; private set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x00082740 File Offset: 0x00080940
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x00082748 File Offset: 0x00080948
		public EndPoint ApiEndPoint { get; private set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x00082754 File Offset: 0x00080954
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x0008275C File Offset: 0x0008095C
		public LoginManager LoginManager { get; private set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x00082768 File Offset: 0x00080968
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x00082770 File Offset: 0x00080970
		public TosManager TosManager { get; private set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0008277C File Offset: 0x0008097C
		// (set) Token: 0x06001F6B RID: 8043 RVA: 0x00082784 File Offset: 0x00080984
		public UserManager UserManager { get; private set; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x00082790 File Offset: 0x00080990
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x00082798 File Offset: 0x00080998
		public UserProfileManager UserProfileManager { get; private set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x000827A4 File Offset: 0x000809A4
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x000827AC File Offset: 0x000809AC
		public UserTitleManager UserTitleManager { get; private set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000827B8 File Offset: 0x000809B8
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x000827C0 File Offset: 0x000809C0
		public GameManager GameManager { get; private set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x000827CC File Offset: 0x000809CC
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x000827D4 File Offset: 0x000809D4
		public DataManager DataManager { get; private set; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x000827E0 File Offset: 0x000809E0
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x000827E8 File Offset: 0x000809E8
		public SaveLoadManager SaveLoadManager { get; private set; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x000827F4 File Offset: 0x000809F4
		// (set) Token: 0x06001F77 RID: 8055 RVA: 0x000827FC File Offset: 0x000809FC
		public PushManager PushManager { get; private set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x00082808 File Offset: 0x00080A08
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x00082810 File Offset: 0x00080A10
		public InventoryManager InventoryManager { get; private set; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x0008281C File Offset: 0x00080A1C
		// (set) Token: 0x06001F7B RID: 8059 RVA: 0x00082824 File Offset: 0x00080A24
		public PaymentsManager PaymentsManager { get; private set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x00082830 File Offset: 0x00080A30
		// (set) Token: 0x06001F7D RID: 8061 RVA: 0x00082838 File Offset: 0x00080A38
		public GameCenterManager GameCenterManager { get; private set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x00082844 File Offset: 0x00080A44
		// (set) Token: 0x06001F7F RID: 8063 RVA: 0x0008284C File Offset: 0x00080A4C
		public GameEntitlementsManager GameEntitlementsManager { get; private set; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x00082858 File Offset: 0x00080A58
		// (set) Token: 0x06001F81 RID: 8065 RVA: 0x00082860 File Offset: 0x00080A60
		public GameStoreManager GameStoreManager { get; private set; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0008286C File Offset: 0x00080A6C
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x00082874 File Offset: 0x00080A74
		public TelemetryManager TelemetryManager { get; private set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x00082880 File Offset: 0x00080A80
		// (set) Token: 0x06001F85 RID: 8069 RVA: 0x00082888 File Offset: 0x00080A88
		public LeaderboardManager LeaderboardManager { get; private set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x00082894 File Offset: 0x00080A94
		// (set) Token: 0x06001F87 RID: 8071 RVA: 0x0008289C File Offset: 0x00080A9C
		public LeaderboardS3Manager LeaderboardS3Manager { get; private set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x000828A8 File Offset: 0x00080AA8
		// (set) Token: 0x06001F89 RID: 8073 RVA: 0x000828B0 File Offset: 0x00080AB0
		public TuningManager TuningManager { get; private set; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x000828BC File Offset: 0x00080ABC
		// (set) Token: 0x06001F8B RID: 8075 RVA: 0x000828C4 File Offset: 0x00080AC4
		public FacebookManager FacebookManager { get; private set; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x000828D0 File Offset: 0x00080AD0
		// (set) Token: 0x06001F8D RID: 8077 RVA: 0x000828D8 File Offset: 0x00080AD8
		public GachaManager GachaManager { get; private set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x000828E4 File Offset: 0x00080AE4
		// (set) Token: 0x06001F8F RID: 8079 RVA: 0x000828EC File Offset: 0x00080AEC
		public PerformanceManager PerformanceManager { get; private set; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001F90 RID: 8080 RVA: 0x000828F8 File Offset: 0x00080AF8
		// (set) Token: 0x06001F91 RID: 8081 RVA: 0x00082900 File Offset: 0x00080B00
		public ObjectivesManager ObjectivesManager { get; private set; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x0008290C File Offset: 0x00080B0C
		// (set) Token: 0x06001F93 RID: 8083 RVA: 0x00082914 File Offset: 0x00080B14
		public MOTDManager MOTDManager { get; private set; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x00082920 File Offset: 0x00080B20
		// (set) Token: 0x06001F95 RID: 8085 RVA: 0x00082928 File Offset: 0x00080B28
		public WebViewManager WebViewManager { get; private set; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x00082934 File Offset: 0x00080B34
		// (set) Token: 0x06001F97 RID: 8087 RVA: 0x0008293C File Offset: 0x00080B3C
		public SodaManager SodaManager { get; private set; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001F98 RID: 8088 RVA: 0x00082948 File Offset: 0x00080B48
		// (set) Token: 0x06001F99 RID: 8089 RVA: 0x00082950 File Offset: 0x00080B50
		public LoginRewardsManager LoginRewardsManager { get; private set; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x0008295C File Offset: 0x00080B5C
		// (set) Token: 0x06001F9B RID: 8091 RVA: 0x00082964 File Offset: 0x00080B64
		public RedeemerManager RedeemerManager { get; private set; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001F9C RID: 8092 RVA: 0x00082970 File Offset: 0x00080B70
		// (set) Token: 0x06001F9D RID: 8093 RVA: 0x00082978 File Offset: 0x00080B78
		public LevelRewardsManager LevelRewardsManager { get; private set; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x00082984 File Offset: 0x00080B84
		// (set) Token: 0x06001F9F RID: 8095 RVA: 0x0008298C File Offset: 0x00080B8C
		public ResourcesManager ResourcesManager { get; private set; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001FA0 RID: 8096 RVA: 0x00082998 File Offset: 0x00080B98
		// (set) Token: 0x06001FA1 RID: 8097 RVA: 0x000829A0 File Offset: 0x00080BA0
		public EventsManager EventsManager { get; private set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x000829AC File Offset: 0x00080BAC
		// (set) Token: 0x06001FA3 RID: 8099 RVA: 0x000829B4 File Offset: 0x00080BB4
		public PrizesManager PrizesManager { get; private set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x000829C0 File Offset: 0x00080BC0
		// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x000829C8 File Offset: 0x00080BC8
		public ChatManager ChatManager { get; private set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x000829D4 File Offset: 0x00080BD4
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x000829DC File Offset: 0x00080BDC
		public MatchManager MatchManager { get; private set; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x000829E8 File Offset: 0x00080BE8
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x000829F0 File Offset: 0x00080BF0
		public TutorialManager TutorialManager { get; private set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x000829FC File Offset: 0x00080BFC
		// (set) Token: 0x06001FAB RID: 8107 RVA: 0x00082A04 File Offset: 0x00080C04
		public MessageManager MessageManager { get; private set; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x00082A10 File Offset: 0x00080C10
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x00082A18 File Offset: 0x00080C18
		public StatsManager StatsManager { get; private set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x00082A24 File Offset: 0x00080C24
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x00082A2C File Offset: 0x00080C2C
		public URLManager URLManager { get; private set; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x00082A38 File Offset: 0x00080C38
		// (set) Token: 0x06001FB1 RID: 8113 RVA: 0x00082A40 File Offset: 0x00080C40
		public NotificationsManager NotificationsManager { get; private set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x00082A4C File Offset: 0x00080C4C
		// (set) Token: 0x06001FB3 RID: 8115 RVA: 0x00082A54 File Offset: 0x00080C54
		public OffersManager OffersManager { get; private set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x00082A60 File Offset: 0x00080C60
		// (set) Token: 0x06001FB5 RID: 8117 RVA: 0x00082A68 File Offset: 0x00080C68
		public RateMyAppManager RateMyAppManager { get; private set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x00082A74 File Offset: 0x00080C74
		// (set) Token: 0x06001FB7 RID: 8119 RVA: 0x00082A7C File Offset: 0x00080C7C
		public GooglePlayGamesManager GooglePlayGamesManager { get; private set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x00082A88 File Offset: 0x00080C88
		// (set) Token: 0x06001FB9 RID: 8121 RVA: 0x00082A90 File Offset: 0x00080C90
		public KabamSignupManager KabamSignupManager { get; private set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x00082A9C File Offset: 0x00080C9C
		// (set) Token: 0x06001FBB RID: 8123 RVA: 0x00082AA4 File Offset: 0x00080CA4
		public FactionsManager FactionsManager { get; private set; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x00082AB0 File Offset: 0x00080CB0
		// (set) Token: 0x06001FBD RID: 8125 RVA: 0x00082AB8 File Offset: 0x00080CB8
		public AutoRefreshingController AutoRefreshingController { get; private set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x00082AC4 File Offset: 0x00080CC4
		// (set) Token: 0x06001FBF RID: 8127 RVA: 0x00082ACC File Offset: 0x00080CCC
		public AlliancesManager AlliancesManager { get; private set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x00082AD8 File Offset: 0x00080CD8
		// (set) Token: 0x06001FC1 RID: 8129 RVA: 0x00082AE0 File Offset: 0x00080CE0
		public SkillTreesManager SkillTreesManager { get; private set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x00082AEC File Offset: 0x00080CEC
		// (set) Token: 0x06001FC3 RID: 8131 RVA: 0x00082AF4 File Offset: 0x00080CF4
		public InvitesManager InvitesManager { get; private set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x00082B00 File Offset: 0x00080D00
		// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x00082B08 File Offset: 0x00080D08
		public BuffsManager BuffsManager { get; private set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x00082B14 File Offset: 0x00080D14
		// (set) Token: 0x06001FC7 RID: 8135 RVA: 0x00082B1C File Offset: 0x00080D1C
		public OTAManager OTAManager { get; private set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x00082B28 File Offset: 0x00080D28
		// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x00082B30 File Offset: 0x00080D30
		public AnnouncementManager AnnouncementManager { get; private set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x00082B3C File Offset: 0x00080D3C
		// (set) Token: 0x06001FCB RID: 8139 RVA: 0x00082B44 File Offset: 0x00080D44
		public DeepLinkingManager DeepLinkingManager { get; private set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x00082B50 File Offset: 0x00080D50
		// (set) Token: 0x06001FCD RID: 8141 RVA: 0x00082B58 File Offset: 0x00080D58
		public PeriodicSubscriptionsManager PeriodicSubscriptionsManager { get; private set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x00082B64 File Offset: 0x00080D64
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x00082B6C File Offset: 0x00080D6C
		public WalletManager WalletManager { get; private set; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x00082B78 File Offset: 0x00080D78
		public Manager[] Managers
		{
			get
			{
				return this._managers.ToArray();
			}
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x00082B88 File Offset: 0x00080D88
		public static Hub Create(Config config)
		{
			if (Hub.Instance != null)
			{
				throw new ApplicationException("Sparx is already initialized");
			}
			TcpClientFactory.LoadCertStore(config.CertStore);
			new GameObject("sparxhub", new Type[]
			{
				config.HubType
			});
			Hub.Instance.Initialize(config);
			return Hub.Instance;
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x00082BE8 File Offset: 0x00080DE8
		private void Initialize(Config config)
		{
			this.Config = config;
			BugReport.Init(config.ApiEndpoint + "/bugs");
			if (config.LoadLocalizer)
			{
				Localizer.LoadStrings(this.Config.Locale, "sparx");
			}
			EndPointOptions options = new EndPointOptions
			{
				Key = config.ApiKey.Value
			};
			if (config.ApiKeepAlive > 0)
			{
				options.KeepAlive = true;
				options.KeepAliveUrl = "/util/ping";
				options.KeepAliveInterval = config.ApiKeepAlive;
			}
			this.ApiEndPoint = EndPointFactory.Create(config.ApiEndpoint, options);
			Memory.OnBreach += delegate()
			{
				this.FatalError("ID_SPARX_ERROR_MEMORY");
			};
			this.InitializeComponents();
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x00082CA8 File Offset: 0x00080EA8
		protected virtual void InitializeComponents()
		{
			this.URLManager = this.AddManager<URLManager>();
			this.AutoRefreshingController = this.AddManager<AutoRefreshingController>();
			if (this.Config.OTAConfig.Enabled)
			{
				this.OTAManager = this.AddManager<OTAManager>();
			}
			this.BenchmarkManager = this.AddManager<BenchmarkManager>();
			this.TuningManager = this.AddManager<TuningManager>();
			this.TelemetryManager = this.AddManager<TelemetryManager>();
			this.UserManager = this.AddManager<UserManager>();
			this.UserProfileManager = this.AddManager<UserProfileManager>();
			this.UserTitleManager = this.AddManager<UserTitleManager>();
			this.LoginManager = this.AddManager<LoginManager>();
			this.TosManager = this.AddManager<TosManager>();
			this.DataManager = this.AddManager<DataManager>();
			this.SaveLoadManager = this.AddManager<SaveLoadManager>();
			this.PaymentsManager = this.AddManager<PaymentsManager>();
			this.LeaderboardManager = this.AddManager<LeaderboardManager>();
			this.LeaderboardS3Manager = this.AddManager<LeaderboardS3Manager>();
			this.FacebookManager = this.AddManager<FacebookManager>();
			this.GachaManager = this.AddManager<GachaManager>();
			this.GameEntitlementsManager = this.AddManager<GameEntitlementsManager>();
			this.GameStoreManager = this.AddManager<GameStoreManager>();
			this.PerformanceManager = this.AddManager<PerformanceManager>();
			this.ObjectivesManager = this.AddManager<ObjectivesManager>();
			this.MOTDManager = this.AddManager<MOTDManager>();
			this.WebViewManager = this.AddManager<WebViewManager>();
			this.SodaManager = this.AddManager<SodaManager>();
			this.LoginRewardsManager = this.AddManager<LoginRewardsManager>();
			this.RedeemerManager = this.AddManager<RedeemerManager>();
			this.LevelRewardsManager = this.AddManager<LevelRewardsManager>();
			this.ResourcesManager = this.AddManager<ResourcesManager>();
			this.EventsManager = this.AddManager<EventsManager>();
			this.PrizesManager = this.AddManager<PrizesManager>();
			this.ChatManager = this.AddManager<ChatManager>();
			this.MatchManager = this.AddManager<MatchManager>();
			this.TutorialManager = this.AddManager<TutorialManager>();
			this.MessageManager = this.AddManager<MessageManager>();
			this.StatsManager = this.AddManager<StatsManager>();
			this.NotificationsManager = this.AddManager<NotificationsManager>();
			this.OffersManager = this.AddManager<OffersManager>();
			this.RateMyAppManager = this.AddManager<RateMyAppManager>();
			this.AlliancesManager = this.AddManager<AlliancesManager>();
			this.KabamSignupManager = this.AddManager<KabamSignupManager>();
			this.AnnouncementManager = this.AddManager<AnnouncementManager>();
			this.DeepLinkingManager = this.AddManager<DeepLinkingManager>();
			this.FactionsManager = this.AddManager<FactionsManager>();
			this.FactionsManager = this.AddManager<FactionsManager>();
			this.PeriodicSubscriptionsManager = this.AddManager<PeriodicSubscriptionsManager>();
			this.AddManager<LocalizationManager>();
			if (this.Config.SkillTreesConfig.Enabled)
			{
				this.SkillTreesManager = this.AddManager<SkillTreesManager>();
			}
			this.InvitesManager = this.AddManager<InvitesManager>();
			this.BuffsManager = this.AddManager<BuffsManager>();
			bool flag = AndroidClient.SkipPlayServicesInitialization();
			if (this.Config.UseGooglePlayGames && !flag)
			{
				this.GooglePlayGamesManager = this.AddManager<GooglePlayGamesManager>();
			}
			if (this.Config.UseGameCenter && !flag)
			{
				this.GameCenterManager = this.AddManager<GameCenterManager>();
			}
			if (this.Config.GameManagerConfig.Enabled)
			{
				this.GameManager = this.AddManager<GameManager>();
			}
			if (this.Config.UsePush)
			{
				this.PushManager = this.AddManager<PushManager>();
			}
			if (this.Config.WalletConfig.Enabled)
			{
				this.WalletManager = this.AddManager<WalletManager>();
			}
			if (this.Config.InventoryConfig.Enabled)
			{
				this.InventoryManager = this.AddManager<InventoryManager>();
			}
			foreach (Type type in this.Config.GameComponents)
			{
				this.AddManager<Manager>(type);
			}
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0008305C File Offset: 0x0008125C
		protected T AddManager<T>() where T : Manager, new()
		{
			return this.AddManager<T>(typeof(T));
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x00083070 File Offset: 0x00081270
		protected T AddManager<T>(Type type) where T : Manager
		{
			T t = (T)((object)Activator.CreateInstance(type));
			t.Initialize(this.Config);
			this.AddManager(t);
			BenchmarkManager.GlobalLoadTimer.AddLabel("AddManager", type.Name);
			return t;
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x000830C0 File Offset: 0x000812C0
		public Manager GetManager(string name)
		{
			string b = "EB.Sparx." + name;
			foreach (Manager manager in this._managers)
			{
				string name2 = manager.GetType().Name;
				if (name2 == name || name2 == b)
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x0008315C File Offset: 0x0008135C
		public Manager GetManager(Type type)
		{
			foreach (Manager manager in this._managers)
			{
				if (manager.GetType() == type || manager.GetType().IsSubclassOf(type))
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000831E4 File Offset: 0x000813E4
		public T GetManager<T>() where T : Manager
		{
			return (T)((object)this.GetManager(typeof(T)));
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000831FC File Offset: 0x000813FC
		private void AddManager(Manager manager)
		{
			this._managers.Add(manager);
			if (manager is SubSystem)
			{
				this._subsystems.Add((SubSystem)manager);
			}
			if (manager is Updatable)
			{
				this._update.Add((Updatable)manager);
			}
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x00083250 File Offset: 0x00081450
		private void AddUpdatable(Updatable updatable)
		{
			this._update.Add(updatable);
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x00083260 File Offset: 0x00081460
		private void OnDestroy()
		{
			this.ApiEndPoint.Dispose();
			foreach (Manager manager in this._managers)
			{
				manager.Dispose();
			}
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000832D0 File Offset: 0x000814D0
		private void OnLoginStateChanged(LoginState state)
		{
			BenchmarkManager.GlobalLoadTimer.AddLabel("LoginState." + state.ToString(), string.Empty);
			switch (state)
			{
			case LoginState.Initializing:
			case LoginState.Initialized:
			case LoginState.Authenticating:
				this.State = HubState.LoggingIn;
				break;
			case LoginState.LoggedIn:
				this.SubSystemConnect();
				break;
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x0008333C File Offset: 0x0008153C
		public void FatalError(string error)
		{
			this.FatalError(error, null);
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x00083348 File Offset: 0x00081548
		public void FatalError(string error, Response response)
		{
			if (this.State == HubState.Idle)
			{
				Debug.Log("[SparxHub] Skipping fatal error because we are idle", new object[0]);
				return;
			}
			Debug.LogError("[SparxHub] Sparx Fatal Error: " + error, new object[0]);
			bool flag = this.State == HubState.Connected;
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				if (flag)
				{
					this.Config.LoginConfig.Listener.OnDisconnected(error, response);
				}
				else
				{
					this.Config.LoginConfig.Listener.OnLoginFailed(error, response);
				}
			}
			this.SubSystemDisconnect(false);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000833F0 File Offset: 0x000815F0
		public void Logout()
		{
			this.Disconnect(true);
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000833FC File Offset: 0x000815FC
		public void Login()
		{
			this.LoginManager.Login();
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x0008340C File Offset: 0x0008160C
		public void Disconnect(bool isLogout)
		{
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				this.Config.LoginConfig.Listener.OnDisconnected(string.Empty);
			}
			this.SubSystemDisconnect(isLogout);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x00083458 File Offset: 0x00081658
		private void SubSystemConnect()
		{
			Debug.Log("[SparxHub] SubSystemConnect", new object[0]);
			this.State = HubState.Connecting;
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.State = SubSystemState.Connecting;
				subSystem.Connect();
				BenchmarkManager.GlobalLoadTimer.AddLabel("SubSystemConnect", subSystem.GetType().Name);
			}
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000834F8 File Offset: 0x000816F8
		private void SubSystemConnecting()
		{
			bool flag = true;
			foreach (SubSystem subSystem in this._subsystems)
			{
				switch (subSystem.State)
				{
				case SubSystemState.Disconnected:
					Debug.Log("[SparxHub] System {0} is not connected", new object[]
					{
						subSystem.Name
					});
					flag = false;
					break;
				case SubSystemState.Connecting:
					flag = false;
					break;
				case SubSystemState.Error:
					this.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
					return;
				}
			}
			if (flag)
			{
				Debug.Log("[SparxHub] SubSystemConnected", new object[0]);
				this.State = HubState.Connected;
				BenchmarkManager.GlobalLoadTimer.AddLabel("HubState.Connected", string.Empty);
				this.ApiEndPoint.StartKeepAlive();
				if (this.Config.LoginConfig.Listener != null)
				{
					this.Config.LoginConfig.Listener.OnLoggedIn();
				}
				foreach (Manager manager in this._managers)
				{
					manager.OnLoggedIn();
					BenchmarkManager.GlobalLoadTimer.AddLabel("OnLoggedIn", manager.GetType().Name);
				}
			}
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00083694 File Offset: 0x00081894
		private void SubSystemUpdate()
		{
			bool flag = this.State >= HubState.Connecting;
			for (int i = 0; i < this._update.Count; i++)
			{
				Updatable updatable = this._update[i];
				if (updatable.UpdateOffline || flag)
				{
					updatable.Update();
				}
			}
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000836F0 File Offset: 0x000818F0
		private void SubSystemDisconnect(bool isLogout)
		{
			Debug.Log("[SparxHub] SubSystemDisconnect", new object[0]);
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.Disconnect(isLogout);
				subSystem.State = SubSystemState.Disconnected;
			}
			this.ApiEndPoint.StopKeepAlive();
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x00083778 File Offset: 0x00081978
		private void Update()
		{
			this.SubSystemUpdate();
			HubState state = this.State;
			if (state == HubState.Connecting)
			{
				this.SubSystemConnecting();
			}
			if (this.OnUpdate != null)
			{
				this.OnUpdate();
			}
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000837C0 File Offset: 0x000819C0
		private void Awake()
		{
			Hub.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000837D4 File Offset: 0x000819D4
		private void OnApplicationPause(bool pause)
		{
			BenchmarkManager.GlobalLoadTimer.Pause(pause);
			Debug.LogWarning("[SparxHub] OnApplicationPause:  " + pause, new object[0]);
			if (this.Config.BackgroundOnPause && pause)
			{
				foreach (Manager manager in this._managers)
				{
					manager.OnEnteredBackground();
				}
				this._wasLoggedIn = (this.State == HubState.Connected);
				this._enteredBackground = Time.Now;
				this.ApiEndPoint.StopKeepAlive();
			}
			else if (this.Config.BackgroundOnPause && !pause)
			{
				foreach (Manager manager2 in this._managers)
				{
					manager2.OnEnteredForeground();
				}
				if (this._enteredBackground == 0)
				{
					return;
				}
				int num = Time.Since(this._enteredBackground);
				Debug.Log("[SparxHub] since: " + num, new object[0]);
				Debug.Log("[SparxHub] reachability: " + Application.internetReachability, new object[0]);
				Debug.Log("[SparxHub] _wasLoggedIn:" + this._wasLoggedIn, new object[0]);
				if (this._wasLoggedIn)
				{
					Request request = this.ApiEndPoint.Post("/util/ping");
					this.ApiEndPoint.Service(request, delegate(Response r)
					{
						if (r.sucessful)
						{
							Debug.Log("[SparxHub] ping is ok!", new object[0]);
							this.ApiEndPoint.StartKeepAlive();
						}
						else
						{
							Debug.Log("[SparxHub] Relogin", new object[0]);
							this.Disconnect(false);
						}
					});
				}
				this._enteredBackground = 0;
			}
		}

		// Token: 0x04001473 RID: 5235
		private List<Manager> _managers = new List<Manager>();

		// Token: 0x04001474 RID: 5236
		private List<SubSystem> _subsystems = new List<SubSystem>();

		// Token: 0x04001475 RID: 5237
		private List<Updatable> _update = new List<Updatable>();

		// Token: 0x04001476 RID: 5238
		private bool _wasLoggedIn;

		// Token: 0x04001477 RID: 5239
		private int _enteredBackground;
	}
}
