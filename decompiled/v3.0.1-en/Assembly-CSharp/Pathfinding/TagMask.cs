using System;

namespace Pathfinding
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class TagMask
	{
		// Token: 0x0600035C RID: 860 RVA: 0x00018B34 File Offset: 0x00016D34
		public TagMask()
		{
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00018B3C File Offset: 0x00016D3C
		public TagMask(int change, int set)
		{
			this.tagsChange = change;
			this.tagsSet = set;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00018B54 File Offset: 0x00016D54
		public void SetValues(object boxedTagMask)
		{
			TagMask tagMask = (TagMask)boxedTagMask;
			this.tagsChange = tagMask.tagsChange;
			this.tagsSet = tagMask.tagsSet;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00018B80 File Offset: 0x00016D80
		public override string ToString()
		{
			return string.Empty + Convert.ToString(this.tagsChange, 2) + "\n" + Convert.ToString(this.tagsSet, 2);
		}

		// Token: 0x04000266 RID: 614
		public int tagsChange;

		// Token: 0x04000267 RID: 615
		public int tagsSet;
	}
}
