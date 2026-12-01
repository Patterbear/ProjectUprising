using System;

namespace Pathfinding.Serialization
{
	// Token: 0x02000045 RID: 69
	internal class GraphMeta
	{
		// Token: 0x0600033F RID: 831 RVA: 0x00018568 File Offset: 0x00016768
		public Type GetGraphType(int i)
		{
			if (this.typeNames[i] == null)
			{
				return null;
			}
			Type type = Type.GetType(this.typeNames[i]);
			if (type != null)
			{
				return type;
			}
			throw new Exception("No graph of type '" + this.typeNames[i] + "' could be created, type does not exist");
		}

		// Token: 0x0400022F RID: 559
		public Version version;

		// Token: 0x04000230 RID: 560
		public int graphs;

		// Token: 0x04000231 RID: 561
		public string[] guids;

		// Token: 0x04000232 RID: 562
		public string[] typeNames;

		// Token: 0x04000233 RID: 563
		public int[] nodeCounts;
	}
}
