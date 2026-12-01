using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000455 RID: 1109
	public class Trigger
	{
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06001AE6 RID: 6886 RVA: 0x000735E8 File Offset: 0x000717E8
		// (remove) Token: 0x06001AE7 RID: 6887 RVA: 0x00073604 File Offset: 0x00071804
		public event Action trigger;

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00073620 File Offset: 0x00071820
		public bool IsValid()
		{
			return this.trigger != null;
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x00073630 File Offset: 0x00071830
		public void Invoke()
		{
			if (this.trigger != null)
			{
				this.trigger();
			}
		}
	}
}
