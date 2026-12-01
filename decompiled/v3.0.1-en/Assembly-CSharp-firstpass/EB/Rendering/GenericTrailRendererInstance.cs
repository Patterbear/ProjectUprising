using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002DF RID: 735
	public class GenericTrailRendererInstance : GenericPoolType
	{
		// Token: 0x0600112F RID: 4399 RVA: 0x000483A8 File Offset: 0x000465A8
		public override void Play()
		{
			this.Play(Time.time);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000483B8 File Offset: 0x000465B8
		public void Play(float time)
		{
			if (this.IsPlaying)
			{
				return;
			}
			if (this.trailConfig.Point1 == null || this.trailConfig.Point2 == null)
			{
				return;
			}
			this.trailConfig.Point1.transform.localPosition = this._OriginalPos1;
			this.trailConfig.Point2.transform.localPosition = this._OriginalPos2;
			this.trailRenderer = MeshRendererManager.Instance.GetTrailRenderer(this.TrailLength);
			Animation component = base.GetComponent<Animation>();
			if (component && !component.isPlaying)
			{
				component.Play();
			}
			this.trailRenderer.TrailTime = this.TrailTime;
			this.UpdateValues();
			this.trailRenderer.SetupTrail(time);
			this.IsPlaying = true;
			this.UpdateTrailRenderer();
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000484A0 File Offset: 0x000466A0
		public void StartFadingAsCatchUp(float catchupTime = 1f)
		{
			if (this.IsPlaying)
			{
				this.trailRenderer.TrailConfigInstance.TrailType = TrailRenderer.eTRAIL_TYPE.CatchupOneShot;
				this.trailRenderer.TrailConfigInstance.FadeStartTime = this.TrailTime;
				this.trailRenderer.TrailConfigInstance.FadeDuration = catchupTime;
				this.trailRenderer.StartFadingNow();
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000484FC File Offset: 0x000466FC
		public override void Stop()
		{
			if (this.trailRenderer != null)
			{
				this.PauseOffset = 0f;
				this.trailRenderer.Reset();
				if (Application.isPlaying)
				{
					MeshRendererManager.Instance.ReturnTrailRenderer(this.trailRenderer);
				}
				this.trailRenderer = null;
			}
			this.IsPlaying = false;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00048558 File Offset: 0x00046758
		private void Awake()
		{
			if (this.trailConfig.Point1 == null || this.trailConfig.Point2 == null)
			{
				this.IsPlaying = false;
				return;
			}
			this._OriginalPos1 = this.trailConfig.Point1.transform.localPosition;
			this._OriginalPos2 = this.trailConfig.Point2.transform.localPosition;
			if (this.AutoPlay)
			{
				this.IsPlaying = false;
				this.Play(Time.time);
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000485EC File Offset: 0x000467EC
		public void Pause(bool pause)
		{
			this.IsPaused = pause;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000485F8 File Offset: 0x000467F8
		private void LateUpdate()
		{
			if (this.IsPaused)
			{
				this.PauseOffset += Time.deltaTime;
				return;
			}
			if (this.isSim)
			{
				return;
			}
			if (this.trailRenderer != null)
			{
				this.UpdateTrailRenderer();
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00048638 File Offset: 0x00046838
		public virtual void UpdateTrailRenderer()
		{
			if (!this.trailRenderer.Update(this.PauseOffset))
			{
				this.Stop();
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00048658 File Offset: 0x00046858
		private void OnDestroy()
		{
			if (this.trailRenderer != null)
			{
				this.Stop();
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0004866C File Offset: 0x0004686C
		public void UpdateValues()
		{
			this.trailRenderer.TrailConfigInstance = this.trailConfig;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00048680 File Offset: 0x00046880
		public void ConvertFramesToSeconds(float fps = 30f)
		{
			this.TrailTime = (float)this.TrailTimeInFrames / fps;
			this.trailConfig.FadeStartTime = (float)this.FadeStartTimeInFrames / fps;
			this.trailConfig.FadeDuration = (float)this.FadeDurationInFrames / fps;
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x000486BC File Offset: 0x000468BC
		public void ConvertSecondsToFrames(float fps = 30f)
		{
			this.TrailTimeInFrames = Mathf.FloorToInt(this.TrailTime * fps);
			this.FadeStartTimeInFrames = Mathf.FloorToInt(this.trailConfig.FadeStartTime * fps);
			this.FadeDurationInFrames = Mathf.FloorToInt(this.trailConfig.FadeDuration * fps);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0004870C File Offset: 0x0004690C
		public void UpdatePointsAndEnable(GameObject p1, GameObject p2)
		{
			this.trailRenderer.TrailConfigInstance.Point1 = p1;
			this.trailRenderer.TrailConfigInstance.Point2 = p2;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0004873C File Offset: 0x0004693C
		public void OffsetPoints(Vector3 p1, Vector3 p2, bool useLocalOffsets)
		{
			this.trailConfig.Offset1 = p1;
			this.trailConfig.Offset2 = p2;
			this.trailConfig.UseLocalOffsets = useLocalOffsets;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00048770 File Offset: 0x00046970
		public void ClearSimulate()
		{
			GameObject gameObject = GameObject.Find("EditorTrailRender");
			if (gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
			this.trailRenderer = null;
			this.IsPlaying = false;
			this.isSim = false;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000487B0 File Offset: 0x000469B0
		public void Simulate(float time)
		{
			this.isSim = true;
			GameObject gameObject = GameObject.Find("EditorTrailRender");
			if (gameObject == null)
			{
				gameObject = new GameObject();
				gameObject.name = "EditorTrailRender";
			}
			this.SimulateWithEntity(time, gameObject);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x000487F4 File Offset: 0x000469F4
		public void SimulateWithEntity(float time, GameObject simObject)
		{
			this.isSim = true;
			this.SetupSimTrail(time, simObject);
			this.trailRenderer.Sim(time);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00048814 File Offset: 0x00046A14
		public void SetupSimTrail(float time, GameObject simObject)
		{
			if (this.trailRenderer == null)
			{
				this.trailRenderer = new TrailRenderer(1000, simObject);
				this.UpdateValues();
				this.trailRenderer.TrailTime = this.TrailTime;
				this.trailRenderer.SetupTrail(time);
			}
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00048860 File Offset: 0x00046A60
		public void ResetTrail()
		{
			if (this.trailRenderer != null)
			{
				this.trailRenderer.Reset();
				this.IsPlaying = false;
			}
		}

		// Token: 0x04000C2E RID: 3118
		public TrailRenderer trailRenderer;

		// Token: 0x04000C2F RID: 3119
		public TrailRenderer.TrailConfig trailConfig = new TrailRenderer.TrailConfig();

		// Token: 0x04000C30 RID: 3120
		public float TrailTime = 5f;

		// Token: 0x04000C31 RID: 3121
		public float SegmentLength = 0.2f;

		// Token: 0x04000C32 RID: 3122
		public MeshRendererManager.eTRAIL_LENGTH TrailLength;

		// Token: 0x04000C33 RID: 3123
		public bool AutoPlay;

		// Token: 0x04000C34 RID: 3124
		public TrailRenderer.eTIME_UNITS TimeUnits;

		// Token: 0x04000C35 RID: 3125
		public int TrailTimeInFrames = 3;

		// Token: 0x04000C36 RID: 3126
		public int FadeStartTimeInFrames = 1;

		// Token: 0x04000C37 RID: 3127
		public int FadeDurationInFrames = 1;

		// Token: 0x04000C38 RID: 3128
		private Vector3 _OriginalPos1;

		// Token: 0x04000C39 RID: 3129
		private Vector3 _OriginalPos2;

		// Token: 0x04000C3A RID: 3130
		public bool isSim;

		// Token: 0x04000C3B RID: 3131
		public bool IsPaused;

		// Token: 0x04000C3C RID: 3132
		public float PauseOffset;
	}
}
