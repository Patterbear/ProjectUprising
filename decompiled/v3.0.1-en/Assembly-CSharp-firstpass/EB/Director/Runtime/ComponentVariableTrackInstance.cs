using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020003CC RID: 972
	public class ComponentVariableTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060017DC RID: 6108 RVA: 0x0006572C File Offset: 0x0006392C
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, this._component, blend, from, to);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00065748 File Offset: 0x00063948
		public override void SaveState()
		{
			base.SaveState();
			if (this._component != null)
			{
				this._field = this._component.GetType().GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
			}
		}

		// Token: 0x04000F74 RID: 3956
		private FieldInfo _field;

		// Token: 0x04000F75 RID: 3957
		private VariableType _type;
	}
}
