using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000628 RID: 1576
	public class EBDynamicPointLightInstance : EBGenericPoolType
	{
		// Token: 0x06002C77 RID: 11383 RVA: 0x000B5890 File Offset: 0x000B3A90
		public EBDynamicPointLightInstance()
		{
			this.Intensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
			this.Gradient = new Gradient();
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002C78 RID: 11384 RVA: 0x000B58FC File Offset: 0x000B3AFC
		// (set) Token: 0x06002C79 RID: 11385 RVA: 0x000B5904 File Offset: 0x000B3B04
		public float Lifetime { get; private set; }

		// Token: 0x06002C7A RID: 11386 RVA: 0x000B5910 File Offset: 0x000B3B10
		public void EnableSimMode(bool enable)
		{
			if (enable)
			{
				this.IsPlaying = false;
				this.SimMode = true;
				this.Play();
			}
			else
			{
				this.Stop();
			}
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000B5938 File Offset: 0x000B3B38
		private void OnEnable()
		{
			if (this.AutoPlay)
			{
				this.Play();
			}
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000B594C File Offset: 0x000B3B4C
		public override void Play()
		{
			if (this.IsPlaying)
			{
				return;
			}
			this.Reset();
			EBDynamicPointLightManager.Instance.Register(this);
			this.IsPlaying = true;
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000B5980 File Offset: 0x000B3B80
		public override void Stop()
		{
			if (!this.IsPlaying)
			{
				return;
			}
			this.Reset();
			EBDynamicPointLightManager.Instance.DeRegister(this);
			this.IsPlaying = false;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000B59B4 File Offset: 0x000B3BB4
		public void Reset()
		{
			this.Lifetime = 0f;
			this._PrevTick = 0f;
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000B59CC File Offset: 0x000B3BCC
		private void OnDestroy()
		{
			if (this.IsPlaying)
			{
				this.Stop();
			}
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000B59E0 File Offset: 0x000B3BE0
		private void Update()
		{
			if (this.IsPlaying && !this.SimMode)
			{
				this.Sim(Time.time);
			}
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000B5A04 File Offset: 0x000B3C04
		public void Sim(float tick)
		{
			if (!this.IsPlaying)
			{
				return;
			}
			float num = tick - this._PrevTick;
			if (this._PrevTick == 0f)
			{
				num = 0f;
			}
			this._PrevTick = tick;
			this.Lifetime += num;
			if (this.OneShot && this.Lifetime > this.CycleTime)
			{
				this.Stop();
			}
		}

		// Token: 0x04001B1D RID: 6941
		public AnimationCurve Intensity;

		// Token: 0x04001B1E RID: 6942
		public float IntensityMultiplier = 1f;

		// Token: 0x04001B1F RID: 6943
		public float IntensityFallOffDistance = 1f;

		// Token: 0x04001B20 RID: 6944
		public Gradient Gradient;

		// Token: 0x04001B21 RID: 6945
		public float CycleTime = 1f;

		// Token: 0x04001B22 RID: 6946
		public bool AutoPlay = true;

		// Token: 0x04001B23 RID: 6947
		public bool OneShot = true;

		// Token: 0x04001B24 RID: 6948
		public bool SimMode;

		// Token: 0x04001B25 RID: 6949
		private float _PrevTick;
	}
}
