using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D3 RID: 723
[DialogueActionUsage(false)]
[Serializable]
public class DialogueActionAnimationSpeed : DialogueActionBase
{
	// Token: 0x06001832 RID: 6194 RVA: 0x000A8844 File Offset: 0x000A6A44
	public override string GetDescriptionText()
	{
		return string.Format("Change Animation Speed for {0} [{1}]", (!(this.character != null)) ? null : this.character.GetName(), this.characterConversationTag);
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x000A8880 File Offset: 0x000A6A80
	public override Color GetBackgroundColor()
	{
		return Color.white;
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x06001834 RID: 6196 RVA: 0x000A8888 File Offset: 0x000A6A88
	// (set) Token: 0x06001835 RID: 6197 RVA: 0x000A88E4 File Offset: 0x000A6AE4
	private AnimationController AnimControl
	{
		get
		{
			if (this._started && null == this._characterAnimationController)
			{
				GameObject gameObject = CharacterComponent.FindCharacter(this.character, this.characterConversationTag);
				if (null != gameObject)
				{
					this._characterAnimationController = gameObject.GetComponent<AnimationController>();
				}
			}
			return this._characterAnimationController;
		}
		set
		{
			this._characterAnimationController = value;
		}
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x000A88F0 File Offset: 0x000A6AF0
	public override void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
		if (charactersOut != null)
		{
			charactersOut.Add(this.character);
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x000A8908 File Offset: 0x000A6B08
	public override void Update()
	{
		if (!this._started)
		{
			return;
		}
		if (null != this.AnimControl && this.specifyPeriod)
		{
			float num = this.speedChangePeriodSeconds;
			if (this.speedChangePeriodSeconds > 0f)
			{
				num = Time.time - this._periodStartTime;
				if (this.specifyRampUpAndRampDownPeriods)
				{
					float num2 = this.speedChangePeriodSeconds - this.speedRampDownPeriod;
					float num3 = this.speedRampUpPeriod;
					if (num > num2)
					{
						float acceleration = CinematicSpeedBasedTiming.CalculateAccelerationFromTime(this.animationSpeed, 0f, this.speedRampDownPeriod);
						DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, CinematicSpeedBasedTiming.CalculateFinalSpeedFromAcceleration(this.animationSpeed, num - num2, acceleration));
					}
					else if (num > num3)
					{
						DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, this.animationSpeed);
					}
					else
					{
						float acceleration2 = CinematicSpeedBasedTiming.CalculateAccelerationFromTime(0f, this.animationSpeed, this.speedRampUpPeriod);
						DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, CinematicSpeedBasedTiming.CalculateFinalSpeedFromAcceleration(0f, num, acceleration2));
					}
				}
				else
				{
					float num4 = GameUtils.SmoothMovement.CalculateTopSpeed(this.speedChangeStyle);
					float num5 = GameUtils.SmoothMovement.CalculateSpeed(Mathf.Clamp01(num / this.speedChangePeriodSeconds), this.speedChangeStyle);
					DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, num5 / num4 * this.animationSpeed);
				}
			}
			if (num >= this.speedChangePeriodSeconds)
			{
				this.Stop();
			}
		}
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x000A8A68 File Offset: 0x000A6C68
	protected override void Execute()
	{
		this._started = true;
		if (null != this.AnimControl)
		{
			if (this.specifyPeriod)
			{
				this._periodStartTime = Time.time;
			}
			else
			{
				DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, this.animationSpeed);
			}
		}
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x000A8ABC File Offset: 0x000A6CBC
	protected override void Stop()
	{
		if (this._started)
		{
			this._started = false;
			if (null != this.AnimControl)
			{
				DialogueActionAnimationSpeed.SetPlaybackSpeed(this.AnimControl, 1f);
				this.AnimControl = null;
			}
		}
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x000A8B04 File Offset: 0x000A6D04
	private static void SetPlaybackSpeed(AnimationController animControl, float animationSpeedToSet)
	{
		animControl.SetPlaybackSpeed(Mathf.Max(0.001f, animationSpeedToSet));
	}

	// Token: 0x04001379 RID: 4985
	public CharacterModel character;

	// Token: 0x0400137A RID: 4986
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x0400137B RID: 4987
	public float animationSpeed = 1f;

	// Token: 0x0400137C RID: 4988
	public bool specifyPeriod;

	// Token: 0x0400137D RID: 4989
	public bool specifyRampUpAndRampDownPeriods;

	// Token: 0x0400137E RID: 4990
	public float speedRampUpPeriod;

	// Token: 0x0400137F RID: 4991
	public float speedRampDownPeriod;

	// Token: 0x04001380 RID: 4992
	public float speedChangePeriodSeconds = 1f;

	// Token: 0x04001381 RID: 4993
	public CameraLerp.LerpSmoothing speedChangeStyle = CameraLerp.LerpSmoothing.slowFastSlow;

	// Token: 0x04001382 RID: 4994
	private float _periodStartTime;

	// Token: 0x04001383 RID: 4995
	private bool _started;

	// Token: 0x04001384 RID: 4996
	private AnimationController _characterAnimationController;
}
