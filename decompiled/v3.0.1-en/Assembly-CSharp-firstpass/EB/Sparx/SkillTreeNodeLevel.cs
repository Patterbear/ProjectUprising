using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005A4 RID: 1444
	public class SkillTreeNodeLevel : Dot.IDotListItem
	{
		// Token: 0x060027FB RID: 10235 RVA: 0x000A29B0 File Offset: 0x000A0BB0
		public SkillTreeNodeLevel(Hashtable data = null)
		{
			this.nodeId = Dot.String("nodeId", data, null);
			this.localizedDescription = Dot.Loc("description", data, null);
			if (this.nodeId == null)
			{
				this.nodeId = Dot.String("id", data, string.Empty);
			}
			this.nodeLevel = Dot.Integer("level", data, -1);
			if (this.nodeLevel < 0)
			{
				this.nodeLevel = Dot.Integer("lvl", data, 0);
			}
			this.reqLevel = Dot.Integer("reqLvl", data, 0);
			this.cost = Dot.List<RedeemerItem>("cost", data, new List<RedeemerItem>(), false);
			this.unlockCost = Dot.List<RedeemerItem>("unlockCost", data, new List<RedeemerItem>(), false);
			this.reqNodes = Dot.List<STNodeLevelRef>("reqNodes", data, new List<STNodeLevelRef>(), false);
			this.grants = Dot.List<RedeemerItem>("grants", data, new List<RedeemerItem>(), false);
			this.unGrants = Dot.List<RedeemerItem>("ungrants", data, new List<RedeemerItem>(), false);
			this.reqClassSpend = Dot.List<SkillTreeNodeLevel.ReqClassSpend>("reqClassSpend", data, new List<SkillTreeNodeLevel.ReqClassSpend>(), false);
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x000A2AD4 File Offset: 0x000A0CD4
		public override string ToString()
		{
			return string.Format("NodeLevel - id: {0} level: {1} unlocked: {2} active: {3}", new object[]
			{
				this.nodeId,
				this.nodeLevel,
				this.unlocked,
				this.active
			});
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x000A2B24 File Offset: 0x000A0D24
		public bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x000A2B28 File Offset: 0x000A0D28
		public bool IsMissingRequiredNodeLevels
		{
			get
			{
				foreach (STNodeLevelRef stnodeLevelRef in this.reqNodes)
				{
					SkillTreeNodeLevel nodeLevelDetails = SkillTreesManager.Instance.db.GetNodeLevelDetails(stnodeLevelRef.nodeId, stnodeLevelRef.nodeLevel);
					if (nodeLevelDetails == null)
					{
						Debug.LogError("SkillTreeManager: Invalid node level ref " + stnodeLevelRef.nodeId + " level " + stnodeLevelRef.nodeLevel.ToString(), new object[0]);
					}
					if (nodeLevelDetails == null || !nodeLevelDetails.active)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x000A2BF4 File Offset: 0x000A0DF4
		public bool IsAvailableToActivate
		{
			get
			{
				return this.unlocked && !this.IsMissingRequiredNodeLevels;
			}
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000A2C10 File Offset: 0x000A0E10
		public List<SkillTreeNodeLevel> MissingRequiredNodeLevels()
		{
			List<SkillTreeNodeLevel> list = new List<SkillTreeNodeLevel>();
			foreach (STNodeLevelRef stnodeLevelRef in this.reqNodes)
			{
				SkillTreeNodeLevel nodeLevelDetails = SkillTreesManager.Instance.db.GetNodeLevelDetails(stnodeLevelRef.nodeId, stnodeLevelRef.nodeLevel);
				if (nodeLevelDetails == null)
				{
					Debug.LogError("SkillTreeManager: Invalid node level ref " + stnodeLevelRef.nodeId + " level " + stnodeLevelRef.nodeLevel.ToString(), new object[0]);
				}
				if (!nodeLevelDetails.active)
				{
					list.Add(nodeLevelDetails);
				}
			}
			return list;
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x000A2CDC File Offset: 0x000A0EDC
		public bool RequiredClassSpendMet(SkillTreesDB db)
		{
			foreach (SkillTreeNodeLevel.ReqClassSpend reqClassSpend in this.reqClassSpend)
			{
				int spinvestmentForClass = db.GetSPInvestmentForClass(reqClassSpend.classId);
				if (spinvestmentForClass < reqClassSpend.spend)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001877 RID: 6263
		public string nodeId;

		// Token: 0x04001878 RID: 6264
		public string localizedDescription;

		// Token: 0x04001879 RID: 6265
		public int nodeLevel;

		// Token: 0x0400187A RID: 6266
		public int reqLevel;

		// Token: 0x0400187B RID: 6267
		public List<RedeemerItem> unlockCost;

		// Token: 0x0400187C RID: 6268
		public List<RedeemerItem> cost;

		// Token: 0x0400187D RID: 6269
		public List<RedeemerItem> grants;

		// Token: 0x0400187E RID: 6270
		public List<RedeemerItem> unGrants;

		// Token: 0x0400187F RID: 6271
		public List<STNodeLevelRef> reqNodes;

		// Token: 0x04001880 RID: 6272
		public List<SkillTreeNodeLevel.ReqClassSpend> reqClassSpend;

		// Token: 0x04001881 RID: 6273
		public bool unlocked;

		// Token: 0x04001882 RID: 6274
		public bool active;

		// Token: 0x020005A5 RID: 1445
		public struct ReqClassSpend : Dot.IDotListItem
		{
			// Token: 0x06002802 RID: 10242 RVA: 0x000A2D60 File Offset: 0x000A0F60
			public ReqClassSpend(Hashtable data = null)
			{
				this.classId = Dot.String("classId", data, string.Empty);
				this.spend = Dot.Integer("value", data, 0);
			}

			// Token: 0x17000678 RID: 1656
			// (get) Token: 0x06002803 RID: 10243 RVA: 0x000A2D98 File Offset: 0x000A0F98
			public bool IsValid
			{
				get
				{
					return true;
				}
			}

			// Token: 0x04001883 RID: 6275
			public string classId;

			// Token: 0x04001884 RID: 6276
			public int spend;
		}
	}
}
