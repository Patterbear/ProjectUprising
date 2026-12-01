using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000B2 RID: 178
	[AddComponentMenu("Pathfinding/Navmesh/RelevantGraphSurface")]
	public class RelevantGraphSurface : MonoBehaviour
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0003EFC0 File Offset: 0x0003D1C0
		public Vector3 Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x0003EFC8 File Offset: 0x0003D1C8
		public RelevantGraphSurface Next
		{
			get
			{
				return this.next;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0003EFD0 File Offset: 0x0003D1D0
		public RelevantGraphSurface Prev
		{
			get
			{
				return this.prev;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0003EFD8 File Offset: 0x0003D1D8
		public static RelevantGraphSurface Root
		{
			get
			{
				return RelevantGraphSurface.root;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0003EFE0 File Offset: 0x0003D1E0
		public void UpdatePosition()
		{
			this.position = base.transform.position;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0003EFF4 File Offset: 0x0003D1F4
		private void OnEnable()
		{
			this.UpdatePosition();
			if (RelevantGraphSurface.root == null)
			{
				RelevantGraphSurface.root = this;
			}
			else
			{
				this.next = RelevantGraphSurface.root;
				RelevantGraphSurface.root.prev = this;
				RelevantGraphSurface.root = this;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0003F034 File Offset: 0x0003D234
		private void OnDisable()
		{
			if (RelevantGraphSurface.root == this)
			{
				RelevantGraphSurface.root = this.next;
				if (RelevantGraphSurface.root != null)
				{
					RelevantGraphSurface.root.prev = null;
				}
			}
			else
			{
				if (this.prev != null)
				{
					this.prev.next = this.next;
				}
				if (this.next != null)
				{
					this.next.prev = this.prev;
				}
			}
			this.prev = null;
			this.next = null;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0003F0D0 File Offset: 0x0003D2D0
		public static void UpdateAllPositions()
		{
			RelevantGraphSurface relevantGraphSurface = RelevantGraphSurface.root;
			while (relevantGraphSurface != null)
			{
				relevantGraphSurface.UpdatePosition();
				relevantGraphSurface = relevantGraphSurface.Next;
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0003F104 File Offset: 0x0003D304
		public static void FindAllGraphSurfaces()
		{
			RelevantGraphSurface[] array = UnityEngine.Object.FindObjectsOfType(typeof(RelevantGraphSurface)) as RelevantGraphSurface[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDisable();
				array[i].OnEnable();
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0003F14C File Offset: 0x0003D34C
		public void OnDrawGizmos()
		{
			Gizmos.color = new Color(0.22352941f, 0.827451f, 0.18039216f, 0.4f);
			Gizmos.DrawLine(base.transform.position - Vector3.up * this.maxRange, base.transform.position + Vector3.up * this.maxRange);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0003F1BC File Offset: 0x0003D3BC
		public void OnDrawGizmosSelected()
		{
			Gizmos.color = new Color(0.22352941f, 0.827451f, 0.18039216f);
			Gizmos.DrawLine(base.transform.position - Vector3.up * this.maxRange, base.transform.position + Vector3.up * this.maxRange);
		}

		// Token: 0x04000529 RID: 1321
		private static RelevantGraphSurface root;

		// Token: 0x0400052A RID: 1322
		public float maxRange = 1f;

		// Token: 0x0400052B RID: 1323
		private RelevantGraphSurface prev;

		// Token: 0x0400052C RID: 1324
		private RelevantGraphSurface next;

		// Token: 0x0400052D RID: 1325
		private Vector3 position;
	}
}
