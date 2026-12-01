using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020003CB RID: 971
	public class EnableComponentTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060017DA RID: 6106 RVA: 0x000656E0 File Offset: 0x000638E0
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._component != null)
			{
				bool boolValue = from.BoolValue;
				if (this._component.enabled != boolValue)
				{
					this._component.enabled = boolValue;
				}
			}
		}
	}
}
