using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200082D RID: 2093
	public class FusionOpportunity : BaseFusionOpportunity
	{
		// Token: 0x06003C95 RID: 15509 RVA: 0x0014E17C File Offset: 0x0014C37C
		public FusionOpportunity(Hashtable data) : base(data)
		{
			string value = Dot.Loc("acceptMenuText", data, string.Empty);
			this.AcceptMenuText = FusionOpportunity.CacheStringOrReturnFind(value);
			this.Category = this.CategoryFromString(Dot.String("category", data, string.Empty));
			this.Type = Dot.Enum<eOpportunityType>("type", data, eOpportunityType.QuestLine);
			this.Duration = Dot.Integer("duration", data, 0);
			this.CleanUpOnCompletion = Dot.Bool("cleanUp", data, true);
			this.BattlePlanCost = Dot.Integer("battlePlanCost", data, 0);
			string value2 = Dot.String("greetingDialogue", data, string.Empty);
			this.GreetingDialogue = FusionOpportunity.CacheStringOrReturnFind(value2);
			eOpportunityType type = this.Type;
			if (type == eOpportunityType.QuestLine)
			{
				string id = Dot.String("typeValue", data, string.Empty);
				this.Quest = StoryDataInterface.FindQuestLine(id);
				if (this.Quest == null)
				{
					DebugSystem.LogError("Questline for Opportunity '{0}' does not exist", new object[]
					{
						base.Id
					});
				}
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06003C97 RID: 15511 RVA: 0x0014E298 File Offset: 0x0014C498
		// (set) Token: 0x06003C98 RID: 15512 RVA: 0x0014E2A0 File Offset: 0x0014C4A0
		public string AcceptMenuText { get; private set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x0014E2AC File Offset: 0x0014C4AC
		// (set) Token: 0x06003C9A RID: 15514 RVA: 0x0014E2B4 File Offset: 0x0014C4B4
		public eOpportunityCategory Category { get; private set; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06003C9B RID: 15515 RVA: 0x0014E2C0 File Offset: 0x0014C4C0
		// (set) Token: 0x06003C9C RID: 15516 RVA: 0x0014E2C8 File Offset: 0x0014C4C8
		public eOpportunityType Type { get; private set; }

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06003C9D RID: 15517 RVA: 0x0014E2D4 File Offset: 0x0014C4D4
		// (set) Token: 0x06003C9E RID: 15518 RVA: 0x0014E2DC File Offset: 0x0014C4DC
		public int Duration { get; private set; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x0014E2E8 File Offset: 0x0014C4E8
		// (set) Token: 0x06003CA0 RID: 15520 RVA: 0x0014E2F0 File Offset: 0x0014C4F0
		public bool CleanUpOnCompletion { get; private set; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x0014E2FC File Offset: 0x0014C4FC
		// (set) Token: 0x06003CA2 RID: 15522 RVA: 0x0014E304 File Offset: 0x0014C504
		public int BattlePlanCost { get; private set; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x0014E310 File Offset: 0x0014C510
		// (set) Token: 0x06003CA4 RID: 15524 RVA: 0x0014E318 File Offset: 0x0014C518
		public string GreetingDialogue { get; private set; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x0014E324 File Offset: 0x0014C524
		public string DisplayName
		{
			get
			{
				return (!(this.Quest == null)) ? this.Quest.DisplayName : string.Empty;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x0014E358 File Offset: 0x0014C558
		public bool ShowGreetingFlow
		{
			get
			{
				return this.Type != eOpportunityType.Merchant;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x0014E368 File Offset: 0x0014C568
		// (set) Token: 0x06003CA8 RID: 15528 RVA: 0x0014E370 File Offset: 0x0014C570
		public QuestLine Quest { get; private set; }

		// Token: 0x06003CA9 RID: 15529 RVA: 0x0014E37C File Offset: 0x0014C57C
		public static string CacheStringOrReturnFind(string value)
		{
			string text = FusionOpportunity.CachedStrings.Find((string x) => x == value);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			FusionOpportunity.CachedStrings.Add(value);
			return value;
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x0014E3D0 File Offset: 0x0014C5D0
		public eOpportunitySpawnLocationType GetSpawnLocation()
		{
			switch (this.Category)
			{
			case eOpportunityCategory.Cartel:
				return eOpportunitySpawnLocationType.Cartel;
			case eOpportunityCategory.Daily:
				return eOpportunitySpawnLocationType.Daily;
			case eOpportunityCategory.Imperial:
				return eOpportunitySpawnLocationType.Imperial;
			case eOpportunityCategory.Battle:
				if (this.Type == eOpportunityType.Merchant)
				{
					return eOpportunitySpawnLocationType.BattleMerchant;
				}
				return eOpportunitySpawnLocationType.BattleNPC;
			default:
				return eOpportunitySpawnLocationType.Daily;
			}
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x0014E418 File Offset: 0x0014C618
		public eOpportunityCategory CategoryFromString(string category)
		{
			switch (category)
			{
			case "Daily":
				return eOpportunityCategory.Daily;
			case "Cartel":
				return eOpportunityCategory.Cartel;
			case "Battle":
				return eOpportunityCategory.Battle;
			case "Imperial":
				return eOpportunityCategory.Imperial;
			}
			return eOpportunityCategory.Unknown;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x0014E4AC File Offset: 0x0014C6AC
		public string GetCategoryIcon()
		{
			switch (this.Category)
			{
			case eOpportunityCategory.Imperial:
				return "SWK_Icon_Imperial";
			case eOpportunityCategory.Battle:
				return "SWK_Icon_Resistance";
			}
			return "SWK_Icon_TabOpportunity";
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x0014E4EC File Offset: 0x0014C6EC
		public string GetCategoryBadgeTexture()
		{
			switch (this.Category)
			{
			case eOpportunityCategory.Cartel:
				return "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_cartelOpportunity.png";
			case eOpportunityCategory.Imperial:
				return "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_imperialOpportunity.png";
			case eOpportunityCategory.Battle:
				return "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_battleOpportunity.png";
			}
			return "Bundles/UI/UI_Dungeon_LargeTextures/ico_special_opportunity.png";
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x0014E534 File Offset: 0x0014C734
		public string GetCategoryName()
		{
			return "ID_Opportunity_" + this.Category.ToString();
		}

		// Token: 0x040045D8 RID: 17880
		public static List<string> CachedStrings = new List<string>();
	}
}
