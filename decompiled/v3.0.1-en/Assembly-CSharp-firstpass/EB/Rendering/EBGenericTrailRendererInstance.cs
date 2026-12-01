using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000662 RID: 1634
	public class EBGenericTrailRendererInstance : EBGenericPoolType
	{
		// Token: 0x06002D75 RID: 11637 RVA: 0x000BD2D0 File Offset: 0x000BB4D0
		public override void Play()
		{
			this.Play(Time.time);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000BD2E0 File Offset: 0x000BB4E0
		public void Play(float time)
		{
			if (this.IsPlaying)
			{
				return;
			}
			this.Point1.transform.localPosition = this._OriginalPos1;
			this.Point2.transform.localPosition = this._OriginalPos2;
			this.trailRenderer = EBTrailRendererManager.Instance.GetTrailRenderer(this.Length);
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

		// Token: 0x06002D77 RID: 11639 RVA: 0x000BD390 File Offset: 0x000BB590
		public override void Stop()
		{
			if (this.trailRenderer != null)
			{
				this.PauseOffset = 0f;
				this.trailRenderer.Reset();
				if (Application.isPlaying)
				{
					EBTrailRendererManager.Instance.ReturnTrailRenderer(this.trailRenderer);
				}
				this.trailRenderer = null;
			}
			this.IsPlaying = false;
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000BD3EC File Offset: 0x000BB5EC
		private void Awake()
		{
			this._OriginalPos1 = this.Point1.transform.localPosition;
			this._OriginalPos2 = this.Point2.transform.localPosition;
			if (this.AutoPlay)
			{
				this.IsPlaying = false;
				this.Play(Time.time);
			}
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000BD444 File Offset: 0x000BB644
		public void Pause(bool pause)
		{
			this.Paused = pause;
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000BD450 File Offset: 0x000BB650
		private void LateUpdate()
		{
			if (this.Paused)
			{
				this.PauseOffset += Time.deltaTime;
				return;
			}
			if (this.Simulating)
			{
				return;
			}
			if (this.trailRenderer != null)
			{
				this.UpdateTrailRenderer();
			}
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000BD490 File Offset: 0x000BB690
		public virtual void UpdateTrailRenderer()
		{
			if (!this.trailRenderer.Update(this.PauseOffset))
			{
				this.Stop();
			}
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000BD4B0 File Offset: 0x000BB6B0
		private void OnDestroy()
		{
			if (this.trailRenderer != null)
			{
				this.Stop();
			}
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000BD4C4 File Offset: 0x000BB6C4
		public void UpdateValues()
		{
			this.trailRenderer._Type = this.Type;
			this.trailRenderer.DistanceThreshold = this.DistanceThreshold;
			this.trailRenderer.CurveTension = this.CurveTension;
			this.trailRenderer.TextureRepeat = this.TextureRepeat;
			this.trailRenderer.FadeStartTime = this.FadeStartTime;
			this.trailRenderer.FadeDuration = this.FadeDuration;
			this.trailRenderer.TextureMetersSecond = this.TextureMetersSecond;
			this.trailRenderer.TextureYSplit = this.TextureYSplit;
			this.trailRenderer.WidthCurve = this.WidthCurve;
			this.trailRenderer.SpanOverTrail = this.SpanOverTrail;
			this.trailRenderer.AddColor = this.AddColor;
			this.trailRenderer.LifeGradient = this.LifeGradient;
			this.trailRenderer.ColorGradient = this.ColorGradient;
			this.trailRenderer.Mat = this.Mat;
			this.trailRenderer.Point1 = this.Point1;
			this.trailRenderer.Point2 = this.Point2;
			this.trailRenderer.Offset1 = this._Offset1;
			this.trailRenderer.Offset2 = this._Offset2;
			this.trailRenderer.UseLocalOffsets = this._UseLocalOffsets;
			this.trailRenderer.IgnoreZ = this.IgnoreZ;
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000BD628 File Offset: 0x000BB828
		public void ConvertFramesToSeconds(float fps = 30f)
		{
			this.TrailTime = (float)this.TrailTimeInFrames / fps;
			this.FadeStartTime = (float)this.FadeStartTimeInFrames / fps;
			this.FadeDuration = (float)this.FadeDurationInFrames / fps;
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000BD658 File Offset: 0x000BB858
		public void ConvertSecondsToFrames(float fps = 30f)
		{
			this.TrailTimeInFrames = Mathf.FloorToInt(this.TrailTime * fps);
			this.FadeStartTimeInFrames = Mathf.FloorToInt(this.FadeStartTime * fps);
			this.FadeDurationInFrames = Mathf.FloorToInt(this.FadeDuration * fps);
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000BD694 File Offset: 0x000BB894
		public void UpdatePointsAndEnable(GameObject p1, GameObject p2)
		{
			this.trailRenderer.Point1 = p1;
			this.trailRenderer.Point2 = p2;
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000BD6B0 File Offset: 0x000BB8B0
		public void OffsetPoints(Vector3 p1, Vector3 p2, bool useLocalOffsets)
		{
			this._Offset1 = p1;
			this._Offset2 = p2;
			this._UseLocalOffsets = useLocalOffsets;
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000BD6C8 File Offset: 0x000BB8C8
		public bool IsActive()
		{
			return this.IsPlaying && this.trailRenderer.IsAlive();
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x000BD6E4 File Offset: 0x000BB8E4
		public void Simulate(float time)
		{
			this.Simulating = true;
			GameObject gameObject = GameObject.Find("EditorTrailRender");
			if (gameObject == null)
			{
				gameObject = new GameObject();
				gameObject.name = "EditorTrailRender";
			}
			this.SimulateWithEntity(time, gameObject);
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000BD728 File Offset: 0x000BB928
		public void SimulateWithEntity(float time, GameObject simObject)
		{
			this.Simulating = true;
			this.SetupSimTrail(time, simObject);
			this.trailRenderer.Sim(time);
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000BD748 File Offset: 0x000BB948
		public void SetupSimTrail(float time, GameObject simObject)
		{
			if (this.trailRenderer == null)
			{
				this.trailRenderer = new EBTrailRenderer(1000, simObject);
				this.UpdateValues();
				this.trailRenderer.TrailTime = this.TrailTime;
				this.trailRenderer.SetupTrail(time);
			}
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000BD794 File Offset: 0x000BB994
		public void ResetTrail()
		{
			if (this.trailRenderer != null)
			{
				this.trailRenderer.Reset();
				this.IsPlaying = false;
			}
		}

		// Token: 0x04001CB2 RID: 7346
		public EBTrailRenderer trailRenderer;

		// Token: 0x04001CB3 RID: 7347
		public float DistanceThreshold = 0.05f;

		// Token: 0x04001CB4 RID: 7348
		public float TrailTime = 5f;

		// Token: 0x04001CB5 RID: 7349
		public float SegmentLength = 0.2f;

		// Token: 0x04001CB6 RID: 7350
		public float CurveTension = 0.75f;

		// Token: 0x04001CB7 RID: 7351
		public float FadeStartTime = 1f;

		// Token: 0x04001CB8 RID: 7352
		public float FadeDuration = 0.5f;

		// Token: 0x04001CB9 RID: 7353
		public float FadeTimeMultipler;

		// Token: 0x04001CBA RID: 7354
		public float TextureRepeat = 1f;

		// Token: 0x04001CBB RID: 7355
		public float TextureMetersSecond;

		// Token: 0x04001CBC RID: 7356
		public int TextureYSplit;

		// Token: 0x04001CBD RID: 7357
		public GameObject Point1;

		// Token: 0x04001CBE RID: 7358
		public GameObject Point2;

		// Token: 0x04001CBF RID: 7359
		public AnimationCurve WidthCurve = new AnimationCurve();

		// Token: 0x04001CC0 RID: 7360
		public bool IgnoreZ;

		// Token: 0x04001CC1 RID: 7361
		public Gradient ColorGradient;

		// Token: 0x04001CC2 RID: 7362
		public bool SpanOverTrail;

		// Token: 0x04001CC3 RID: 7363
		public bool AddColor;

		// Token: 0x04001CC4 RID: 7364
		public Gradient LifeGradient;

		// Token: 0x04001CC5 RID: 7365
		public Material Mat;

		// Token: 0x04001CC6 RID: 7366
		public EBTrailRenderer.eTYPE Type;

		// Token: 0x04001CC7 RID: 7367
		public EBTrailRendererManager.eTRAIL_LENGTH Length;

		// Token: 0x04001CC8 RID: 7368
		public bool AutoPlay;

		// Token: 0x04001CC9 RID: 7369
		public EBTrailRenderer.eTIME_UNITS TimeUnits;

		// Token: 0x04001CCA RID: 7370
		public int TrailTimeInFrames = 3;

		// Token: 0x04001CCB RID: 7371
		public int FadeStartTimeInFrames = 1;

		// Token: 0x04001CCC RID: 7372
		public int FadeDurationInFrames = 1;

		// Token: 0x04001CCD RID: 7373
		public bool Simulating;

		// Token: 0x04001CCE RID: 7374
		public bool Paused;

		// Token: 0x04001CCF RID: 7375
		public float PauseOffset;

		// Token: 0x04001CD0 RID: 7376
		private Vector3 _Offset1;

		// Token: 0x04001CD1 RID: 7377
		private Vector3 _Offset2;

		// Token: 0x04001CD2 RID: 7378
		private bool _UseLocalOffsets;

		// Token: 0x04001CD3 RID: 7379
		private Vector3 _OriginalPos1;

		// Token: 0x04001CD4 RID: 7380
		private Vector3 _OriginalPos2;
	}
}
