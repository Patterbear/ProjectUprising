using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000672 RID: 1650
	public class MaxRectsBinPack
	{
		// Token: 0x06002DBF RID: 11711 RVA: 0x000C03F8 File Offset: 0x000BE5F8
		public MaxRectsBinPack(int width, int height, bool rotations = true)
		{
			this.Init(width, height, rotations);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000C0420 File Offset: 0x000BE620
		public void Init(int width, int height, bool rotations = true)
		{
			this.binWidth = width;
			this.binHeight = height;
			this.allowRotations = rotations;
			Rect item = default(Rect);
			item.x = 0f;
			item.y = 0f;
			item.width = (float)width;
			item.height = (float)height;
			this.usedRectangles.Clear();
			this.freeRectangles.Clear();
			this.freeRectangles.Add(item);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000C0498 File Offset: 0x000BE698
		public Rect Insert(int width, int height, MaxRectsBinPack.FreeRectChoiceHeuristic method)
		{
			Rect rect = default(Rect);
			int num = 0;
			int num2 = 0;
			switch (method)
			{
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestShortSideFit:
				rect = this.FindPositionForNewNodeBestShortSideFit(width, height, ref num, ref num2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestLongSideFit:
				rect = this.FindPositionForNewNodeBestLongSideFit(width, height, ref num2, ref num);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestAreaFit:
				rect = this.FindPositionForNewNodeBestAreaFit(width, height, ref num, ref num2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBottomLeftRule:
				rect = this.FindPositionForNewNodeBottomLeft(width, height, ref num, ref num2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectContactPointRule:
				rect = this.FindPositionForNewNodeContactPoint(width, height, ref num);
				break;
			}
			if (rect.height == 0f)
			{
				return rect;
			}
			int num3 = this.freeRectangles.Count;
			for (int i = 0; i < num3; i++)
			{
				if (this.SplitFreeNode(this.freeRectangles[i], ref rect))
				{
					this.freeRectangles.RemoveAt(i);
					i--;
					num3--;
				}
			}
			this.PruneFreeList();
			this.usedRectangles.Add(rect);
			return rect;
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000C05A8 File Offset: 0x000BE7A8
		public void Insert(List<Rect> rects, List<Rect> dst, MaxRectsBinPack.FreeRectChoiceHeuristic method)
		{
			dst.Clear();
			while (rects.Count > 0)
			{
				int num = int.MaxValue;
				int num2 = int.MaxValue;
				int num3 = -1;
				Rect node = default(Rect);
				for (int i = 0; i < rects.Count; i++)
				{
					int num4 = 0;
					int num5 = 0;
					Rect rect = this.ScoreRect((int)rects[i].width, (int)rects[i].height, method, ref num4, ref num5);
					if (num4 < num || (num4 == num && num5 < num2))
					{
						num = num4;
						num2 = num5;
						node = rect;
						num3 = i;
					}
				}
				if (num3 == -1)
				{
					return;
				}
				this.PlaceRect(node);
				rects.RemoveAt(num3);
			}
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000C0670 File Offset: 0x000BE870
		private void PlaceRect(Rect node)
		{
			int num = this.freeRectangles.Count;
			for (int i = 0; i < num; i++)
			{
				if (this.SplitFreeNode(this.freeRectangles[i], ref node))
				{
					this.freeRectangles.RemoveAt(i);
					i--;
					num--;
				}
			}
			this.PruneFreeList();
			this.usedRectangles.Add(node);
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000C06DC File Offset: 0x000BE8DC
		private Rect ScoreRect(int width, int height, MaxRectsBinPack.FreeRectChoiceHeuristic method, ref int score1, ref int score2)
		{
			Rect result = default(Rect);
			score1 = int.MaxValue;
			score2 = int.MaxValue;
			switch (method)
			{
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestShortSideFit:
				result = this.FindPositionForNewNodeBestShortSideFit(width, height, ref score1, ref score2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestLongSideFit:
				result = this.FindPositionForNewNodeBestLongSideFit(width, height, ref score2, ref score1);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestAreaFit:
				result = this.FindPositionForNewNodeBestAreaFit(width, height, ref score1, ref score2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectBottomLeftRule:
				result = this.FindPositionForNewNodeBottomLeft(width, height, ref score1, ref score2);
				break;
			case MaxRectsBinPack.FreeRectChoiceHeuristic.RectContactPointRule:
				result = this.FindPositionForNewNodeContactPoint(width, height, ref score1);
				score1 = -score1;
				break;
			}
			if (result.height == 0f)
			{
				score1 = int.MaxValue;
				score2 = int.MaxValue;
			}
			return result;
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000C07A4 File Offset: 0x000BE9A4
		public float Occupancy()
		{
			ulong num = 0UL;
			for (int i = 0; i < this.usedRectangles.Count; i++)
			{
				num += (ulong)((uint)this.usedRectangles[i].width * (uint)this.usedRectangles[i].height);
			}
			return num / (float)(this.binWidth * this.binHeight);
		}

		// Token: 0x06002DC6 RID: 11718 RVA: 0x000C0814 File Offset: 0x000BEA14
		private Rect FindPositionForNewNodeBottomLeft(int width, int height, ref int bestY, ref int bestX)
		{
			Rect result = default(Rect);
			bestY = int.MaxValue;
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				if (this.freeRectangles[i].width >= (float)width && this.freeRectangles[i].height >= (float)height)
				{
					int num = (int)this.freeRectangles[i].y + height;
					if (num < bestY || (num == bestY && this.freeRectangles[i].x < (float)bestX))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)width;
						result.height = (float)height;
						bestY = num;
						bestX = (int)this.freeRectangles[i].x;
					}
				}
				if (this.allowRotations && this.freeRectangles[i].width >= (float)height && this.freeRectangles[i].height >= (float)width)
				{
					int num2 = (int)this.freeRectangles[i].y + width;
					if (num2 < bestY || (num2 == bestY && this.freeRectangles[i].x < (float)bestX))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)height;
						result.height = (float)width;
						bestY = num2;
						bestX = (int)this.freeRectangles[i].x;
					}
				}
			}
			return result;
		}

		// Token: 0x06002DC7 RID: 11719 RVA: 0x000C0A24 File Offset: 0x000BEC24
		private Rect FindPositionForNewNodeBestShortSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit)
		{
			Rect result = default(Rect);
			bestShortSideFit = int.MaxValue;
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				if (this.freeRectangles[i].width >= (float)width && this.freeRectangles[i].height >= (float)height)
				{
					int a = Mathf.Abs((int)this.freeRectangles[i].width - width);
					int b = Mathf.Abs((int)this.freeRectangles[i].height - height);
					int num = Mathf.Min(a, b);
					int num2 = Mathf.Max(a, b);
					if (num < bestShortSideFit || (num == bestShortSideFit && num2 < bestLongSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)width;
						result.height = (float)height;
						bestShortSideFit = num;
						bestLongSideFit = num2;
					}
				}
				if (this.allowRotations && this.freeRectangles[i].width >= (float)height && this.freeRectangles[i].height >= (float)width)
				{
					int a2 = Mathf.Abs((int)this.freeRectangles[i].width - height);
					int b2 = Mathf.Abs((int)this.freeRectangles[i].height - width);
					int num3 = Mathf.Min(a2, b2);
					int num4 = Mathf.Max(a2, b2);
					if (num3 < bestShortSideFit || (num3 == bestShortSideFit && num4 < bestLongSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)height;
						result.height = (float)width;
						bestShortSideFit = num3;
						bestLongSideFit = num4;
					}
				}
			}
			return result;
		}

		// Token: 0x06002DC8 RID: 11720 RVA: 0x000C0C58 File Offset: 0x000BEE58
		private Rect FindPositionForNewNodeBestLongSideFit(int width, int height, ref int bestShortSideFit, ref int bestLongSideFit)
		{
			Rect result = default(Rect);
			bestLongSideFit = int.MaxValue;
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				if (this.freeRectangles[i].width >= (float)width && this.freeRectangles[i].height >= (float)height)
				{
					int a = Mathf.Abs((int)this.freeRectangles[i].width - width);
					int b = Mathf.Abs((int)this.freeRectangles[i].height - height);
					int num = Mathf.Min(a, b);
					int num2 = Mathf.Max(a, b);
					if (num2 < bestLongSideFit || (num2 == bestLongSideFit && num < bestShortSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)width;
						result.height = (float)height;
						bestShortSideFit = num;
						bestLongSideFit = num2;
					}
				}
				if (this.allowRotations && this.freeRectangles[i].width >= (float)height && this.freeRectangles[i].height >= (float)width)
				{
					int a2 = Mathf.Abs((int)this.freeRectangles[i].width - height);
					int b2 = Mathf.Abs((int)this.freeRectangles[i].height - width);
					int num3 = Mathf.Min(a2, b2);
					int num4 = Mathf.Max(a2, b2);
					if (num4 < bestLongSideFit || (num4 == bestLongSideFit && num3 < bestShortSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)height;
						result.height = (float)width;
						bestShortSideFit = num3;
						bestLongSideFit = num4;
					}
				}
			}
			return result;
		}

		// Token: 0x06002DC9 RID: 11721 RVA: 0x000C0E90 File Offset: 0x000BF090
		private Rect FindPositionForNewNodeBestAreaFit(int width, int height, ref int bestAreaFit, ref int bestShortSideFit)
		{
			Rect result = default(Rect);
			bestAreaFit = int.MaxValue;
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				int num = (int)this.freeRectangles[i].width * (int)this.freeRectangles[i].height - width * height;
				if (this.freeRectangles[i].width >= (float)width && this.freeRectangles[i].height >= (float)height)
				{
					int a = Mathf.Abs((int)this.freeRectangles[i].width - width);
					int b = Mathf.Abs((int)this.freeRectangles[i].height - height);
					int num2 = Mathf.Min(a, b);
					if (num < bestAreaFit || (num == bestAreaFit && num2 < bestShortSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)width;
						result.height = (float)height;
						bestShortSideFit = num2;
						bestAreaFit = num;
					}
				}
				if (this.allowRotations && this.freeRectangles[i].width >= (float)height && this.freeRectangles[i].height >= (float)width)
				{
					int a2 = Mathf.Abs((int)this.freeRectangles[i].width - height);
					int b2 = Mathf.Abs((int)this.freeRectangles[i].height - width);
					int num3 = Mathf.Min(a2, b2);
					if (num < bestAreaFit || (num == bestAreaFit && num3 < bestShortSideFit))
					{
						result.x = this.freeRectangles[i].x;
						result.y = this.freeRectangles[i].y;
						result.width = (float)height;
						result.height = (float)width;
						bestShortSideFit = num3;
						bestAreaFit = num;
					}
				}
			}
			return result;
		}

		// Token: 0x06002DCA RID: 11722 RVA: 0x000C10E0 File Offset: 0x000BF2E0
		private int CommonIntervalLength(int i1start, int i1end, int i2start, int i2end)
		{
			if (i1end < i2start || i2end < i1start)
			{
				return 0;
			}
			return Mathf.Min(i1end, i2end) - Mathf.Max(i1start, i2start);
		}

		// Token: 0x06002DCB RID: 11723 RVA: 0x000C1104 File Offset: 0x000BF304
		private int ContactPointScoreNode(int x, int y, int width, int height)
		{
			int num = 0;
			if (x == 0 || x + width == this.binWidth)
			{
				num += height;
			}
			if (y == 0 || y + height == this.binHeight)
			{
				num += width;
			}
			for (int i = 0; i < this.usedRectangles.Count; i++)
			{
				if (this.usedRectangles[i].x == (float)(x + width) || this.usedRectangles[i].x + this.usedRectangles[i].width == (float)x)
				{
					num += this.CommonIntervalLength((int)this.usedRectangles[i].y, (int)this.usedRectangles[i].y + (int)this.usedRectangles[i].height, y, y + height);
				}
				if (this.usedRectangles[i].y == (float)(y + height) || this.usedRectangles[i].y + this.usedRectangles[i].height == (float)y)
				{
					num += this.CommonIntervalLength((int)this.usedRectangles[i].x, (int)this.usedRectangles[i].x + (int)this.usedRectangles[i].width, x, x + width);
				}
			}
			return num;
		}

		// Token: 0x06002DCC RID: 11724 RVA: 0x000C12A4 File Offset: 0x000BF4A4
		private Rect FindPositionForNewNodeContactPoint(int width, int height, ref int bestContactScore)
		{
			Rect result = default(Rect);
			bestContactScore = -1;
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				if (this.freeRectangles[i].width >= (float)width && this.freeRectangles[i].height >= (float)height)
				{
					int num = this.ContactPointScoreNode((int)this.freeRectangles[i].x, (int)this.freeRectangles[i].y, width, height);
					if (num > bestContactScore)
					{
						result.x = (float)((int)this.freeRectangles[i].x);
						result.y = (float)((int)this.freeRectangles[i].y);
						result.width = (float)width;
						result.height = (float)height;
						bestContactScore = num;
					}
				}
				if (this.allowRotations && this.freeRectangles[i].width >= (float)height && this.freeRectangles[i].height >= (float)width)
				{
					int num2 = this.ContactPointScoreNode((int)this.freeRectangles[i].x, (int)this.freeRectangles[i].y, height, width);
					if (num2 > bestContactScore)
					{
						result.x = (float)((int)this.freeRectangles[i].x);
						result.y = (float)((int)this.freeRectangles[i].y);
						result.width = (float)height;
						result.height = (float)width;
						bestContactScore = num2;
					}
				}
			}
			return result;
		}

		// Token: 0x06002DCD RID: 11725 RVA: 0x000C1470 File Offset: 0x000BF670
		private bool SplitFreeNode(Rect freeNode, ref Rect usedNode)
		{
			if (usedNode.x >= freeNode.x + freeNode.width || usedNode.x + usedNode.width <= freeNode.x || usedNode.y >= freeNode.y + freeNode.height || usedNode.y + usedNode.height <= freeNode.y)
			{
				return false;
			}
			if (usedNode.x < freeNode.x + freeNode.width && usedNode.x + usedNode.width > freeNode.x)
			{
				if (usedNode.y > freeNode.y && usedNode.y < freeNode.y + freeNode.height)
				{
					Rect item = freeNode;
					item.height = usedNode.y - item.y;
					this.freeRectangles.Add(item);
				}
				if (usedNode.y + usedNode.height < freeNode.y + freeNode.height)
				{
					Rect item2 = freeNode;
					item2.y = usedNode.y + usedNode.height;
					item2.height = freeNode.y + freeNode.height - (usedNode.y + usedNode.height);
					this.freeRectangles.Add(item2);
				}
			}
			if (usedNode.y < freeNode.y + freeNode.height && usedNode.y + usedNode.height > freeNode.y)
			{
				if (usedNode.x > freeNode.x && usedNode.x < freeNode.x + freeNode.width)
				{
					Rect item3 = freeNode;
					item3.width = usedNode.x - item3.x;
					this.freeRectangles.Add(item3);
				}
				if (usedNode.x + usedNode.width < freeNode.x + freeNode.width)
				{
					Rect item4 = freeNode;
					item4.x = usedNode.x + usedNode.width;
					item4.width = freeNode.x + freeNode.width - (usedNode.x + usedNode.width);
					this.freeRectangles.Add(item4);
				}
			}
			return true;
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000C16B8 File Offset: 0x000BF8B8
		private void PruneFreeList()
		{
			for (int i = 0; i < this.freeRectangles.Count; i++)
			{
				for (int j = i + 1; j < this.freeRectangles.Count; j++)
				{
					if (this.IsContainedIn(this.freeRectangles[i], this.freeRectangles[j]))
					{
						this.freeRectangles.RemoveAt(i);
						i--;
						break;
					}
					if (this.IsContainedIn(this.freeRectangles[j], this.freeRectangles[i]))
					{
						this.freeRectangles.RemoveAt(j);
						j--;
					}
				}
			}
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x000C176C File Offset: 0x000BF96C
		private bool IsContainedIn(Rect a, Rect b)
		{
			return a.x >= b.x && a.y >= b.y && a.x + a.width <= b.x + b.width && a.y + a.height <= b.y + b.height;
		}

		// Token: 0x04001D54 RID: 7508
		public int binWidth;

		// Token: 0x04001D55 RID: 7509
		public int binHeight;

		// Token: 0x04001D56 RID: 7510
		public bool allowRotations;

		// Token: 0x04001D57 RID: 7511
		public List<Rect> usedRectangles = new List<Rect>();

		// Token: 0x04001D58 RID: 7512
		public List<Rect> freeRectangles = new List<Rect>();

		// Token: 0x02000673 RID: 1651
		public enum FreeRectChoiceHeuristic
		{
			// Token: 0x04001D5A RID: 7514
			RectBestShortSideFit,
			// Token: 0x04001D5B RID: 7515
			RectBestLongSideFit,
			// Token: 0x04001D5C RID: 7516
			RectBestAreaFit,
			// Token: 0x04001D5D RID: 7517
			RectBottomLeftRule,
			// Token: 0x04001D5E RID: 7518
			RectContactPointRule
		}
	}
}
