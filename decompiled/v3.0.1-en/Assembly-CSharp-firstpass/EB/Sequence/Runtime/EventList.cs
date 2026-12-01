using System;
using System.Collections;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000458 RID: 1112
	public class EventList : ArrayList
	{
		// Token: 0x06001AFA RID: 6906 RVA: 0x00073740 File Offset: 0x00071940
		public void Add(Event e)
		{
			this._dirty = true;
			base.Add(e);
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00073754 File Offset: 0x00071954
		public void Remove(Event e)
		{
			base.Remove(e);
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00073760 File Offset: 0x00071960
		public void Check()
		{
			if (this._dirty)
			{
				this._dirty = false;
				base.Sort(EventList._compare);
			}
		}

		// Token: 0x0400124E RID: 4686
		private bool _dirty;

		// Token: 0x0400124F RID: 4687
		private static EventList.EventCompare _compare = new EventList.EventCompare();

		// Token: 0x02000459 RID: 1113
		private class EventCompare : IComparer
		{
			// Token: 0x06001AFE RID: 6910 RVA: 0x00073788 File Offset: 0x00071988
			public int Compare(object e1, object e2)
			{
				return ((Event)e2).Priority - ((Event)e1).Priority;
			}
		}
	}
}
