using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020003C3 RID: 963
	public class CameraShakeInstance : BlendableTrackInstance
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x00064754 File Offset: 0x00062954
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00064758 File Offset: 0x00062958
		public override void SaveState()
		{
			if (this._target != null)
			{
				this._state = QuatPos.FromTransform(this._target.transform, this._track.space);
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00064798 File Offset: 0x00062998
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._state.Apply(this._target.transform, this._track.space);
			}
		}

		// Token: 0x04000F5F RID: 3935
		private QuatPos _state;
	}
}
