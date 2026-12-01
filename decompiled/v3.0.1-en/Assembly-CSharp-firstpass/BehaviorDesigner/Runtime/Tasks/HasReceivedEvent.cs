using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021A RID: 538
	[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
	[TaskDescription("Returns success as soon as the event specified by eventName has been received.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=123")]
	public class HasReceivedEvent : Conditional
	{
		// Token: 0x060009A1 RID: 2465 RVA: 0x00020620 File Offset: 0x0001E820
		public override void OnAwake()
		{
			base.Owner.RegisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
			base.Owner.RegisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
			base.Owner.RegisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
			base.Owner.RegisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000206B8 File Offset: 0x0001E8B8
		public override TaskStatus OnUpdate()
		{
			return (!this.eventReceived) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000206CC File Offset: 0x0001E8CC
		public override void OnEnd()
		{
			this.eventReceived = false;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000206D8 File Offset: 0x0001E8D8
		private void ReceivedEvent()
		{
			this.eventReceived = true;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x000206E4 File Offset: 0x0001E8E4
		private void ReceivedEvent(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00020714 File Offset: 0x0001E914
		private void ReceivedEvent(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00020778 File Offset: 0x0001E978
		private void ReceivedEvent(object arg1, object arg2, object arg3)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
			if (this.storedValue3 != null && !this.storedValue3.IsNone)
			{
				this.storedValue3.SetValue(arg3);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00020800 File Offset: 0x0001EA00
		public override void OnBehaviorComplete()
		{
			base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00020854 File Offset: 0x0001EA54
		public override void OnReset()
		{
			this.eventName = string.Empty;
		}

		// Token: 0x04000761 RID: 1889
		[Tooltip("The name of the event to receive")]
		public SharedString eventName = string.Empty;

		// Token: 0x04000762 RID: 1890
		[SharedRequired]
		[Tooltip("Optionally store the first sent argument")]
		public SharedVariable storedValue1;

		// Token: 0x04000763 RID: 1891
		[SharedRequired]
		[Tooltip("Optionally store the second sent argument")]
		public SharedVariable storedValue2;

		// Token: 0x04000764 RID: 1892
		[SharedRequired]
		[Tooltip("Optionally store the third sent argument")]
		public SharedVariable storedValue3;

		// Token: 0x04000765 RID: 1893
		private bool eventReceived;
	}
}
