using System;

namespace Pathfinding
{
	// Token: 0x0200001C RID: 28
	public class BinaryHeapM
	{
		// Token: 0x0600014E RID: 334 RVA: 0x0000D774 File Offset: 0x0000B974
		public BinaryHeapM(int numberOfElements)
		{
			this.binaryHeap = new PathNode[numberOfElements];
			this.numberOfItems = 1;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		public void Clear()
		{
			this.numberOfItems = 1;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		public PathNode GetNode(int i)
		{
			return this.binaryHeap[i];
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
		public void Add(PathNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("Sending null node to BinaryHeap");
			}
			if (this.numberOfItems == this.binaryHeap.Length)
			{
				int num = Math.Max(this.binaryHeap.Length + 4, (int)Math.Round((double)((float)this.binaryHeap.Length * this.growthFactor)));
				if (num > 262144)
				{
					throw new Exception("Binary Heap Size really large (2^18). A heap size this large is probably the cause of pathfinding running in an infinite loop. \nRemove this check (in BinaryHeap.cs) if you are sure that it is not caused by a bug");
				}
				PathNode[] array = new PathNode[num];
				for (int i = 0; i < this.binaryHeap.Length; i++)
				{
					array[i] = this.binaryHeap[i];
				}
				this.binaryHeap = array;
			}
			this.binaryHeap[this.numberOfItems] = node;
			int num2 = this.numberOfItems;
			uint f = node.F;
			while (num2 != 1)
			{
				int num3 = num2 / 2;
				if (f >= this.binaryHeap[num3].F)
				{
					break;
				}
				this.binaryHeap[num2] = this.binaryHeap[num3];
				this.binaryHeap[num3] = node;
				num2 = num3;
			}
			this.numberOfItems++;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000D8DC File Offset: 0x0000BADC
		public PathNode Remove()
		{
			this.numberOfItems--;
			PathNode result = this.binaryHeap[1];
			this.binaryHeap[1] = this.binaryHeap[this.numberOfItems];
			int num = 1;
			int num2;
			do
			{
				num2 = num;
				int num3 = num2 * 2;
				if (num3 + 1 <= this.numberOfItems)
				{
					if (this.binaryHeap[num2].F >= this.binaryHeap[num3].F)
					{
						num = num3;
					}
					if (this.binaryHeap[num].F >= this.binaryHeap[num3 + 1].F)
					{
						num = num3 + 1;
					}
				}
				else if (num3 <= this.numberOfItems && this.binaryHeap[num2].F >= this.binaryHeap[num3].F)
				{
					num = num3;
				}
				if (num2 != num)
				{
					PathNode pathNode = this.binaryHeap[num2];
					this.binaryHeap[num2] = this.binaryHeap[num];
					this.binaryHeap[num] = pathNode;
				}
			}
			while (num2 != num);
			return result;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
		public void Rebuild()
		{
			for (int i = 2; i < this.numberOfItems; i++)
			{
				int num = i;
				PathNode pathNode = this.binaryHeap[i];
				uint f = pathNode.F;
				while (num != 1)
				{
					int num2 = num / 2;
					if (f >= this.binaryHeap[num2].F)
					{
						break;
					}
					this.binaryHeap[num] = this.binaryHeap[num2];
					this.binaryHeap[num2] = pathNode;
					num = num2;
				}
			}
		}

		// Token: 0x0400012B RID: 299
		private PathNode[] binaryHeap;

		// Token: 0x0400012C RID: 300
		public int numberOfItems;

		// Token: 0x0400012D RID: 301
		public float growthFactor = 2f;
	}
}
