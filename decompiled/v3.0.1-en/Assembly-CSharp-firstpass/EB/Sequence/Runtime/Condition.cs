using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200045C RID: 1116
	public abstract class Condition : Operation
	{
		// Token: 0x06001B08 RID: 6920 RVA: 0x00073920 File Offset: 0x00071B20
		public override void OnInputChanged()
		{
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00073934 File Offset: 0x00071B34
		public override void Init()
		{
			base.Init();
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00073950 File Offset: 0x00071B50
		[Entry]
		public void Check()
		{
			this.Activate();
		}

		// Token: 0x04001254 RID: 4692
		[Property]
		public bool AutoCheck = true;
	}
}
