using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000453 RID: 1107
	public class Exception : Exception
	{
		// Token: 0x06001AD7 RID: 6871 RVA: 0x0007356C File Offset: 0x0007176C
		public Exception(Node node, string message) : base(message)
		{
			this.Node = node;
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x0007357C File Offset: 0x0007177C
		// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x00073584 File Offset: 0x00071784
		public Node Node { get; set; }
	}
}
