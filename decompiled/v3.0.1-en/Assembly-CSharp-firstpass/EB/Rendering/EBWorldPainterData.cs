using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200067B RID: 1659
	public class EBWorldPainterData : MonoBehaviour
	{
		// Token: 0x06002DEF RID: 11759 RVA: 0x000C23D4 File Offset: 0x000C05D4
		public EBWorldPainterData()
		{
			EBWorldPainterData.nextRegionID = 0;
			this.worldBounds = default(Bounds);
			this.mergeRegionContainer = new EBWorldPainterData.MergeRegionContainer();
			this.visibleRegionContainer = new EBWorldPainterData.VisibleRegionContainer();
			this.renderSettingRegionContainer = new EBWorldPainterData.RenderSettingRegionContainer();
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000C243C File Offset: 0x000C063C
		public void Clone(EBWorldPainterData toClone)
		{
			this.worldBounds = toClone.worldBounds;
			this.mergeRegionContainer = new EBWorldPainterData.MergeRegionContainer();
			this.mergeRegionContainer.points = new List<EBWorldPainterData.Point>(toClone.mergeRegionContainer.points);
			this.mergeRegionContainer.regions = new List<EBWorldPainterData.MergeRegion>(toClone.mergeRegionContainer.regions);
			this.visibleRegionContainer = new EBWorldPainterData.VisibleRegionContainer();
			this.visibleRegionContainer.points = new List<EBWorldPainterData.Point>(toClone.visibleRegionContainer.points);
			this.visibleRegionContainer.regions = new List<EBWorldPainterData.VisibleRegion>(toClone.visibleRegionContainer.regions);
			this.renderSettingRegionContainer = new EBWorldPainterData.RenderSettingRegionContainer();
			this.renderSettingRegionContainer.points = new List<EBWorldPainterData.Point>(toClone.renderSettingRegionContainer.points);
			this.renderSettingRegionContainer.regions = new List<EBWorldPainterData.RenderSettingRegion>(toClone.renderSettingRegionContainer.regions);
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000C2518 File Offset: 0x000C0718
		public void Unpack()
		{
			EBWorldPainterData.nextRegionID = this.mergeRegionContainer.regions.Count + this.visibleRegionContainer.regions.Count + this.renderSettingRegionContainer.regions.Count;
			this.mergeRegionContainer.Unpack();
			this.visibleRegionContainer.Unpack();
			this.renderSettingRegionContainer.Unpack();
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000C2580 File Offset: 0x000C0780
		public Bounds WorldBounds()
		{
			return this.worldBounds;
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000C2588 File Offset: 0x000C0788
		public void SetWorldBounds(Bounds wb)
		{
			this.worldBounds = wb;
			this.mergeRegionContainer.SetWorldBounds(wb);
			this.visibleRegionContainer.SetWorldBounds(wb);
			this.renderSettingRegionContainer.SetWorldBounds(wb);
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000C25B8 File Offset: 0x000C07B8
		public void SetWorldBounds(MeshRenderer[] renderers)
		{
			Bounds bounds = default(Bounds);
			if (renderers.Length == 0)
			{
				return;
			}
			bounds = renderers[0].bounds;
			for (int i = 1; i < renderers.Length; i++)
			{
				bounds.Encapsulate(renderers[i].bounds);
			}
			this.SetWorldBounds(bounds);
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000C260C File Offset: 0x000C080C
		public void SetMergeRegionBounds(MeshRenderer[] renderers)
		{
			Dictionary<EBWorldPainterData.Region, bool> dictionary = new Dictionary<EBWorldPainterData.Region, bool>();
			foreach (EBWorldPainterData.MergeRegion key in this.mergeRegionContainer.regions)
			{
				dictionary[key] = false;
			}
			foreach (MeshRenderer renderer in renderers)
			{
				EBWorldPainterData.Point point = new EBWorldPainterData.Point(renderer.bounds.center.x, renderer.bounds.center.z);
				EBWorldPainterData.MergeRegion[] array = this.mergeRegionContainer.RegionsPointIsInside(point);
				if (array.Length == 0)
				{
					array = new EBWorldPainterData.MergeRegion[]
					{
						this.mergeRegionContainer.ClosestRegionToPoint(point)
					};
				}
				EBWorldPainterData.MergeRegion mergeRegion = array[0];
				if (!dictionary[mergeRegion])
				{
					mergeRegion.bounds = renderer.bounds;
					dictionary[mergeRegion] = true;
				}
				else
				{
					mergeRegion.bounds.Encapsulate(renderer.bounds);
				}
			}
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000C2748 File Offset: 0x000C0948
		private static float Determinant(float a, float b, float c, float d)
		{
			return a * d - b * c;
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000C2754 File Offset: 0x000C0954
		private static float Cross(Vector2 a, Vector2 b)
		{
			return a.x * b.y - a.y * b.x;
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000C2778 File Offset: 0x000C0978
		private static bool LinesCross(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2, EBWorldPainterData.Point p3, EBWorldPainterData.Point p4)
		{
			Vector2 location = p1.location;
			Vector2 vector = p2.location - p1.location;
			Vector2 location2 = p3.location;
			Vector2 b = p4.location - p3.location;
			float num = EBWorldPainterData.Cross(vector, b);
			if (num == 0f)
			{
				return false;
			}
			float num2 = EBWorldPainterData.Cross(location2 - location, b) / num;
			float num3 = EBWorldPainterData.Cross(location2 - location, vector) / num;
			return num2 <= 1f && num2 >= 0f && num3 <= 1f && num3 >= 0f;
		}

		// Token: 0x04001D75 RID: 7541
		public static int eVISIBILITY_QUALITY_COUNT = Enum.GetValues(typeof(EBWorldPainterData.eVISIBILITY_QUALITY)).Length;

		// Token: 0x04001D76 RID: 7542
		private static int nextRegionID;

		// Token: 0x04001D77 RID: 7543
		public Bounds worldBounds;

		// Token: 0x04001D78 RID: 7544
		public EBWorldPainterData.MergeRegionContainer mergeRegionContainer;

		// Token: 0x04001D79 RID: 7545
		public EBWorldPainterData.VisibleRegionContainer visibleRegionContainer;

		// Token: 0x04001D7A RID: 7546
		public EBWorldPainterData.RenderSettingRegionContainer renderSettingRegionContainer;

		// Token: 0x0200067C RID: 1660
		public enum eVISIBILITY
		{
			// Token: 0x04001D7C RID: 7548
			Visible,
			// Token: 0x04001D7D RID: 7549
			Proxy,
			// Token: 0x04001D7E RID: 7550
			Hidden
		}

		// Token: 0x0200067D RID: 1661
		public enum eVISIBILITY_QUALITY
		{
			// Token: 0x04001D80 RID: 7552
			Low,
			// Token: 0x04001D81 RID: 7553
			High
		}

		// Token: 0x0200067E RID: 1662
		public enum eLIGHTMAP_SIZE
		{
			// Token: 0x04001D83 RID: 7555
			_0,
			// Token: 0x04001D84 RID: 7556
			_32 = 32,
			// Token: 0x04001D85 RID: 7557
			_64 = 64,
			// Token: 0x04001D86 RID: 7558
			_128 = 128,
			// Token: 0x04001D87 RID: 7559
			_256 = 256,
			// Token: 0x04001D88 RID: 7560
			_512 = 512,
			// Token: 0x04001D89 RID: 7561
			_1024 = 1024,
			// Token: 0x04001D8A RID: 7562
			_2048 = 2048
		}

		// Token: 0x0200067F RID: 1663
		public enum eRENDER_SETTING
		{
			// Token: 0x04001D8C RID: 7564
			_0,
			// Token: 0x04001D8D RID: 7565
			_1,
			// Token: 0x04001D8E RID: 7566
			_2,
			// Token: 0x04001D8F RID: 7567
			_3
		}

		// Token: 0x02000680 RID: 1664
		[Serializable]
		public class Point
		{
			// Token: 0x06002DFA RID: 11770 RVA: 0x000C2828 File Offset: 0x000C0A28
			public Point()
			{
				this.location = Vector2.zero;
			}

			// Token: 0x06002DFB RID: 11771 RVA: 0x000C283C File Offset: 0x000C0A3C
			public Point(Vector2 l)
			{
				this.location = l;
			}

			// Token: 0x06002DFC RID: 11772 RVA: 0x000C284C File Offset: 0x000C0A4C
			public Point(float x, float y)
			{
				this.location = new Vector2(x, y);
			}

			// Token: 0x04001D90 RID: 7568
			public Vector2 location;
		}

		// Token: 0x02000681 RID: 1665
		public class Line
		{
			// Token: 0x06002DFD RID: 11773 RVA: 0x000C2864 File Offset: 0x000C0A64
			public Line()
			{
				this.p1 = new EBWorldPainterData.Point();
				this.p2 = new EBWorldPainterData.Point();
			}

			// Token: 0x06002DFE RID: 11774 RVA: 0x000C2884 File Offset: 0x000C0A84
			public Line(EBWorldPainterData.Point _p1, EBWorldPainterData.Point _p2)
			{
				this.p1 = _p1;
				this.p2 = _p2;
			}

			// Token: 0x04001D91 RID: 7569
			public EBWorldPainterData.Point p1;

			// Token: 0x04001D92 RID: 7570
			public EBWorldPainterData.Point p2;
		}

		// Token: 0x02000682 RID: 1666
		[Serializable]
		public class Region
		{
			// Token: 0x06002DFF RID: 11775 RVA: 0x000C289C File Offset: 0x000C0A9C
			public Region()
			{
				this.id = EBWorldPainterData.nextRegionID++;
				this.points = new List<EBWorldPainterData.Point>();
			}

			// Token: 0x06002E00 RID: 11776 RVA: 0x000C28D0 File Offset: 0x000C0AD0
			public bool ContainsPoint(EBWorldPainterData.Point p)
			{
				return this.points.Contains(p);
			}

			// Token: 0x06002E01 RID: 11777 RVA: 0x000C28E0 File Offset: 0x000C0AE0
			public bool ContainsLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
			{
				for (int i = 0; i < this.points.Count; i++)
				{
					if ((this.points[i] == p1 && this.points[(i + 1) % this.points.Count] == p2) || (this.points[i] == p2 && this.points[(i + 1) % this.points.Count] == p1))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06002E02 RID: 11778 RVA: 0x000C2970 File Offset: 0x000C0B70
			public EBWorldPainterData.Point PointBefore(EBWorldPainterData.Point p)
			{
				if (!this.ContainsPoint(p))
				{
					return null;
				}
				if (this.points.IndexOf(p) == 0)
				{
					return this.points[this.points.Count - 1];
				}
				return this.points[this.points.IndexOf(p) - 1];
			}

			// Token: 0x06002E03 RID: 11779 RVA: 0x000C29D0 File Offset: 0x000C0BD0
			public EBWorldPainterData.Point PointAfter(EBWorldPainterData.Point p)
			{
				if (!this.ContainsPoint(p))
				{
					return null;
				}
				return this.points[(this.points.IndexOf(p) + 1) % this.points.Count];
			}

			// Token: 0x06002E04 RID: 11780 RVA: 0x000C2A10 File Offset: 0x000C0C10
			public bool MakeStartEnd(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
			{
				if (!this.ContainsLine(p1, p2))
				{
					return false;
				}
				int index = this.points.Count - 1;
				while ((this.points[0] != p1 || this.points[index] != p2) && (this.points[0] != p2 || this.points[index] != p1))
				{
					this.points.Add(this.points[0]);
					this.points.RemoveAt(0);
				}
				return true;
			}

			// Token: 0x06002E05 RID: 11781 RVA: 0x000C2AAC File Offset: 0x000C0CAC
			public bool InsertPoint(EBWorldPainterData.Point p, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
			{
				if (this.points.IndexOf(p) != -1)
				{
					return false;
				}
				for (int i = 0; i < this.points.Count; i++)
				{
					if ((this.points[i] == pBefore && this.points[(i + 1) % this.points.Count] == pAfter) || (this.points[i] == pAfter && this.points[(i + 1) % this.points.Count] == pBefore))
					{
						this.points.Insert(i + 1, p);
						return true;
					}
				}
				return false;
			}

			// Token: 0x06002E06 RID: 11782 RVA: 0x000C2B60 File Offset: 0x000C0D60
			public T SplitAcrossPoints<T>(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2) where T : EBWorldPainterData.Region, new()
			{
				if (p1 == p2)
				{
					return (T)((object)null);
				}
				bool flag = false;
				bool flag2 = false;
				foreach (EBWorldPainterData.Point point in this.points)
				{
					if (point == p1)
					{
						flag = true;
					}
					if (point == p2)
					{
						flag2 = true;
					}
					if (flag && flag2)
					{
						break;
					}
				}
				if (!flag || !flag2)
				{
					return (T)((object)null);
				}
				if (this.points.IndexOf(p1) > this.points.IndexOf(p2))
				{
					EBWorldPainterData.Point point2 = p1;
					p1 = p2;
					p2 = point2;
				}
				T t = Activator.CreateInstance<T>();
				t.points.Add(p2);
				bool flag3 = false;
				for (int i = this.points.Count - 1; i >= 0; i--)
				{
					if (!flag3)
					{
						if (this.points[i] == p2)
						{
							flag3 = true;
						}
					}
					else
					{
						if (this.points[i] == p1)
						{
							break;
						}
						t.points.Add(this.points[i]);
						this.points.RemoveAt(i);
					}
				}
				t.points.Add(p1);
				return t;
			}

			// Token: 0x06002E07 RID: 11783 RVA: 0x000C2CE8 File Offset: 0x000C0EE8
			public EBWorldPainterData.Point Center()
			{
				Vector2 a = Vector2.zero;
				for (int i = 0; i < this.points.Count; i++)
				{
					a += this.points[i].location;
				}
				Vector2 l = a / (float)this.points.Count;
				return new EBWorldPainterData.Point(l);
			}

			// Token: 0x04001D93 RID: 7571
			public int id;

			// Token: 0x04001D94 RID: 7572
			public List<EBWorldPainterData.Point> points;
		}

		// Token: 0x02000683 RID: 1667
		[Serializable]
		public class MergeRegion : EBWorldPainterData.Region
		{
			// Token: 0x06002E08 RID: 11784 RVA: 0x000C2D48 File Offset: 0x000C0F48
			public MergeRegion()
			{
				this.bounds = default(Bounds);
				this.lightmapSize = EBWorldPainterData.eLIGHTMAP_SIZE._1024;
			}

			// Token: 0x04001D95 RID: 7573
			public Bounds bounds;

			// Token: 0x04001D96 RID: 7574
			public EBWorldPainterData.eLIGHTMAP_SIZE lightmapSize;
		}

		// Token: 0x02000684 RID: 1668
		[Serializable]
		public class VisibleRegion : EBWorldPainterData.Region
		{
			// Token: 0x06002E09 RID: 11785 RVA: 0x000C2D78 File Offset: 0x000C0F78
			public VisibleRegion()
			{
				this.visibleRegions = new List<int>();
				this.visibilityMap = new List<EBWorldPainterData.VisibleRegion.RegionVisibility>();
			}

			// Token: 0x06002E0A RID: 11786 RVA: 0x000C2D98 File Offset: 0x000C0F98
			public EBWorldPainterData.eVISIBILITY SeesRegion<T>(T region, EBWorldPainterData.eVISIBILITY_QUALITY quality) where T : EBWorldPainterData.Region
			{
				foreach (EBWorldPainterData.VisibleRegion.RegionVisibility regionVisibility in this.visibilityMap)
				{
					if (regionVisibility.regionID == region.id)
					{
						return regionVisibility.visiblity[(int)quality];
					}
				}
				return EBWorldPainterData.eVISIBILITY.Hidden;
			}

			// Token: 0x06002E0B RID: 11787 RVA: 0x000C2E20 File Offset: 0x000C1020
			public void SetSeesRegion<T>(T region, EBWorldPainterData.eVISIBILITY visibility, EBWorldPainterData.eVISIBILITY_QUALITY quality) where T : EBWorldPainterData.Region
			{
				bool flag = false;
				for (int i = 0; i < this.visibilityMap.Count; i++)
				{
					EBWorldPainterData.VisibleRegion.RegionVisibility regionVisibility = this.visibilityMap[i];
					if (regionVisibility.regionID == region.id)
					{
						regionVisibility.visiblity[(int)quality] = visibility;
						flag = true;
					}
				}
				if (!flag)
				{
					EBWorldPainterData.VisibleRegion.RegionVisibility regionVisibility2 = new EBWorldPainterData.VisibleRegion.RegionVisibility();
					regionVisibility2.regionID = region.id;
					regionVisibility2.visiblity[(int)quality] = visibility;
					for (int j = 0; j < EBWorldPainterData.eVISIBILITY_QUALITY_COUNT; j++)
					{
						if (j != (int)quality)
						{
							regionVisibility2.visiblity[j] = EBWorldPainterData.eVISIBILITY.Hidden;
						}
					}
					this.visibilityMap.Add(regionVisibility2);
				}
				for (int k = this.visibilityMap.Count - 1; k >= 0; k--)
				{
					EBWorldPainterData.VisibleRegion.RegionVisibility regionVisibility3 = this.visibilityMap[k];
					bool flag2 = true;
					for (int l = 0; l < EBWorldPainterData.eVISIBILITY_QUALITY_COUNT; l++)
					{
						flag2 &= (regionVisibility3.visiblity[l] == EBWorldPainterData.eVISIBILITY.Hidden);
					}
					if (flag2)
					{
						this.visibilityMap.RemoveAt(k);
					}
				}
			}

			// Token: 0x06002E0C RID: 11788 RVA: 0x000C2F4C File Offset: 0x000C114C
			public void ToggleSeesRegion<T>(T region, EBWorldPainterData.eVISIBILITY_QUALITY quality) where T : EBWorldPainterData.Region
			{
				if (this.SeesRegion<T>(region, quality) == EBWorldPainterData.eVISIBILITY.Hidden)
				{
					this.SetSeesRegion<T>(region, EBWorldPainterData.eVISIBILITY.Visible, quality);
				}
				else if (this.SeesRegion<T>(region, quality) == EBWorldPainterData.eVISIBILITY.Visible)
				{
					this.SetSeesRegion<T>(region, EBWorldPainterData.eVISIBILITY.Proxy, quality);
				}
				else
				{
					this.SetSeesRegion<T>(region, EBWorldPainterData.eVISIBILITY.Hidden, quality);
				}
			}

			// Token: 0x04001D97 RID: 7575
			public List<int> visibleRegions;

			// Token: 0x04001D98 RID: 7576
			public List<EBWorldPainterData.VisibleRegion.RegionVisibility> visibilityMap;

			// Token: 0x02000685 RID: 1669
			[Serializable]
			public class RegionVisibility
			{
				// Token: 0x06002E0D RID: 11789 RVA: 0x000C2F9C File Offset: 0x000C119C
				public RegionVisibility()
				{
					this.visiblity = new EBWorldPainterData.eVISIBILITY[EBWorldPainterData.eVISIBILITY_QUALITY_COUNT];
				}

				// Token: 0x04001D99 RID: 7577
				public int regionID;

				// Token: 0x04001D9A RID: 7578
				public EBWorldPainterData.eVISIBILITY[] visiblity;
			}
		}

		// Token: 0x02000686 RID: 1670
		[Serializable]
		public class RenderSettingRegion : EBWorldPainterData.Region
		{
			// Token: 0x06002E0E RID: 11790 RVA: 0x000C2FB4 File Offset: 0x000C11B4
			public RenderSettingRegion()
			{
				this.renderSetting = EBWorldPainterData.eRENDER_SETTING._0;
			}

			// Token: 0x04001D9B RID: 7579
			public EBWorldPainterData.eRENDER_SETTING renderSetting;
		}

		// Token: 0x02000687 RID: 1671
		[Serializable]
		public class RegionContainer<T> where T : EBWorldPainterData.Region, new()
		{
			// Token: 0x06002E0F RID: 11791 RVA: 0x000C2FC4 File Offset: 0x000C11C4
			public RegionContainer()
			{
				this.points = new List<EBWorldPainterData.Point>();
				this.regions = new List<T>();
			}

			// Token: 0x06002E10 RID: 11792 RVA: 0x000C2FE4 File Offset: 0x000C11E4
			public EBWorldPainterData.Point[] ClosestLine(EBWorldPainterData.Point p)
			{
				Vector2 location = p.location;
				float num = float.MaxValue;
				EBWorldPainterData.Point point = null;
				EBWorldPainterData.Point point2 = null;
				foreach (T t in this.regions)
				{
					for (int i = 0; i < t.points.Count; i++)
					{
						EBWorldPainterData.Point point3 = t.points[i];
						EBWorldPainterData.Point point4 = t.points[(i + 1) % t.points.Count];
						Vector2 location2 = point3.location;
						Vector2 location3 = point4.location;
						float num2 = Mathf.Abs((location3.x - location2.x) * (location2.y - location.y) - (location2.x - location.x) * (location3.y - location2.y)) / Mathf.Sqrt((location3.x - location2.x) * (location3.x - location2.x) + (location3.y - location2.y) * (location3.y - location2.y));
						float num3 = Vector2.Distance(location2, location) + Vector2.Distance(location3, location);
						if (num2 * num3 < num)
						{
							point = point3;
							point2 = point4;
							num = num2 * num3;
						}
					}
				}
				return new EBWorldPainterData.Point[]
				{
					point,
					point2
				};
			}

			// Token: 0x06002E11 RID: 11793 RVA: 0x000C3190 File Offset: 0x000C1390
			public EBWorldPainterData.Point ClosestPoint(EBWorldPainterData.Point p)
			{
				int index = -1;
				float num = float.MaxValue;
				for (int i = 0; i < this.points.Count; i++)
				{
					float num2 = Vector2.Distance(p.location, this.points[i].location);
					if (num2 < num)
					{
						index = i;
						num = num2;
					}
				}
				return this.points[index];
			}

			// Token: 0x06002E12 RID: 11794 RVA: 0x000C31F8 File Offset: 0x000C13F8
			public bool InsertPoint(EBWorldPainterData.Point pointToAdd, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
			{
				this.points.Add(pointToAdd);
				bool flag = false;
				foreach (T t in this.regions)
				{
					EBWorldPainterData.Region region = t;
					flag |= region.InsertPoint(pointToAdd, pBefore, pAfter);
				}
				return flag;
			}

			// Token: 0x06002E13 RID: 11795 RVA: 0x000C3278 File Offset: 0x000C1478
			public bool RemovePoint(EBWorldPainterData.Point p)
			{
				if (!this.points.Contains(p))
				{
					return false;
				}
				int num = 0;
				foreach (T t in this.regions)
				{
					EBWorldPainterData.Region region = t;
					if (region.ContainsPoint(p) && region.points.Count > 3)
					{
						num++;
					}
				}
				if (num != 1)
				{
					return false;
				}
				this.points.Remove(p);
				foreach (T t2 in this.regions)
				{
					EBWorldPainterData.Region region2 = t2;
					if (region2.ContainsPoint(p))
					{
						region2.points.Remove(p);
						break;
					}
				}
				return true;
			}

			// Token: 0x06002E14 RID: 11796 RVA: 0x000C339C File Offset: 0x000C159C
			public bool SplitRegionAcrossPoints(T region, EBWorldPainterData.Point p1, EBWorldPainterData.Point p2, List<EBWorldPainterData.VisibleRegion> visibilityRegions = null)
			{
				T t = region.SplitAcrossPoints<T>(p1, p2);
				if (t == null)
				{
					return false;
				}
				if (visibilityRegions != null)
				{
					foreach (EBWorldPainterData.VisibleRegion visibleRegion in visibilityRegions)
					{
						for (int i = 0; i < EBWorldPainterData.eVISIBILITY_QUALITY_COUNT; i++)
						{
							EBWorldPainterData.eVISIBILITY_QUALITY quality = (EBWorldPainterData.eVISIBILITY_QUALITY)i;
							visibleRegion.SetSeesRegion<T>(t, visibleRegion.SeesRegion<T>(region, quality), quality);
						}
					}
				}
				this.regions.Add(t);
				return true;
			}

			// Token: 0x06002E15 RID: 11797 RVA: 0x000C3454 File Offset: 0x000C1654
			public bool RemoveLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2, List<EBWorldPainterData.VisibleRegion> visibilityRegions = null)
			{
				T[] array = this.RegionsContainingLine(p1, p2);
				if (array.Length != 2)
				{
					return false;
				}
				T t = array[0];
				T t2 = array[1];
				EBWorldPainterData.Point point = (t.PointBefore(p1) != p2) ? t.PointBefore(p1) : t.PointAfter(p1);
				EBWorldPainterData.Point point2 = (t.PointBefore(p2) != p1) ? t.PointBefore(p2) : t.PointAfter(p2);
				EBWorldPainterData.Point point3 = (t2.PointBefore(p1) != p2) ? t2.PointBefore(p1) : t2.PointAfter(p1);
				EBWorldPainterData.Point point4 = (t2.PointBefore(p2) != p1) ? t2.PointBefore(p2) : t2.PointAfter(p2);
				if (point == point3 || point == point4 || point2 == point3 || point2 == point4)
				{
					return false;
				}
				t.MakeStartEnd(p1, p2);
				t2.MakeStartEnd(p1, p2);
				if (t.points[0] == t2.points[0])
				{
					t2.points.Reverse();
				}
				t.points.RemoveAt(0);
				t2.points.RemoveAt(0);
				T t3 = Activator.CreateInstance<T>();
				t3.points = new List<EBWorldPainterData.Point>(t.points);
				t3.points.AddRange(t2.points);
				this.regions.Remove(t);
				this.regions.Remove(t2);
				if (visibilityRegions != null)
				{
					foreach (EBWorldPainterData.VisibleRegion visibleRegion in visibilityRegions)
					{
						for (int i = 0; i < EBWorldPainterData.eVISIBILITY_QUALITY_COUNT; i++)
						{
							EBWorldPainterData.eVISIBILITY_QUALITY quality = (EBWorldPainterData.eVISIBILITY_QUALITY)i;
							EBWorldPainterData.eVISIBILITY eVISIBILITY = visibleRegion.SeesRegion<T>(t, quality);
							eVISIBILITY = ((eVISIBILITY != EBWorldPainterData.eVISIBILITY.Hidden) ? eVISIBILITY : visibleRegion.SeesRegion<T>(t2, quality));
							visibleRegion.SetSeesRegion<T>(t, EBWorldPainterData.eVISIBILITY.Hidden, quality);
							visibleRegion.SetSeesRegion<T>(t2, EBWorldPainterData.eVISIBILITY.Hidden, quality);
							visibleRegion.SetSeesRegion<T>(t3, eVISIBILITY, quality);
						}
					}
				}
				this.regions.Add(t3);
				return true;
			}

			// Token: 0x06002E16 RID: 11798 RVA: 0x000C3724 File Offset: 0x000C1924
			public T[] RegionsContainingPoints(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
			{
				List<T> list = new List<T>();
				foreach (T item in this.regions)
				{
					if (item.ContainsPoint(p1) && item.ContainsPoint(p2))
					{
						list.Add(item);
					}
				}
				return list.ToArray();
			}

			// Token: 0x06002E17 RID: 11799 RVA: 0x000C37BC File Offset: 0x000C19BC
			public T[] RegionsContainingLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
			{
				List<T> list = new List<T>();
				foreach (T item in this.regions)
				{
					if (item.ContainsLine(p1, p2))
					{
						list.Add(item);
					}
				}
				return list.ToArray();
			}

			// Token: 0x06002E18 RID: 11800 RVA: 0x000C3844 File Offset: 0x000C1A44
			public T[] RegionsPointIsInside(EBWorldPainterData.Point p1)
			{
				EBWorldPainterData.Point p2 = new EBWorldPainterData.Point(-100000f, -100000f);
				List<T> list = new List<T>();
				foreach (T t in this.regions)
				{
					int num = 0;
					for (int i = 0; i < t.points.Count; i++)
					{
						EBWorldPainterData.Point p3 = t.points[i];
						EBWorldPainterData.Point p4 = t.points[(i + 1) % t.points.Count];
						if (EBWorldPainterData.LinesCross(p1, p2, p3, p4))
						{
							num++;
						}
					}
					if (num % 2 == 1)
					{
						list.Add(t);
					}
				}
				return list.ToArray();
			}

			// Token: 0x06002E19 RID: 11801 RVA: 0x000C394C File Offset: 0x000C1B4C
			public T CurrentRegionPointInside(EBWorldPainterData.Point p1)
			{
				EBWorldPainterData.Point p2 = new EBWorldPainterData.Point(-100000f, -100000f);
				for (int i = 0; i < this.regions.Count; i++)
				{
					T t = this.regions[i];
					int num = 0;
					for (int j = 0; j < t.points.Count; j++)
					{
						EBWorldPainterData.Point p3 = t.points[j];
						EBWorldPainterData.Point p4 = t.points[(j + 1) % t.points.Count];
						if (EBWorldPainterData.LinesCross(p1, p2, p3, p4))
						{
							num++;
						}
					}
					if (num % 2 == 1)
					{
						if (i != 0)
						{
							T value = this.regions[0];
							this.regions[0] = t;
							this.regions[i] = value;
						}
						return t;
					}
				}
				return (T)((object)null);
			}

			// Token: 0x06002E1A RID: 11802 RVA: 0x000C3A48 File Offset: 0x000C1C48
			public T ClosestRegionToPoint(EBWorldPainterData.Point p)
			{
				float num = float.MaxValue;
				T result = (T)((object)null);
				foreach (T t in this.regions)
				{
					EBWorldPainterData.Point point = t.Center();
					float num2 = Vector2.Distance(p.location, point.location);
					if (num2 < num)
					{
						result = t;
						num = num2;
					}
				}
				return result;
			}

			// Token: 0x06002E1B RID: 11803 RVA: 0x000C3AE8 File Offset: 0x000C1CE8
			public List<EBWorldPainterData.Line> LinesSharedByRegions(T region1, T region2)
			{
				List<EBWorldPainterData.Line> list = new List<EBWorldPainterData.Line>();
				List<EBWorldPainterData.Point> list2 = region1.points;
				for (int i = 0; i < list2.Count; i++)
				{
					EBWorldPainterData.Point p = list2[i];
					EBWorldPainterData.Point p2 = list2[(i + 1) % list2.Count];
					if (region2.ContainsLine(p, p2))
					{
						list.Add(new EBWorldPainterData.Line(p, p2));
					}
				}
				return list;
			}

			// Token: 0x06002E1C RID: 11804 RVA: 0x000C3B5C File Offset: 0x000C1D5C
			public void SetWorldBounds(Bounds worldBounds)
			{
				if (this.regions.Count == 0)
				{
					Debug.LogError("Initing region", new object[0]);
					Vector2 l = new Vector2(worldBounds.min.x, worldBounds.min.z);
					Vector2 l2 = new Vector2(worldBounds.min.x, worldBounds.max.z);
					Vector2 l3 = new Vector2(worldBounds.max.x, worldBounds.max.z);
					Vector2 l4 = new Vector2(worldBounds.max.x, worldBounds.min.z);
					this.points.Add(new EBWorldPainterData.Point(l));
					this.points.Add(new EBWorldPainterData.Point(l2));
					this.points.Add(new EBWorldPainterData.Point(l3));
					this.points.Add(new EBWorldPainterData.Point(l4));
					T t = Activator.CreateInstance<T>();
					t.points.Add(this.points[0]);
					t.points.Add(this.points[1]);
					t.points.Add(this.points[2]);
					t.points.Add(this.points[3]);
					this.regions.Add(t);
				}
			}

			// Token: 0x06002E1D RID: 11805 RVA: 0x000C3CF4 File Offset: 0x000C1EF4
			public void Unpack()
			{
				foreach (T t in this.regions)
				{
					for (int i = t.points.Count - 1; i >= 0; i--)
					{
						bool flag = false;
						foreach (EBWorldPainterData.Point point in this.points)
						{
							if (t.points[i].location == point.location)
							{
								t.points[i] = point;
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							Debug.LogWarning("Can't hook back up a region point!", new object[0]);
						}
					}
				}
			}

			// Token: 0x04001D9C RID: 7580
			public List<EBWorldPainterData.Point> points;

			// Token: 0x04001D9D RID: 7581
			public List<T> regions;
		}

		// Token: 0x02000688 RID: 1672
		[Serializable]
		public class MergeRegionContainer : EBWorldPainterData.RegionContainer<EBWorldPainterData.MergeRegion>
		{
		}

		// Token: 0x02000689 RID: 1673
		[Serializable]
		public class VisibleRegionContainer : EBWorldPainterData.RegionContainer<EBWorldPainterData.VisibleRegion>
		{
		}

		// Token: 0x0200068A RID: 1674
		[Serializable]
		public class RenderSettingRegionContainer : EBWorldPainterData.RegionContainer<EBWorldPainterData.RenderSettingRegion>
		{
		}
	}
}
