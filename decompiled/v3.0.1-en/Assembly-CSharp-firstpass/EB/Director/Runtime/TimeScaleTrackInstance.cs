using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C7 RID: 967
	public class TimeScaleTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017CB RID: 6091 RVA: 0x00065104 File Offset: 0x00063304
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (DirectorInformation.LerpToNextCamera)
			{
				Time.timeScale = Mathf.Lerp(DirectorInformation.LastTimeScale, from.FloatValue, DirectorInformation.LerpProgress);
				DirectorInformation.LastTimeScale = Time.timeScale;
				return;
			}
			Time.timeScale = Mathf.Lerp(from.FloatValue, to.FloatValue, blend);
			DirectorInformation.LastTimeScale = Time.timeScale;
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0006517C File Offset: 0x0006337C
		public override void SaveState()
		{
			this._state = Time.timeScale;
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0006518C File Offset: 0x0006338C
		public override void RestoreState()
		{
			Time.timeScale = this._state;
		}

		// Token: 0x04000F6B RID: 3947
		private float _state;
	}
}
