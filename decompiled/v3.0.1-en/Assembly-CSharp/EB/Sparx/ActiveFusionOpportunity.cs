using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200082A RID: 2090
	public class ActiveFusionOpportunity
	{
		// Token: 0x06003C75 RID: 15477 RVA: 0x0014DE38 File Offset: 0x0014C038
		public ActiveFusionOpportunity(Hashtable data)
		{
			this.Id = Dot.String("id", data, string.Empty);
			this.OpportunityGuid = Dot.String("guid", data, string.Empty);
			this.ExpiresAt = Dot.Integer("expiresAt", data, 0);
			this.HasAccepted = Dot.Bool("hasAccepted", data, false);
			this.HasCompleted = Dot.Bool("hasCompleted", data, false);
			this.HasCleanedUp = Dot.Bool("hasCleanedUp", data, false);
			this.HasProcced = Dot.Bool("hasProcced", data, false);
			this.Opportunity = new FusionOpportunity(Dot.Object("catalogData", data, null));
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x0014DEE8 File Offset: 0x0014C0E8
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x0014DEF0 File Offset: 0x0014C0F0
		public string Id { get; private set; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06003C78 RID: 15480 RVA: 0x0014DEFC File Offset: 0x0014C0FC
		// (set) Token: 0x06003C79 RID: 15481 RVA: 0x0014DF04 File Offset: 0x0014C104
		public string OpportunityGuid { get; private set; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x0014DF10 File Offset: 0x0014C110
		// (set) Token: 0x06003C7B RID: 15483 RVA: 0x0014DF18 File Offset: 0x0014C118
		public FusionOpportunity Opportunity { get; private set; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06003C7C RID: 15484 RVA: 0x0014DF24 File Offset: 0x0014C124
		// (set) Token: 0x06003C7D RID: 15485 RVA: 0x0014DF2C File Offset: 0x0014C12C
		public int ExpiresAt { get; private set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x0014DF38 File Offset: 0x0014C138
		// (set) Token: 0x06003C7F RID: 15487 RVA: 0x0014DF40 File Offset: 0x0014C140
		public bool HasAccepted { get; private set; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x0014DF4C File Offset: 0x0014C14C
		// (set) Token: 0x06003C81 RID: 15489 RVA: 0x0014DF54 File Offset: 0x0014C154
		public bool HasCompleted { get; private set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x0014DF60 File Offset: 0x0014C160
		// (set) Token: 0x06003C83 RID: 15491 RVA: 0x0014DF68 File Offset: 0x0014C168
		public bool HasCleanedUp { get; private set; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x0014DF74 File Offset: 0x0014C174
		// (set) Token: 0x06003C85 RID: 15493 RVA: 0x0014DF7C File Offset: 0x0014C17C
		public bool HasProcced { get; private set; }

		// Token: 0x06003C86 RID: 15494 RVA: 0x0014DF88 File Offset: 0x0014C188
		public void DEBUG_SET_HasAccepted()
		{
			this.HasAccepted = true;
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x0014DF94 File Offset: 0x0014C194
		public FusionMission GetMission()
		{
			List<FusionMission> missions = Hub.Instance.GetManager<FusionMissionsManager>().Missions;
			foreach (FusionMission fusionMission in missions)
			{
				if (fusionMission.OpportunityGuid == this.OpportunityGuid)
				{
					return fusionMission;
				}
			}
			return null;
		}
	}
}
