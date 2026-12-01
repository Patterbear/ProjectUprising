using System;

namespace Pathfinding
{
	// Token: 0x020000A4 RID: 164
	[Serializable]
	public abstract class PathModifier : IPathModifier
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600062C RID: 1580
		public abstract ModifierData input { get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600062D RID: 1581
		public abstract ModifierData output { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0003B4AC File Offset: 0x000396AC
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0003B4B4 File Offset: 0x000396B4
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

		// Token: 0x06000630 RID: 1584 RVA: 0x0003B4C0 File Offset: 0x000396C0
		public void Awake(Seeker s)
		{
			this.seeker = s;
			if (s != null)
			{
				s.RegisterModifier(this);
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0003B4DC File Offset: 0x000396DC
		public void OnDestroy(Seeker s)
		{
			if (s != null)
			{
				s.DeregisterModifier(this);
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0003B4F4 File Offset: 0x000396F4
		[Obsolete]
		public virtual void ApplyOriginal(Path p)
		{
		}

		// Token: 0x06000633 RID: 1587
		public abstract void Apply(Path p, ModifierData source);

		// Token: 0x06000634 RID: 1588 RVA: 0x0003B4F8 File Offset: 0x000396F8
		[Obsolete]
		public virtual void PreProcess(Path p)
		{
		}

		// Token: 0x040004C5 RID: 1221
		public int priority;

		// Token: 0x040004C6 RID: 1222
		[NonSerialized]
		public Seeker seeker;
	}
}
