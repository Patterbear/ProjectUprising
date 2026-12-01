using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000456 RID: 1110
	public class Variable : Node
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x0007365C File Offset: 0x0007185C
		public bool IsNull
		{
			get
			{
				return base.Id == 0;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00073668 File Offset: 0x00071868
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x0007366C File Offset: 0x0007186C
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00073670 File Offset: 0x00071870
		public T GetValue<T>()
		{
			object value = this.Value;
			if (value != null && value is T)
			{
				return (T)((object)value);
			}
			return default(T);
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x000736A8 File Offset: 0x000718A8
		public override void GlobalValueChanged()
		{
			this.ValueChanged();
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x000736B0 File Offset: 0x000718B0
		public void ValueChanged()
		{
			base.Parent.VariableChanged(this);
		}

		// Token: 0x0400124A RID: 4682
		public const string ValueLinkName = "Value";

		// Token: 0x0400124B RID: 4683
		public static Variable Null = new Variable();
	}
}
