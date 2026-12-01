using System;
using System.Collections;
using UnityEngine;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200045A RID: 1114
	public abstract class Event : Operation
	{
		// Token: 0x06001B01 RID: 6913 RVA: 0x000737CC File Offset: 0x000719CC
		public virtual bool CheckActivate(GameObject instigator, object target)
		{
			return true;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000737D0 File Offset: 0x000719D0
		public override bool Update()
		{
			this.Out.Invoke();
			return false;
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000737E0 File Offset: 0x000719E0
		public override void Init()
		{
			base.Init();
			EventList eventList = (EventList)Event._active[base.GetType()];
			if (eventList == null)
			{
				eventList = new EventList();
				Event._active[base.GetType()] = eventList;
			}
			eventList.Add(this);
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x00073830 File Offset: 0x00071A30
		public override void Dispose()
		{
			EventList eventList = (EventList)Event._active[base.GetType()];
			eventList.Remove(this);
			base.Dispose();
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00073860 File Offset: 0x00071A60
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EventList eventList = (EventList)Event._active[eventType];
			if (eventList == null)
			{
				return;
			}
			eventList.Check();
			foreach (object obj in eventList)
			{
				Event @event = (Event)obj;
				if (@event.CheckActivate(instigator, target))
				{
					@event.Activate();
					if (!@event.AllowPropagation)
					{
						break;
					}
				}
			}
		}

		// Token: 0x04001250 RID: 4688
		private static Hashtable _active = new Hashtable();

		// Token: 0x04001251 RID: 4689
		[Property]
		public int Priority;

		// Token: 0x04001252 RID: 4690
		[Property]
		public bool AllowPropagation = true;

		// Token: 0x04001253 RID: 4691
		[Trigger]
		public Trigger Out = new Trigger();
	}
}
