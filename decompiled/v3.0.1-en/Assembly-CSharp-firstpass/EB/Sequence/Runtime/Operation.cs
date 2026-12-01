using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000457 RID: 1111
	public abstract class Operation : Node
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x000736D4 File Offset: 0x000718D4
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x000736DC File Offset: 0x000718DC
		public virtual bool IsActive { get; set; }

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000736E8 File Offset: 0x000718E8
		public virtual bool Activate()
		{
			if (!this.IsActive)
			{
				this.DebugPrint("OnActivate: ");
				this.IsActive = true;
				base.Parent.AddToUpdate(this);
				return true;
			}
			return false;
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x00073724 File Offset: 0x00071924
		public virtual bool Update()
		{
			return false;
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x00073728 File Offset: 0x00071928
		public virtual void DebugPrint(string prefix = "")
		{
		}

		// Token: 0x0400124C RID: 4684
		[Property]
		public string PrintMessage = string.Empty;
	}
}
