using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FC RID: 1788
	[Tooltip("Ease base action - don't use!")]
	public abstract class EaseFsmAction : FsmStateAction
	{
		// Token: 0x06003267 RID: 12903 RVA: 0x000D9890 File Offset: 0x000D7A90
		public override void Reset()
		{
			this.easeType = EaseFsmAction.EaseType.linear;
			this.time = new FsmFloat
			{
				Value = 1f
			};
			this.delay = new FsmFloat
			{
				UseVariable = true
			};
			this.speed = new FsmFloat
			{
				UseVariable = true
			};
			this.reverse = new FsmBool
			{
				Value = false
			};
			this.realTime = false;
			this.finishEvent = null;
			this.ease = null;
			this.runningTime = 0f;
			this.lastTime = 0f;
			this.percentage = 0f;
			this.fromFloats = new float[0];
			this.toFloats = new float[0];
			this.resultFloats = new float[0];
			this.finishAction = false;
			this.start = false;
			this.finished = false;
			this.isRunning = false;
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x000D9970 File Offset: 0x000D7B70
		public override void OnEnter()
		{
			this.finished = false;
			this.isRunning = false;
			this.SetEasingFunction();
			this.runningTime = 0f;
			this.percentage = ((!this.reverse.IsNone) ? ((!this.reverse.Value) ? 0f : 1f) : 0f);
			this.finishAction = false;
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
			this.delayTime = ((!this.delay.IsNone) ? (this.delayTime = this.delay.Value) : 0f);
			this.start = true;
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x000D9A3C File Offset: 0x000D7C3C
		public override void OnExit()
		{
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x000D9A40 File Offset: 0x000D7C40
		public override void OnUpdate()
		{
			if (this.start && !this.isRunning)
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
					this.startTime = FsmTime.RealtimeSinceStartup;
					this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
				}
			}
			if (this.isRunning && !this.finished)
			{
				if (this.reverse.IsNone || !this.reverse.Value)
				{
					this.UpdatePercentage();
					if (this.percentage < 1f)
					{
						for (int i = 0; i < this.fromFloats.Length; i++)
						{
							this.resultFloats[i] = this.ease(this.fromFloats[i], this.toFloats[i], this.percentage);
						}
					}
					else
					{
						this.finishAction = true;
						this.finished = true;
						this.isRunning = false;
					}
				}
				else
				{
					this.UpdatePercentage();
					if (this.percentage > 0f)
					{
						for (int j = 0; j < this.fromFloats.Length; j++)
						{
							this.resultFloats[j] = this.ease(this.fromFloats[j], this.toFloats[j], this.percentage);
						}
					}
					else
					{
						this.finishAction = true;
						this.finished = true;
						this.isRunning = false;
					}
				}
			}
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x000D9C28 File Offset: 0x000D7E28
		protected void UpdatePercentage()
		{
			if (this.realTime)
			{
				this.deltaTime = FsmTime.RealtimeSinceStartup - this.startTime - this.lastTime;
				this.lastTime = FsmTime.RealtimeSinceStartup - this.startTime;
				if (!this.speed.IsNone)
				{
					this.runningTime += this.deltaTime * this.speed.Value;
				}
				else
				{
					this.runningTime += this.deltaTime;
				}
			}
			else if (!this.speed.IsNone)
			{
				this.runningTime += Time.deltaTime * this.speed.Value;
			}
			else
			{
				this.runningTime += Time.deltaTime;
			}
			if (!this.reverse.IsNone && this.reverse.Value)
			{
				this.percentage = 1f - this.runningTime / this.time.Value;
			}
			else
			{
				this.percentage = this.runningTime / this.time.Value;
			}
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x000D9D60 File Offset: 0x000D7F60
		protected void SetEasingFunction()
		{
			switch (this.easeType)
			{
			case EaseFsmAction.EaseType.easeInQuad:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInQuad);
				break;
			case EaseFsmAction.EaseType.easeOutQuad:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutQuad);
				break;
			case EaseFsmAction.EaseType.easeInOutQuad:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutQuad);
				break;
			case EaseFsmAction.EaseType.easeInCubic:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInCubic);
				break;
			case EaseFsmAction.EaseType.easeOutCubic:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutCubic);
				break;
			case EaseFsmAction.EaseType.easeInOutCubic:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutCubic);
				break;
			case EaseFsmAction.EaseType.easeInQuart:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInQuart);
				break;
			case EaseFsmAction.EaseType.easeOutQuart:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutQuart);
				break;
			case EaseFsmAction.EaseType.easeInOutQuart:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutQuart);
				break;
			case EaseFsmAction.EaseType.easeInQuint:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInQuint);
				break;
			case EaseFsmAction.EaseType.easeOutQuint:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutQuint);
				break;
			case EaseFsmAction.EaseType.easeInOutQuint:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutQuint);
				break;
			case EaseFsmAction.EaseType.easeInSine:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInSine);
				break;
			case EaseFsmAction.EaseType.easeOutSine:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutSine);
				break;
			case EaseFsmAction.EaseType.easeInOutSine:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutSine);
				break;
			case EaseFsmAction.EaseType.easeInExpo:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInExpo);
				break;
			case EaseFsmAction.EaseType.easeOutExpo:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutExpo);
				break;
			case EaseFsmAction.EaseType.easeInOutExpo:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutExpo);
				break;
			case EaseFsmAction.EaseType.easeInCirc:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInCirc);
				break;
			case EaseFsmAction.EaseType.easeOutCirc:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutCirc);
				break;
			case EaseFsmAction.EaseType.easeInOutCirc:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutCirc);
				break;
			case EaseFsmAction.EaseType.linear:
				this.ease = new EaseFsmAction.EasingFunction(this.linear);
				break;
			case EaseFsmAction.EaseType.spring:
				this.ease = new EaseFsmAction.EasingFunction(this.spring);
				break;
			case EaseFsmAction.EaseType.bounce:
				this.ease = new EaseFsmAction.EasingFunction(this.bounce);
				break;
			case EaseFsmAction.EaseType.easeInBack:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInBack);
				break;
			case EaseFsmAction.EaseType.easeOutBack:
				this.ease = new EaseFsmAction.EasingFunction(this.easeOutBack);
				break;
			case EaseFsmAction.EaseType.easeInOutBack:
				this.ease = new EaseFsmAction.EasingFunction(this.easeInOutBack);
				break;
			case EaseFsmAction.EaseType.elastic:
				this.ease = new EaseFsmAction.EasingFunction(this.elastic);
				break;
			}
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x000DA074 File Offset: 0x000D8274
		protected float linear(float start, float end, float value)
		{
			return Mathf.Lerp(start, end, value);
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x000DA080 File Offset: 0x000D8280
		protected float clerp(float start, float end, float value)
		{
			float num = 0f;
			float num2 = 360f;
			float num3 = Mathf.Abs((num2 - num) / 2f);
			float result;
			if (end - start < -num3)
			{
				float num4 = (num2 - start + end) * value;
				result = start + num4;
			}
			else if (end - start > num3)
			{
				float num4 = -(num2 - end + start) * value;
				result = start + num4;
			}
			else
			{
				result = start + (end - start) * value;
			}
			return result;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x000DA0F8 File Offset: 0x000D82F8
		protected float spring(float start, float end, float value)
		{
			value = Mathf.Clamp01(value);
			value = (Mathf.Sin(value * 3.1415927f * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
			return start + (end - start) * value;
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x000DA15C File Offset: 0x000D835C
		protected float easeInQuad(float start, float end, float value)
		{
			end -= start;
			return end * value * value + start;
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x000DA16C File Offset: 0x000D836C
		protected float easeOutQuad(float start, float end, float value)
		{
			end -= start;
			return -end * value * (value - 2f) + start;
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x000DA184 File Offset: 0x000D8384
		protected float easeInOutQuad(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end / 2f * value * value + start;
			}
			value -= 1f;
			return -end / 2f * (value * (value - 2f) - 1f) + start;
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x000DA1DC File Offset: 0x000D83DC
		protected float easeInCubic(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value + start;
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x000DA1EC File Offset: 0x000D83EC
		protected float easeOutCubic(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value + 1f) + start;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x000DA20C File Offset: 0x000D840C
		protected float easeInOutCubic(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end / 2f * value * value * value + start;
			}
			value -= 2f;
			return end / 2f * (value * value * value + 2f) + start;
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000DA260 File Offset: 0x000D8460
		protected float easeInQuart(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value + start;
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000DA274 File Offset: 0x000D8474
		protected float easeOutQuart(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return -end * (value * value * value * value - 1f) + start;
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000DA2A4 File Offset: 0x000D84A4
		protected float easeInOutQuart(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end / 2f * value * value * value * value + start;
			}
			value -= 2f;
			return -end / 2f * (value * value * value * value - 2f) + start;
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x000DA300 File Offset: 0x000D8500
		protected float easeInQuint(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value * value + start;
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x000DA314 File Offset: 0x000D8514
		protected float easeOutQuint(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value * value * value + 1f) + start;
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x000DA338 File Offset: 0x000D8538
		protected float easeInOutQuint(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end / 2f * value * value * value * value * value + start;
			}
			value -= 2f;
			return end / 2f * (value * value * value * value * value + 2f) + start;
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x000DA394 File Offset: 0x000D8594
		protected float easeInSine(float start, float end, float value)
		{
			end -= start;
			return -end * Mathf.Cos(value / 1f * 1.5707964f) + end + start;
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000DA3B4 File Offset: 0x000D85B4
		protected float easeOutSine(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Sin(value / 1f * 1.5707964f) + start;
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x000DA3D4 File Offset: 0x000D85D4
		protected float easeInOutSine(float start, float end, float value)
		{
			end -= start;
			return -end / 2f * (Mathf.Cos(3.1415927f * value / 1f) - 1f) + start;
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x000DA40C File Offset: 0x000D860C
		protected float easeInExpo(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Pow(2f, 10f * (value / 1f - 1f)) + start;
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000DA440 File Offset: 0x000D8640
		protected float easeOutExpo(float start, float end, float value)
		{
			end -= start;
			return end * (-Mathf.Pow(2f, -10f * value / 1f) + 1f) + start;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x000DA46C File Offset: 0x000D866C
		protected float easeInOutExpo(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end / 2f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
			}
			value -= 1f;
			return end / 2f * (-Mathf.Pow(2f, -10f * value) + 2f) + start;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000DA4E0 File Offset: 0x000D86E0
		protected float easeInCirc(float start, float end, float value)
		{
			end -= start;
			return -end * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x000DA500 File Offset: 0x000D8700
		protected float easeOutCirc(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * Mathf.Sqrt(1f - value * value) + start;
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000DA530 File Offset: 0x000D8730
		protected float easeInOutCirc(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return -end / 2f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
			}
			value -= 2f;
			return end / 2f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x000DA5A0 File Offset: 0x000D87A0
		protected float bounce(float start, float end, float value)
		{
			value /= 1f;
			end -= start;
			if (value < 0.36363637f)
			{
				return end * (7.5625f * value * value) + start;
			}
			if (value < 0.72727275f)
			{
				value -= 0.54545456f;
				return end * (7.5625f * value * value + 0.75f) + start;
			}
			if ((double)value < 0.9090909090909091)
			{
				value -= 0.8181818f;
				return end * (7.5625f * value * value + 0.9375f) + start;
			}
			value -= 0.95454544f;
			return end * (7.5625f * value * value + 0.984375f) + start;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x000DA648 File Offset: 0x000D8848
		protected float easeInBack(float start, float end, float value)
		{
			end -= start;
			value /= 1f;
			float num = 1.70158f;
			return end * value * value * ((num + 1f) * value - num) + start;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000DA67C File Offset: 0x000D887C
		protected float easeOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value = value / 1f - 1f;
			return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000DA6BC File Offset: 0x000D88BC
		protected float easeInOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value /= 0.5f;
			if (value < 1f)
			{
				num *= 1.525f;
				return end / 2f * (value * value * ((num + 1f) * value - num)) + start;
			}
			value -= 2f;
			num *= 1.525f;
			return end / 2f * (value * value * ((num + 1f) * value + num) + 2f) + start;
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000DA73C File Offset: 0x000D893C
		protected float punch(float amplitude, float value)
		{
			if (value == 0f)
			{
				return 0f;
			}
			if (value == 1f)
			{
				return 0f;
			}
			float num = 0.3f;
			float num2 = num / 6.2831855f * Mathf.Asin(0f);
			return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num2) * 6.2831855f / num);
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x000DA7B4 File Offset: 0x000D89B4
		protected float elastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num) == 1f)
			{
				return start + end;
			}
			float num4;
			if (num3 == 0f || num3 < Mathf.Abs(end))
			{
				num3 = end;
				num4 = num2 / 4f;
			}
			else
			{
				num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
			}
			return num3 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) + end + start;
		}

		// Token: 0x0400207F RID: 8319
		[RequiredField]
		public FsmFloat time;

		// Token: 0x04002080 RID: 8320
		public FsmFloat speed;

		// Token: 0x04002081 RID: 8321
		public FsmFloat delay;

		// Token: 0x04002082 RID: 8322
		public EaseFsmAction.EaseType easeType = EaseFsmAction.EaseType.linear;

		// Token: 0x04002083 RID: 8323
		public FsmBool reverse;

		// Token: 0x04002084 RID: 8324
		[Tooltip("Optionally send an Event when the animation finishes.")]
		public FsmEvent finishEvent;

		// Token: 0x04002085 RID: 8325
		[Tooltip("Ignore TimeScale. Useful if the game is paused.")]
		public bool realTime;

		// Token: 0x04002086 RID: 8326
		protected EaseFsmAction.EasingFunction ease;

		// Token: 0x04002087 RID: 8327
		protected float runningTime;

		// Token: 0x04002088 RID: 8328
		protected float lastTime;

		// Token: 0x04002089 RID: 8329
		protected float startTime;

		// Token: 0x0400208A RID: 8330
		protected float deltaTime;

		// Token: 0x0400208B RID: 8331
		protected float delayTime;

		// Token: 0x0400208C RID: 8332
		protected float percentage;

		// Token: 0x0400208D RID: 8333
		protected float[] fromFloats = new float[0];

		// Token: 0x0400208E RID: 8334
		protected float[] toFloats = new float[0];

		// Token: 0x0400208F RID: 8335
		protected float[] resultFloats = new float[0];

		// Token: 0x04002090 RID: 8336
		protected bool finishAction;

		// Token: 0x04002091 RID: 8337
		protected bool start;

		// Token: 0x04002092 RID: 8338
		protected bool finished;

		// Token: 0x04002093 RID: 8339
		protected bool isRunning;

		// Token: 0x020006FD RID: 1789
		public enum EaseType
		{
			// Token: 0x04002095 RID: 8341
			easeInQuad,
			// Token: 0x04002096 RID: 8342
			easeOutQuad,
			// Token: 0x04002097 RID: 8343
			easeInOutQuad,
			// Token: 0x04002098 RID: 8344
			easeInCubic,
			// Token: 0x04002099 RID: 8345
			easeOutCubic,
			// Token: 0x0400209A RID: 8346
			easeInOutCubic,
			// Token: 0x0400209B RID: 8347
			easeInQuart,
			// Token: 0x0400209C RID: 8348
			easeOutQuart,
			// Token: 0x0400209D RID: 8349
			easeInOutQuart,
			// Token: 0x0400209E RID: 8350
			easeInQuint,
			// Token: 0x0400209F RID: 8351
			easeOutQuint,
			// Token: 0x040020A0 RID: 8352
			easeInOutQuint,
			// Token: 0x040020A1 RID: 8353
			easeInSine,
			// Token: 0x040020A2 RID: 8354
			easeOutSine,
			// Token: 0x040020A3 RID: 8355
			easeInOutSine,
			// Token: 0x040020A4 RID: 8356
			easeInExpo,
			// Token: 0x040020A5 RID: 8357
			easeOutExpo,
			// Token: 0x040020A6 RID: 8358
			easeInOutExpo,
			// Token: 0x040020A7 RID: 8359
			easeInCirc,
			// Token: 0x040020A8 RID: 8360
			easeOutCirc,
			// Token: 0x040020A9 RID: 8361
			easeInOutCirc,
			// Token: 0x040020AA RID: 8362
			linear,
			// Token: 0x040020AB RID: 8363
			spring,
			// Token: 0x040020AC RID: 8364
			bounce,
			// Token: 0x040020AD RID: 8365
			easeInBack,
			// Token: 0x040020AE RID: 8366
			easeOutBack,
			// Token: 0x040020AF RID: 8367
			easeInOutBack,
			// Token: 0x040020B0 RID: 8368
			elastic,
			// Token: 0x040020B1 RID: 8369
			punch
		}

		// Token: 0x02000948 RID: 2376
		// (Invoke) Token: 0x06003CF1 RID: 15601
		protected delegate float EasingFunction(float start, float end, float value);
	}
}
