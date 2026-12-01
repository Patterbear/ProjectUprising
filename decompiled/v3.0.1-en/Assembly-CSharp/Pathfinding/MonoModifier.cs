using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000A5 RID: 165
	[Serializable]
	public abstract class MonoModifier : MonoBehaviour, IPathModifier
	{
		// Token: 0x06000636 RID: 1590 RVA: 0x0003B504 File Offset: 0x00039704
		public void OnEnable()
		{
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0003B508 File Offset: 0x00039708
		public void OnDisable()
		{
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0003B50C File Offset: 0x0003970C
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0003B514 File Offset: 0x00039714
		public int Priority
		{
			get
			{
				return this.priority;
			}
			set
			{
				this.priority = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600063A RID: 1594
		public abstract ModifierData input { get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600063B RID: 1595
		public abstract ModifierData output { get; }

		// Token: 0x0600063C RID: 1596 RVA: 0x0003B520 File Offset: 0x00039720
		public void Awake()
		{
			this.seeker = base.GetComponent<Seeker>();
			if (this.seeker != null)
			{
				this.seeker.RegisterModifier(this);
			}
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0003B54C File Offset: 0x0003974C
		public void OnDestroy()
		{
			if (this.seeker != null)
			{
				this.seeker.DeregisterModifier(this);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0003B56C File Offset: 0x0003976C
		[Obsolete]
		public virtual void ApplyOriginal(Path p)
		{
		}

		// Token: 0x0600063F RID: 1599
		public abstract void Apply(Path p, ModifierData source);

		// Token: 0x06000640 RID: 1600 RVA: 0x0003B570 File Offset: 0x00039770
		[Obsolete]
		public virtual void PreProcess(Path p)
		{
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0003B574 File Offset: 0x00039774
		[Obsolete]
		public virtual Vector3[] Apply(GraphNode[] path, Vector3 start, Vector3 end, int startIndex, int endIndex, NavGraph graph)
		{
			Vector3[] array = new Vector3[endIndex - startIndex];
			for (int i = startIndex; i < endIndex; i++)
			{
				array[i - startIndex] = (Vector3)path[i].position;
			}
			return array;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0003B5C0 File Offset: 0x000397C0
		[Obsolete]
		public virtual Vector3[] Apply(Vector3[] path, Vector3 start, Vector3 end)
		{
			return path;
		}

		// Token: 0x040004C7 RID: 1223
		[NonSerialized]
		public Seeker seeker;

		// Token: 0x040004C8 RID: 1224
		public int priority;
	}
}
