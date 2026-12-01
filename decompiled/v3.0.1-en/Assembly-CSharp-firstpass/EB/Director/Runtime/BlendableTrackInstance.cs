using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C2 RID: 962
	public abstract class BlendableTrackInstance : TrackInstance
	{
		// Token: 0x060017B4 RID: 6068 RVA: 0x000644A4 File Offset: 0x000626A4
		public static float Blend(BlendMode mode, float t)
		{
			switch (mode)
			{
			case BlendMode.Cut:
				t = 0f;
				break;
			case BlendMode.EaseIn:
				t = EZAnimation.sinusOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOut:
				t = EZAnimation.sinusIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicIn:
				t = EZAnimation.cubicIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOut:
				t = EZAnimation.cubicOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOutIn:
				t = EZAnimation.sinusInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseInOut:
				t = EZAnimation.sinusOutIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicInOut:
				t = EZAnimation.cubicInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOutIn:
				t = EZAnimation.cubicOutIn(t, 0f, 1f, 1f);
				break;
			}
			return t;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000645D8 File Offset: 0x000627D8
		public override void Update(float frameTime)
		{
			int frameNumber = (int)frameTime;
			KeyFrame keyFrame = this.LowerEqual(frameNumber);
			KeyFrame keyFrame2 = this.Greater(frameNumber);
			if (keyFrame != null && keyFrame2 != null)
			{
				float num = Mathf.Clamp01((frameTime - (float)keyFrame.frame) / (float)(keyFrame2.frame - keyFrame.frame));
				num = BlendableTrackInstance.Blend(keyFrame.mode, num);
				this.Apply(num, keyFrame, keyFrame2);
			}
			else if (keyFrame != null)
			{
				this.Apply(0f, keyFrame, keyFrame);
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x00064650 File Offset: 0x00062850
		public KeyFrame LowerEqual(int frameNumber)
		{
			KeyFrame result = null;
			foreach (KeyFrame keyFrame in this._track.frames)
			{
				if (keyFrame.frame > frameNumber)
				{
					break;
				}
				result = keyFrame;
			}
			return result;
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000646D0 File Offset: 0x000628D0
		public KeyFrame Greater(int frameNumber)
		{
			foreach (KeyFrame keyFrame in this._track.frames)
			{
				if (keyFrame.frame > frameNumber)
				{
					return keyFrame;
				}
			}
			return null;
		}

		// Token: 0x060017B8 RID: 6072
		public abstract void Apply(float blend, KeyFrame from, KeyFrame to);
	}
}
