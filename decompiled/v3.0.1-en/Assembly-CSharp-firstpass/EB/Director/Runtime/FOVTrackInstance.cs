using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C5 RID: 965
	public class FOVTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017C3 RID: 6083 RVA: 0x00064DBC File Offset: 0x00062FBC
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (this._target.GetComponent<Camera>() == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (DirectorInformation.LerpToNextCamera && Application.isPlaying)
			{
				this._parent.PlayTime = 0f;
				this.timeToLerp = DirectorInformation.LerpTime;
				if (this.timer < this.timeToLerp)
				{
					this.timer += Time.deltaTime;
					float t = EZAnimation.sinusInOut(this.timer, 0f, 1f, this.timeToLerp);
					float num = Mathf.Lerp(DirectorInformation.LastFOV, from.FloatValue, t);
					this._target.GetComponent<Camera>().fieldOfView = num;
					DirectorInformation.LastFOV = num;
					if (this.timer > this.timeToLerp)
					{
						this._target.GetComponent<Camera>().fieldOfView = from.FloatValue;
					}
				}
				return;
			}
			if (this._target != null && this._target.GetComponent<Camera>() != null && !DirectorInformation.LerpToNextCamera)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num2 = Mathf.Lerp(floatValue, floatValue2, blend);
				if (num2 == 0f)
				{
					num2 = 45f;
				}
				this._target.GetComponent<Camera>().fieldOfView = num2;
				DirectorInformation.LastFOV = num2;
			}
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x00064F44 File Offset: 0x00063144
		public override void SaveState()
		{
			if (this._target != null)
			{
				if (this._target.GetComponent<Camera>() == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				this._state = this._target.GetComponent<Camera>().fieldOfView;
			}
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00064FA4 File Offset: 0x000631A4
		public override void RestoreState()
		{
			if (this._target != null)
			{
				if (this._target.GetComponent<Camera>() == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				if (this._state == 0f)
				{
					this._state = 45f;
				}
				this._target.GetComponent<Camera>().fieldOfView = this._state;
			}
		}

		// Token: 0x04000F66 RID: 3942
		private float _state;

		// Token: 0x04000F67 RID: 3943
		private Camera targetCamera;

		// Token: 0x04000F68 RID: 3944
		private float timer;

		// Token: 0x04000F69 RID: 3945
		private float timeToLerp = 0.75f;
	}
}
