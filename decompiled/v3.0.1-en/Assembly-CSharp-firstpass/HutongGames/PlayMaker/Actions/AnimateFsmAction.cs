using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F0 RID: 1776
	[Tooltip("Animate base action - DON'T USE IT!")]
	public abstract class AnimateFsmAction : FsmStateAction
	{
		// Token: 0x06003237 RID: 12855 RVA: 0x000D67D4 File Offset: 0x000D49D4
		public override void Reset()
		{
			this.finishEvent = null;
			this.realTime = false;
			this.time = new FsmFloat
			{
				UseVariable = true
			};
			this.speed = new FsmFloat
			{
				UseVariable = true
			};
			this.delay = new FsmFloat
			{
				UseVariable = true
			};
			this.ignoreCurveOffset = new FsmBool
			{
				Value = true
			};
			this.resultFloats = new float[0];
			this.fromFloats = new float[0];
			this.toFloats = new float[0];
			this.endTimes = new float[0];
			this.keyOffsets = new float[0];
			this.curves = new AnimationCurve[0];
			this.finishAction = false;
			this.start = false;
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x000D6898 File Offset: 0x000D4A98
		public override void OnEnter()
		{
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
			this.deltaTime = 0f;
			this.currentTime = 0f;
			this.isRunning = false;
			this.finishAction = false;
			this.looping = false;
			this.delayTime = ((!this.delay.IsNone) ? (this.delayTime = this.delay.Value) : 0f);
			this.start = true;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x000D6928 File Offset: 0x000D4B28
		protected void Init()
		{
			this.endTimes = new float[this.curves.Length];
			this.keyOffsets = new float[this.curves.Length];
			this.largestEndTime = 0f;
			for (int i = 0; i < this.curves.Length; i++)
			{
				if (this.curves[i] != null && this.curves[i].keys.Length > 0)
				{
					this.keyOffsets[i] = ((this.curves[i].keys.Length <= 0) ? 0f : ((!this.time.IsNone) ? (this.time.Value / this.curves[i].keys[this.curves[i].length - 1].time * this.curves[i].keys[0].time) : this.curves[i].keys[0].time));
					this.currentTime = ((!this.ignoreCurveOffset.IsNone) ? ((!this.ignoreCurveOffset.Value) ? 0f : this.keyOffsets[i]) : 0f);
					if (!this.time.IsNone)
					{
						this.endTimes[i] = this.time.Value;
					}
					else
					{
						this.endTimes[i] = this.curves[i].keys[this.curves[i].length - 1].time;
					}
					if (this.largestEndTime < this.endTimes[i])
					{
						this.largestEndTime = this.endTimes[i];
					}
					if (!this.looping)
					{
						this.looping = ActionHelpers.IsLoopingWrapMode(this.curves[i].postWrapMode);
					}
				}
				else
				{
					this.endTimes[i] = -1f;
				}
			}
			for (int j = 0; j < this.curves.Length; j++)
			{
				if (this.largestEndTime > 0f && this.endTimes[j] == -1f)
				{
					this.endTimes[j] = this.largestEndTime;
				}
				else if (this.largestEndTime == 0f && this.endTimes[j] == -1f)
				{
					if (this.time.IsNone)
					{
						this.endTimes[j] = 1f;
					}
					else
					{
						this.endTimes[j] = this.time.Value;
					}
				}
			}
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000D6BD4 File Offset: 0x000D4DD4
		public override void OnUpdate()
		{
			if (!this.isRunning && this.start)
			{
				if (this.delayTime >= 0f)
				{
					if (this.realTime)
					{
						this.deltaTime = FsmTime.RealtimeSinceStartup - this.startTime - this.lastTime;
						this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
						this.delayTime -= this.deltaTime;
					}
					else
					{
						this.delayTime -= Time.deltaTime;
					}
				}
				else
				{
					this.isRunning = true;
					this.start = false;
				}
			}
			if (this.isRunning)
			{
				if (this.realTime)
				{
					this.deltaTime = FsmTime.RealtimeSinceStartup - this.startTime - this.lastTime;
					this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
					if (!this.speed.IsNone)
					{
						this.currentTime += this.deltaTime * this.speed.Value;
					}
					else
					{
						this.currentTime += this.deltaTime;
					}
				}
				else if (!this.speed.IsNone)
				{
					this.currentTime += Time.deltaTime * this.speed.Value;
				}
				else
				{
					this.currentTime += Time.deltaTime;
				}
				for (int i = 0; i < this.curves.Length; i++)
				{
					if (this.curves[i] != null && this.curves[i].keys.Length > 0)
					{
						if (this.calculations[i] != AnimateFsmAction.Calculation.None)
						{
							switch (this.calculations[i])
							{
							case AnimateFsmAction.Calculation.SetValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
								}
								else
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime);
								}
								break;
							case AnimateFsmAction.Calculation.AddToValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = this.fromFloats[i] + this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
								}
								else
								{
									this.resultFloats[i] = this.fromFloats[i] + this.curves[i].Evaluate(this.currentTime);
								}
								break;
							case AnimateFsmAction.Calculation.SubtractFromValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = this.fromFloats[i] - this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time);
								}
								else
								{
									this.resultFloats[i] = this.fromFloats[i] - this.curves[i].Evaluate(this.currentTime);
								}
								break;
							case AnimateFsmAction.Calculation.SubtractValueFromCurve:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) - this.fromFloats[i];
								}
								else
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime) - this.fromFloats[i];
								}
								break;
							case AnimateFsmAction.Calculation.MultiplyValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) * this.fromFloats[i];
								}
								else
								{
									this.resultFloats[i] = this.curves[i].Evaluate(this.currentTime) * this.fromFloats[i];
								}
								break;
							case AnimateFsmAction.Calculation.DivideValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = ((this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) == 0f) ? float.MaxValue : (this.fromFloats[i] / this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time)));
								}
								else
								{
									this.resultFloats[i] = ((this.curves[i].Evaluate(this.currentTime) == 0f) ? float.MaxValue : (this.fromFloats[i] / this.curves[i].Evaluate(this.currentTime)));
								}
								break;
							case AnimateFsmAction.Calculation.DivideCurveByValue:
								if (!this.time.IsNone)
								{
									this.resultFloats[i] = ((this.fromFloats[i] == 0f) ? float.MaxValue : (this.curves[i].Evaluate(this.currentTime / this.time.Value * this.curves[i].keys[this.curves[i].length - 1].time) / this.fromFloats[i]));
								}
								else
								{
									this.resultFloats[i] = ((this.fromFloats[i] == 0f) ? float.MaxValue : (this.curves[i].Evaluate(this.currentTime) / this.fromFloats[i]));
								}
								break;
							}
						}
						else
						{
							this.resultFloats[i] = this.fromFloats[i];
						}
					}
					else
					{
						this.resultFloats[i] = this.fromFloats[i];
					}
				}
				if (this.isRunning && !this.looping)
				{
					this.finishAction = true;
					for (int j = 0; j < this.endTimes.Length; j++)
					{
						if (this.currentTime < this.endTimes[j])
						{
							this.finishAction = false;
						}
					}
					this.isRunning = !this.finishAction;
				}
			}
		}

		// Token: 0x04001FF8 RID: 8184
		[Tooltip("Define time to use your curve scaled to be stretched or shrinked.")]
		public FsmFloat time;

		// Token: 0x04001FF9 RID: 8185
		[Tooltip("If you define speed, your animation will be speeded up or slowed down.")]
		public FsmFloat speed;

		// Token: 0x04001FFA RID: 8186
		[Tooltip("Delayed animimation start.")]
		public FsmFloat delay;

		// Token: 0x04001FFB RID: 8187
		[Tooltip("Animation curve start from any time. If IgnoreCurveOffset is true the animation starts right after the state become entered.")]
		public FsmBool ignoreCurveOffset;

		// Token: 0x04001FFC RID: 8188
		[Tooltip("Optionally send an Event when the animation finishes.")]
		public FsmEvent finishEvent;

		// Token: 0x04001FFD RID: 8189
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x04001FFE RID: 8190
		private float startTime;

		// Token: 0x04001FFF RID: 8191
		private float currentTime;

		// Token: 0x04002000 RID: 8192
		private float[] endTimes;

		// Token: 0x04002001 RID: 8193
		private float lastTime;

		// Token: 0x04002002 RID: 8194
		private float deltaTime;

		// Token: 0x04002003 RID: 8195
		private float delayTime;

		// Token: 0x04002004 RID: 8196
		private float[] keyOffsets;

		// Token: 0x04002005 RID: 8197
		protected AnimationCurve[] curves;

		// Token: 0x04002006 RID: 8198
		protected AnimateFsmAction.Calculation[] calculations;

		// Token: 0x04002007 RID: 8199
		protected float[] resultFloats;

		// Token: 0x04002008 RID: 8200
		protected float[] fromFloats;

		// Token: 0x04002009 RID: 8201
		protected float[] toFloats;

		// Token: 0x0400200A RID: 8202
		protected bool finishAction;

		// Token: 0x0400200B RID: 8203
		protected bool isRunning;

		// Token: 0x0400200C RID: 8204
		protected bool looping;

		// Token: 0x0400200D RID: 8205
		private bool start;

		// Token: 0x0400200E RID: 8206
		private float largestEndTime;

		// Token: 0x020006F1 RID: 1777
		public enum Calculation
		{
			// Token: 0x04002010 RID: 8208
			None,
			// Token: 0x04002011 RID: 8209
			SetValue,
			// Token: 0x04002012 RID: 8210
			AddToValue,
			// Token: 0x04002013 RID: 8211
			SubtractFromValue,
			// Token: 0x04002014 RID: 8212
			SubtractValueFromCurve,
			// Token: 0x04002015 RID: 8213
			MultiplyValue,
			// Token: 0x04002016 RID: 8214
			DivideValue,
			// Token: 0x04002017 RID: 8215
			DivideCurveByValue
		}
	}
}
