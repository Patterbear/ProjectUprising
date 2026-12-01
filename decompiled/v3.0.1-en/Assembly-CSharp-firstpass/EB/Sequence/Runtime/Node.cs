using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000454 RID: 1108
	public class Node : IDisposable
	{
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000735A4 File Offset: 0x000717A4
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000735AC File Offset: 0x000717AC
		public Component Parent { get; set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000735B8 File Offset: 0x000717B8
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x000735C0 File Offset: 0x000717C0
		public int Id { get; set; }

		// Token: 0x06001AE0 RID: 6880 RVA: 0x000735CC File Offset: 0x000717CC
		public virtual void Init()
		{
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000735D0 File Offset: 0x000717D0
		public virtual void Dispose()
		{
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x000735D4 File Offset: 0x000717D4
		public virtual void OnInputChanged()
		{
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x000735D8 File Offset: 0x000717D8
		public virtual void GlobalValueChanged()
		{
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x000735DC File Offset: 0x000717DC
		public virtual void Serialize(BitStream bs)
		{
		}

		// Token: 0x04001246 RID: 4678
		public static string kAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
	}
}
