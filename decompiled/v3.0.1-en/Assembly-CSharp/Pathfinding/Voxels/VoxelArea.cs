using System;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x02000086 RID: 134
	public class VoxelArea
	{
		// Token: 0x06000566 RID: 1382 RVA: 0x0003169C File Offset: 0x0002F89C
		public VoxelArea(int width, int depth)
		{
			this.width = width;
			this.depth = depth;
			int num = width * depth;
			this.compactCells = new CompactVoxelCell[num];
			this.linkedSpans = new LinkedVoxelSpan[(int)((float)num * 8f) + 15 & -16];
			this.ResetLinkedVoxelSpans();
			int[] array = new int[4];
			array[0] = -1;
			array[2] = 1;
			this.DirectionX = array;
			this.DirectionZ = new int[]
			{
				0,
				width,
				0,
				-width
			};
			this.VectorDirection = new Vector3[]
			{
				Vector3.left,
				Vector3.forward,
				Vector3.right,
				Vector3.back
			};
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00031778 File Offset: 0x0002F978
		public void Reset()
		{
			this.ResetLinkedVoxelSpans();
			for (int i = 0; i < this.compactCells.Length; i++)
			{
				this.compactCells[i].count = 0U;
				this.compactCells[i].index = 0U;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000317C8 File Offset: 0x0002F9C8
		private void ResetLinkedVoxelSpans()
		{
			int num = this.linkedSpans.Length;
			this.linkedSpanCount = this.width * this.depth;
			LinkedVoxelSpan linkedVoxelSpan = new LinkedVoxelSpan(uint.MaxValue, uint.MaxValue, -1, -1);
			for (int i = 0; i < num; i++)
			{
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
				i++;
				this.linkedSpans[i] = linkedVoxelSpan;
			}
			this.removedStackCount = 0;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00031974 File Offset: 0x0002FB74
		public int GetSpanCountAll()
		{
			int num = 0;
			int num2 = this.width * this.depth;
			for (int i = 0; i < num2; i++)
			{
				int num3 = i;
				while (num3 != -1 && this.linkedSpans[num3].bottom != 4294967295U)
				{
					num++;
					num3 = this.linkedSpans[num3].next;
				}
			}
			return num;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000319E0 File Offset: 0x0002FBE0
		public int GetSpanCount()
		{
			int num = 0;
			int num2 = this.width * this.depth;
			for (int i = 0; i < num2; i++)
			{
				int num3 = i;
				while (num3 != -1 && this.linkedSpans[num3].bottom != 4294967295U)
				{
					if (this.linkedSpans[num3].area != 0)
					{
						num++;
					}
					num3 = this.linkedSpans[num3].next;
				}
			}
			return num;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00031A64 File Offset: 0x0002FC64
		public void AddLinkedSpan(int index, uint bottom, uint top, int area, int voxelWalkableClimb)
		{
			if (this.linkedSpans[index].bottom == 4294967295U)
			{
				this.linkedSpans[index] = new LinkedVoxelSpan(bottom, top, area);
				return;
			}
			int num = -1;
			int num2 = index;
			while (index != -1)
			{
				if (this.linkedSpans[index].bottom > top)
				{
					break;
				}
				if (this.linkedSpans[index].top < bottom)
				{
					num = index;
					index = this.linkedSpans[index].next;
				}
				else
				{
					if (this.linkedSpans[index].bottom < bottom)
					{
						bottom = this.linkedSpans[index].bottom;
					}
					if (this.linkedSpans[index].top > top)
					{
						top = this.linkedSpans[index].top;
					}
					if (AstarMath.Abs((int)(top - this.linkedSpans[index].top)) <= voxelWalkableClimb)
					{
						area = AstarMath.Max(area, this.linkedSpans[index].area);
					}
					int next = this.linkedSpans[index].next;
					if (num != -1)
					{
						this.linkedSpans[num].next = next;
						if (this.removedStackCount == this.removedStack.Length)
						{
							int[] dst = new int[this.removedStackCount * 4];
							Buffer.BlockCopy(this.removedStack, 0, dst, 0, this.removedStackCount * 4);
							this.removedStack = dst;
						}
						this.removedStack[this.removedStackCount] = index;
						this.removedStackCount++;
						index = next;
					}
					else
					{
						if (next == -1)
						{
							this.linkedSpans[num2] = new LinkedVoxelSpan(bottom, top, area);
							return;
						}
						this.linkedSpans[num2] = this.linkedSpans[next];
						if (this.removedStackCount == this.removedStack.Length)
						{
							int[] dst2 = new int[this.removedStackCount * 4];
							Buffer.BlockCopy(this.removedStack, 0, dst2, 0, this.removedStackCount * 4);
							this.removedStack = dst2;
						}
						this.removedStack[this.removedStackCount] = next;
						this.removedStackCount++;
						index = this.linkedSpans[num2].next;
					}
				}
			}
			if (this.linkedSpanCount >= this.linkedSpans.Length)
			{
				LinkedVoxelSpan[] array = this.linkedSpans;
				int num3 = this.linkedSpanCount;
				int num4 = this.removedStackCount;
				this.linkedSpans = new LinkedVoxelSpan[this.linkedSpans.Length * 2];
				this.ResetLinkedVoxelSpans();
				this.linkedSpanCount = num3;
				this.removedStackCount = num4;
				for (int i = 0; i < this.linkedSpanCount; i++)
				{
					this.linkedSpans[i] = array[i];
				}
				Debug.Log("Layer estimate too low, doubling size of buffer.\nThis message is harmless.");
			}
			int num5;
			if (this.removedStackCount > 0)
			{
				this.removedStackCount--;
				num5 = this.removedStack[this.removedStackCount];
			}
			else
			{
				num5 = this.linkedSpanCount;
				this.linkedSpanCount++;
			}
			if (num != -1)
			{
				this.linkedSpans[num5] = new LinkedVoxelSpan(bottom, top, area, this.linkedSpans[num].next);
				this.linkedSpans[num].next = num5;
			}
			else
			{
				this.linkedSpans[num5] = this.linkedSpans[num2];
				this.linkedSpans[num2] = new LinkedVoxelSpan(bottom, top, area, num5);
			}
		}

		// Token: 0x040003F6 RID: 1014
		public const uint MaxHeight = 65536U;

		// Token: 0x040003F7 RID: 1015
		public const int MaxHeightInt = 65536;

		// Token: 0x040003F8 RID: 1016
		public const uint InvalidSpanValue = 4294967295U;

		// Token: 0x040003F9 RID: 1017
		public const float AvgSpanLayerCountEstimate = 8f;

		// Token: 0x040003FA RID: 1018
		public readonly int width;

		// Token: 0x040003FB RID: 1019
		public readonly int depth;

		// Token: 0x040003FC RID: 1020
		public CompactVoxelSpan[] compactSpans;

		// Token: 0x040003FD RID: 1021
		public CompactVoxelCell[] compactCells;

		// Token: 0x040003FE RID: 1022
		public int compactSpanCount;

		// Token: 0x040003FF RID: 1023
		public ushort[] tmpUShortArr;

		// Token: 0x04000400 RID: 1024
		public int[] areaTypes;

		// Token: 0x04000401 RID: 1025
		public ushort[] dist;

		// Token: 0x04000402 RID: 1026
		public ushort maxDistance;

		// Token: 0x04000403 RID: 1027
		public int maxRegions;

		// Token: 0x04000404 RID: 1028
		public int[] DirectionX;

		// Token: 0x04000405 RID: 1029
		public int[] DirectionZ;

		// Token: 0x04000406 RID: 1030
		public Vector3[] VectorDirection;

		// Token: 0x04000407 RID: 1031
		private int linkedSpanCount;

		// Token: 0x04000408 RID: 1032
		public LinkedVoxelSpan[] linkedSpans;

		// Token: 0x04000409 RID: 1033
		private int[] removedStack = new int[128];

		// Token: 0x0400040A RID: 1034
		private int removedStackCount;
	}
}
