using System;
using System.IO;

namespace Pathfinding.Serialization
{
	// Token: 0x02000043 RID: 67
	public class GraphSerializationContext
	{
		// Token: 0x0600031C RID: 796 RVA: 0x00017380 File Offset: 0x00015580
		public GraphSerializationContext(BinaryReader reader, GraphNode[] id2NodeMapping, int graphIndex)
		{
			this.reader = reader;
			this.id2NodeMapping = id2NodeMapping;
			this.graphIndex = graphIndex;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000173A0 File Offset: 0x000155A0
		public GraphSerializationContext(BinaryWriter writer)
		{
			this.writer = writer;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000173B0 File Offset: 0x000155B0
		public int GetNodeIdentifier(GraphNode node)
		{
			return (node != null) ? node.NodeIndex : -1;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000173C4 File Offset: 0x000155C4
		public GraphNode GetNodeFromIdentifier(int id)
		{
			if (this.id2NodeMapping == null)
			{
				throw new Exception("Calling GetNodeFromIdentifier when serializing");
			}
			if (id == -1)
			{
				return null;
			}
			GraphNode graphNode = this.id2NodeMapping[id];
			if (graphNode == null)
			{
				throw new Exception("Invalid id");
			}
			return graphNode;
		}

		// Token: 0x0400021E RID: 542
		private readonly GraphNode[] id2NodeMapping;

		// Token: 0x0400021F RID: 543
		public readonly BinaryReader reader;

		// Token: 0x04000220 RID: 544
		public readonly BinaryWriter writer;

		// Token: 0x04000221 RID: 545
		public readonly int graphIndex;
	}
}
