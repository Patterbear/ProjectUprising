using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005A6 RID: 1446
	public class SkillTreeNode
	{
		// Token: 0x06002804 RID: 10244 RVA: 0x000A2D9C File Offset: 0x000A0F9C
		public SkillTreeNode(Hashtable data = null)
		{
			this.levels = new List<SkillTreeNodeLevel>();
			this.id = Dot.String("id", data, string.Empty);
			this.type = Dot.Enum<SkillTreeNode.Type>("type", data, SkillTreeNode.Type.None);
			this.status = Dot.Enum<SkillTreeNode.Status>("status", data, SkillTreeNode.Status.Unknown);
			this.localizedName = Dot.Loc("name", data, string.Empty);
			this.localizedDescription = Dot.Loc("description", data, string.Empty);
			this.frame = Dot.String("frame", data, string.Empty);
			this.icon = Dot.String("icon", data, string.Empty);
			foreach (object obj in Dot.Array("levels", data, Dot.EmptyArray))
			{
				Hashtable data2 = (Hashtable)obj;
				SkillTreeNodeLevel item = new SkillTreeNodeLevel(data2);
				this.levels.Add(item);
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x000A2EC4 File Offset: 0x000A10C4
		public bool isValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x000A2EC8 File Offset: 0x000A10C8
		public SkillTreeNodeLevel GetLevel(int level)
		{
			foreach (SkillTreeNodeLevel skillTreeNodeLevel in this.levels)
			{
				if (skillTreeNodeLevel.nodeLevel == level)
				{
					return skillTreeNodeLevel;
				}
			}
			return null;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x000A2F40 File Offset: 0x000A1140
		public SkillTreeNodeLevel GetHighestActiveLevel()
		{
			SkillTreeNodeLevel skillTreeNodeLevel = null;
			foreach (SkillTreeNodeLevel skillTreeNodeLevel2 in this.levels)
			{
				if (skillTreeNodeLevel2.active && (skillTreeNodeLevel == null || skillTreeNodeLevel2.nodeLevel > skillTreeNodeLevel.nodeLevel))
				{
					skillTreeNodeLevel = skillTreeNodeLevel2;
				}
			}
			return skillTreeNodeLevel;
		}

		// Token: 0x04001885 RID: 6277
		public string id;

		// Token: 0x04001886 RID: 6278
		public SkillTreeNode.Type type;

		// Token: 0x04001887 RID: 6279
		public SkillTreeNode.Status status;

		// Token: 0x04001888 RID: 6280
		public string localizedName;

		// Token: 0x04001889 RID: 6281
		public string localizedDescription;

		// Token: 0x0400188A RID: 6282
		public string frame;

		// Token: 0x0400188B RID: 6283
		public string icon;

		// Token: 0x0400188C RID: 6284
		public List<SkillTreeNodeLevel> levels;

		// Token: 0x020005A7 RID: 1447
		public enum Type
		{
			// Token: 0x0400188E RID: 6286
			None,
			// Token: 0x0400188F RID: 6287
			Offense,
			// Token: 0x04001890 RID: 6288
			Defense,
			// Token: 0x04001891 RID: 6289
			Utility,
			// Token: 0x04001892 RID: 6290
			Fortune,
			// Token: 0x04001893 RID: 6291
			Intel
		}

		// Token: 0x020005A8 RID: 1448
		public enum Status
		{
			// Token: 0x04001895 RID: 6293
			Unknown,
			// Token: 0x04001896 RID: 6294
			Enabled,
			// Token: 0x04001897 RID: 6295
			Disabled,
			// Token: 0x04001898 RID: 6296
			ComingSoon
		}
	}
}
