using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005AD RID: 1453
	public class SkillTree
	{
		// Token: 0x0600280B RID: 10251 RVA: 0x000A3178 File Offset: 0x000A1378
		public SkillTree(Hashtable data, SkillTreesDB db)
		{
			this.id = Dot.String("id", data, string.Empty);
			this.localizedName = Dot.Loc("name", data, string.Empty);
			this.localizedDescription = Dot.Loc("description", data, string.Empty);
			this.classId = Dot.String("classId", data, string.Empty);
			this.layoutData = new SkillTreeLayoutData(Dot.Object("layoutData", data, Dot.EmptyObject));
			this.alternateRespecCost = Dot.List<RedeemerItem>("alternate_respec_cost", data, new List<RedeemerItem>(), false);
			this.spInvestment = 0;
			this.specVersion = -1;
			if (db != null)
			{
				this.treeClass = db.GetSkillTreeClass(this.classId);
			}
			this.nodes = new List<SkillTreeNode>();
			List<string> list = Dot.StringList("nodes", data, new List<string>());
			foreach (string nodeId in list)
			{
				SkillTreeNode nodeDetails = db.GetNodeDetails(nodeId);
				if (nodeDetails != null)
				{
					this.nodes.Add(nodeDetails);
				}
			}
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x000A32C0 File Offset: 0x000A14C0
		public void SetLayoutData(Hashtable data)
		{
			if (data == null)
			{
				Debug.LogWarning("No layout data for skill tree " + this.id, new object[0]);
				return;
			}
		}

		// Token: 0x040018A7 RID: 6311
		public string id;

		// Token: 0x040018A8 RID: 6312
		public string classId;

		// Token: 0x040018A9 RID: 6313
		public string localizedName;

		// Token: 0x040018AA RID: 6314
		public string localizedDescription;

		// Token: 0x040018AB RID: 6315
		public SkillTreeLayoutData layoutData;

		// Token: 0x040018AC RID: 6316
		public SkillTreeClass treeClass;

		// Token: 0x040018AD RID: 6317
		public List<SkillTreeNode> nodes;

		// Token: 0x040018AE RID: 6318
		public int spInvestment;

		// Token: 0x040018AF RID: 6319
		public int specVersion;

		// Token: 0x040018B0 RID: 6320
		public List<RedeemerItem> respecCost;

		// Token: 0x040018B1 RID: 6321
		public List<RedeemerItem> alternateRespecCost;
	}
}
