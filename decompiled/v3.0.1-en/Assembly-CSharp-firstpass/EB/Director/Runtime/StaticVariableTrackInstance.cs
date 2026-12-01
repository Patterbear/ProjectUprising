using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020003CD RID: 973
	public class StaticVariableTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017DF RID: 6111 RVA: 0x000657A8 File Offset: 0x000639A8
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, null, blend, from, to);
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000657C0 File Offset: 0x000639C0
		public override void SaveState()
		{
			base.SaveState();
			Type type = Utils.GetType(this._group.targetName);
			if (type != null)
			{
				this._field = type.GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
				if (this._field != null)
				{
					this._default = this._field.GetValue(null);
				}
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00065830 File Offset: 0x00063A30
		public override void RestoreState()
		{
			if (this._default != null)
			{
				this._field.SetValue(null, this._default);
			}
			base.RestoreState();
		}

		// Token: 0x04000F76 RID: 3958
		private FieldInfo _field;

		// Token: 0x04000F77 RID: 3959
		private VariableType _type;

		// Token: 0x04000F78 RID: 3960
		private object _default;
	}
}
