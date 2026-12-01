using System;
using System.Collections.Generic;
using System.Text;

namespace Pathfinding
{
	// Token: 0x02000032 RID: 50
	public class PathHandler
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0001257C File Offset: 0x0001077C
		public ushort PathID
		{
			get
			{
				return this.pathID;
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00012584 File Offset: 0x00010784
		public void PushNode(PathNode node)
		{
			this.heap.Add(node);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00012594 File Offset: 0x00010794
		public PathNode PopNode()
		{
			return this.heap.Remove();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x000125A4 File Offset: 0x000107A4
		public BinaryHeapM GetHeap()
		{
			return this.heap;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000125AC File Offset: 0x000107AC
		public void RebuildHeap()
		{
			this.heap.Rebuild();
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000125BC File Offset: 0x000107BC
		public bool HeapEmpty()
		{
			return this.heap.numberOfItems <= 1;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000125D0 File Offset: 0x000107D0
		public void InitializeForPath(Path p)
		{
			this.pathID = p.pathID;
			this.heap.Clear();
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000125EC File Offset: 0x000107EC
		public void DestroyNode(GraphNode node)
		{
			PathNode pathNode = this.GetPathNode(node);
			pathNode.node = null;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00012608 File Offset: 0x00010808
		public void InitializeNode(GraphNode node)
		{
			int nodeIndex = node.NodeIndex;
			int num = nodeIndex >> 10;
			int num2 = nodeIndex & 1023;
			if (num >= this.nodes.Length)
			{
				PathNode[][] array = new PathNode[Math.Max(Math.Max(this.nodes.Length * 3 / 2, num + 1), this.nodes.Length + 2)][];
				for (int i = 0; i < this.nodes.Length; i++)
				{
					array[i] = this.nodes[i];
				}
				bool[] array2 = new bool[array.Length];
				for (int j = 0; j < this.nodes.Length; j++)
				{
					array2[j] = this.bucketNew[j];
				}
				bool[] array3 = new bool[array.Length];
				for (int k = 0; k < this.nodes.Length; k++)
				{
					array3[k] = this.bucketCreated[k];
				}
				this.nodes = array;
				this.bucketNew = array2;
				this.bucketCreated = array3;
			}
			if (this.nodes[num] == null)
			{
				PathNode[] array4;
				if (this.bucketCache.Count > 0)
				{
					array4 = this.bucketCache.Pop();
				}
				else
				{
					array4 = new PathNode[1024];
					for (int l = 0; l < 1024; l++)
					{
						array4[l] = new PathNode();
					}
				}
				this.nodes[num] = array4;
				if (!this.bucketCreated[num])
				{
					this.bucketNew[num] = true;
					this.bucketCreated[num] = true;
				}
				this.filledBuckets++;
			}
			PathNode pathNode = this.nodes[num][num2];
			pathNode.node = node;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000127B8 File Offset: 0x000109B8
		public PathNode GetPathNode(GraphNode node)
		{
			int nodeIndex = node.NodeIndex;
			return this.nodes[nodeIndex >> 10][nodeIndex & 1023];
		}

		// Token: 0x0600026C RID: 620 RVA: 0x000127E0 File Offset: 0x000109E0
		public void ClearPathIDs()
		{
			for (int i = 0; i < this.nodes.Length; i++)
			{
				PathNode[] array = this.nodes[i];
				if (this.nodes[i] != null)
				{
					for (int j = 0; j < 1024; j++)
					{
						array[j].pathID = 0;
					}
				}
			}
		}

		// Token: 0x040001AF RID: 431
		private const int BucketSizeLog2 = 10;

		// Token: 0x040001B0 RID: 432
		private const int BucketSize = 1024;

		// Token: 0x040001B1 RID: 433
		private const int BucketIndexMask = 1023;

		// Token: 0x040001B2 RID: 434
		private ushort pathID;

		// Token: 0x040001B3 RID: 435
		private BinaryHeapM heap = new BinaryHeapM(128);

		// Token: 0x040001B4 RID: 436
		public PathNode[][] nodes = new PathNode[0][];

		// Token: 0x040001B5 RID: 437
		private bool[] bucketNew = new bool[0];

		// Token: 0x040001B6 RID: 438
		private bool[] bucketCreated = new bool[0];

		// Token: 0x040001B7 RID: 439
		private Stack<PathNode[]> bucketCache = new Stack<PathNode[]>();

		// Token: 0x040001B8 RID: 440
		private int filledBuckets;

		// Token: 0x040001B9 RID: 441
		public readonly StringBuilder DebugStringBuilder = new StringBuilder();
	}
}
