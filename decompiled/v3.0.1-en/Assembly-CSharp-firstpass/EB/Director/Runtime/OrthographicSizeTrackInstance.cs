using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C6 RID: 966
	public class OrthographicSizeTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017C7 RID: 6087 RVA: 0x00065028 File Offset: 0x00063228
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null && this._target.GetComponent<Camera>() != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float orthographicSize = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.GetComponent<Camera>().orthographicSize = orthographicSize;
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00065084 File Offset: 0x00063284
		public override void SaveState()
		{
			if (this._target != null && this._target.GetComponent<Camera>() != null)
			{
				this._state = this._target.GetComponent<Camera>().orthographicSize;
			}
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000650D0 File Offset: 0x000632D0
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._target.GetComponent<Camera>().orthographicSize = this._state;
			}
		}

		// Token: 0x04000F6A RID: 3946
		private float _state;
	}
}
