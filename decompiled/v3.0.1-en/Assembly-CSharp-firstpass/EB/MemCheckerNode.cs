using System;

namespace EB
{
	// Token: 0x02000373 RID: 883
	public class MemCheckerNode
	{
		// Token: 0x060015C1 RID: 5569 RVA: 0x0005B048 File Offset: 0x00059248
		public MemCheckerNode(string _name, object obj, bool dupe = false)
		{
			this.name = _name;
			this.weak = new WeakReference(obj);
			this._dupe = dupe;
		}

		// Token: 0x04000E5E RID: 3678
		public string name;

		// Token: 0x04000E5F RID: 3679
		public WeakReference weak;

		// Token: 0x04000E60 RID: 3680
		public bool _dupe;
	}
}
