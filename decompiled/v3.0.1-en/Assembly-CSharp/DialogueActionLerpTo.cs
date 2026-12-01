using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002DF RID: 735
[DialogueActionUsage(true)]
[System.Serializable]
public class DialogueActionLerpTo : DialogueActionBase
{
	// Token: 0x0600187A RID: 6266 RVA: 0x000A9504 File Offset: 0x000A7704
	public override string GetDescriptionText()
	{
		return string.Format("Lerp {0} [{1}]: to {2}", (!(this.characterToLerp != null)) ? null : this.characterToLerp.GetName(), this.characterToLerpConversationTag, this.vectorLocationToLerpTo);
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x000A9554 File Offset: 0x000A7754
	public override Color GetBackgroundColor()
	{
		return DialogueActionLerpTo._actionLerp;
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x000A955C File Offset: 0x000A775C
	public static void OnStopDialogue()
	{
		if (DialogueActionLerpTo._updater != null)
		{
			DialogueActionLerpTo._updater.isDialogueActive = false;
			for (int i = 0; i < DialogueActionLerpTo._updater.currentlyLerping.Count; i++)
			{
				DialogueActionLerpTo._updater.currentlyLerping[i].ClearCachedSceneVariables();
			}
			DialogueActionLerpTo._updater.currentlyLerping.Clear();
		}
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x000A95C4 File Offset: 0x000A77C4
	public float GetLerpTime()
	{
		if (this.setSpeed)
		{
			return this._speedBasedTimeToLerp;
		}
		return this.timeToLerp;
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x000A95E0 File Offset: 0x000A77E0
	protected override void Execute()
	{
		if (!this.TryStartLerp())
		{
			this.ClearCachedSceneVariables();
			return;
		}
		if (DialogueActionLerpTo._updater == null)
		{
			DialogueActionLerpTo._updater = new DialogueActionLerpTo.UpdateLerps();
		}
		DialogueActionLerpTo._updater.isDialogueActive = true;
		DialogueActionLerpTo._updater.currentlyLerping.Add(this);
		if (!DialogueActionLerpTo._updater.isCoroutineRunning)
		{
			Coroutines.Run(DialogueActionLerpTo._updater.Update());
		}
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x000A9650 File Offset: 0x000A7850
	private bool TryStartLerp()
	{
		if (!this.CacheTarget())
		{
			return false;
		}
		GameObject gameObject = CharacterComponent.FindCharacter(this.characterToLerp, this.characterToLerpConversationTag);
		this._tryOnce = false;
		this._rvoControllerToLerp = ((!(null != gameObject)) ? null : gameObject.GetComponent<RVOController>());
		if (null == this._rvoControllerToLerp)
		{
			string str = (!(null != this.characterToLerp)) ? "(NULL)" : this.characterToLerp.name;
			DebugSystem.LogError("DialogueActionLerpTo.TryStartLerp() : " + str + " CharacterModel is not found");
			return false;
		}
		this._startingPosition = this._rvoControllerToLerp.transform.position;
		this._startTime = UnityEngine.Time.time;
		this.CacheSpeedBasedMovementData();
		return !this.IsFinished();
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x000A9720 File Offset: 0x000A7920
	private bool IsFinished()
	{
		if (null == this._rvoControllerToLerp || null == this._rvoControllerToLerp.transform)
		{
			this._tryOnce = true;
			return true;
		}
		float distSqXZ = GameUtils.GetDistSqXZ(this._rvoControllerToLerp.transform.position, this.CurrentTargetPosition());
		bool flag = distSqXZ < 0.0001f;
		return UnityEngine.Time.time - this._startTime > Mathf.Max(0f, this.GetLerpTime()) || flag;
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x000A97AC File Offset: 0x000A79AC
	private void DoLerp()
	{
		if (!this._tryOnce)
		{
			this._tryOnce = true;
		}
		Vector3 pos = Vector3.zero;
		if (this.GetLerpTime() > 0f)
		{
			float num = UnityEngine.Time.time - this._startTime;
			if (this.setSpeed)
			{
				float num2 = this.speedRampUpPeriod + this._constantSpeedTime;
				float num3 = this.speedRampUpPeriod;
				float num4;
				if (num > num2)
				{
					num4 = this._rampUpDistance + this._constantSpeedDistance + CinematicSpeedBasedTiming.CalculateDistanceTravelledFromAcceleration(this.speed, num - num2, this._rampDownAcceleration);
				}
				else if (num > num3)
				{
					num4 = this._rampUpDistance + (num - num3) * this.speed;
				}
				else
				{
					num4 = CinematicSpeedBasedTiming.CalculateDistanceTravelledFromAcceleration(0f, num, this._rampUpAcceleration);
				}
				pos = Vector3.Lerp(this._startingPosition, this.CurrentTargetPosition(), num4 / this._totalDistance);
			}
			else
			{
				num = Mathf.Clamp01(num / this.GetLerpTime());
				float t = Cinematic.Smooth(num, this.lerpStyle);
				pos = Vector3.Lerp(this._startingPosition, this.CurrentTargetPosition(), t);
			}
		}
		else
		{
			pos = this.CurrentTargetPosition();
		}
		this._rvoControllerToLerp.transform.position = this._rvoControllerToLerp.PlacePositionOnTheGround(pos);
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x000A98E8 File Offset: 0x000A7AE8
	private void Complete()
	{
		if (this.forceToTargetPositionOnCompletion && this._rvoControllerToLerp != null && this._rvoControllerToLerp.transform != null)
		{
			this._rvoControllerToLerp.transform.position = this.CurrentTargetPosition();
		}
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x000A9940 File Offset: 0x000A7B40
	private void CacheSpeedBasedMovementData()
	{
		if (this.setSpeed)
		{
			this._rampUpDistance = CinematicSpeedBasedTiming.CalculateDistanceTravelledFromFinalSpeed(0f, this.speedRampUpPeriod, this.speed);
			this._rampDownDistance = CinematicSpeedBasedTiming.CalculateDistanceTravelledFromFinalSpeed(this.speed, this.speedRampDownPeriod, 0f);
			this._totalDistance = (this._originalTargetPosition - this._startingPosition).magnitude;
			this._constantSpeedDistance = this._totalDistance - (this._rampUpDistance + this._rampDownDistance);
			this._constantSpeedTime = this._constantSpeedDistance / this.speed;
			this._speedBasedTimeToLerp = this.speedRampUpPeriod + this._constantSpeedTime + this.speedRampDownPeriod;
			this._rampUpAcceleration = CinematicSpeedBasedTiming.CalculateAccelerationFromDistance(0f, this.speed, this._rampUpDistance);
			this._rampDownAcceleration = CinematicSpeedBasedTiming.CalculateAccelerationFromDistance(this.speed, 0f, this._rampDownDistance);
		}
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x000A9A30 File Offset: 0x000A7C30
	private bool CacheTarget()
	{
		DialogueActionLerpTo.eLerpToLocationType eLerpToLocationType = this.lerpToLocationType;
		if (eLerpToLocationType != DialogueActionLerpTo.eLerpToLocationType.GameObjectLocation)
		{
			if (eLerpToLocationType == DialogueActionLerpTo.eLerpToLocationType.VectorLocation)
			{
				this._originalTargetPosition = this.vectorLocationToLerpTo;
			}
		}
		else
		{
			ConversationLocation conversationLocation = ConversationLocation.FindConversationLocation(this.conversationLocationToLerpTo);
			if (null == conversationLocation)
			{
				DebugSystem.LogError("DialogueActionLerpTo.TryStartLerp() : " + this.conversationLocationToLerpTo + " not found");
				return false;
			}
			this._cachedConversationLocationToLerpTo = conversationLocation.gameObject;
			this._originalTargetPosition = this._cachedConversationLocationToLerpTo.transform.position;
		}
		return true;
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x000A9AC8 File Offset: 0x000A7CC8
	private Vector3 CurrentTargetPosition()
	{
		if (this.setSpeed)
		{
			return this._originalTargetPosition;
		}
		DialogueActionLerpTo.eLerpToLocationType eLerpToLocationType = this.lerpToLocationType;
		if (eLerpToLocationType != DialogueActionLerpTo.eLerpToLocationType.GameObjectLocation)
		{
			if (eLerpToLocationType == DialogueActionLerpTo.eLerpToLocationType.VectorLocation)
			{
				return this.vectorLocationToLerpTo;
			}
		}
		else if (null != this._cachedConversationLocationToLerpTo && null != this._cachedConversationLocationToLerpTo.transform)
		{
			return this._cachedConversationLocationToLerpTo.transform.position;
		}
		return Vector3.zero;
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x000A9B50 File Offset: 0x000A7D50
	private void ClearCachedSceneVariables()
	{
		this._cachedConversationLocationToLerpTo = null;
		this._rvoControllerToLerp = null;
	}

	// Token: 0x040013AF RID: 5039
	private static readonly Color _actionLerp = new Color(0.117f, 0.122f, 0.744f);

	// Token: 0x040013B0 RID: 5040
	public CharacterModel characterToLerp;

	// Token: 0x040013B1 RID: 5041
	public SpawnerLocationComponent.eConversationTag characterToLerpConversationTag;

	// Token: 0x040013B2 RID: 5042
	public string conversationLocationToLerpTo;

	// Token: 0x040013B3 RID: 5043
	public float timeToLerp;

	// Token: 0x040013B4 RID: 5044
	public DialogueActionLerpTo.eLerpToLocationType lerpToLocationType;

	// Token: 0x040013B5 RID: 5045
	public Vector3 vectorLocationToLerpTo;

	// Token: 0x040013B6 RID: 5046
	public CameraLerp.LerpSmoothing lerpStyle = CameraLerp.LerpSmoothing.slowFastSlow;

	// Token: 0x040013B7 RID: 5047
	public bool setSpeed;

	// Token: 0x040013B8 RID: 5048
	public float speed = 1f;

	// Token: 0x040013B9 RID: 5049
	public float speedRampUpPeriod;

	// Token: 0x040013BA RID: 5050
	public float speedRampDownPeriod;

	// Token: 0x040013BB RID: 5051
	public bool forceToTargetPositionOnCompletion;

	// Token: 0x040013BC RID: 5052
	private GameObject _cachedConversationLocationToLerpTo;

	// Token: 0x040013BD RID: 5053
	private RVOController _rvoControllerToLerp;

	// Token: 0x040013BE RID: 5054
	private Vector3 _startingPosition;

	// Token: 0x040013BF RID: 5055
	private float _startTime;

	// Token: 0x040013C0 RID: 5056
	private bool _tryOnce;

	// Token: 0x040013C1 RID: 5057
	private Vector3 _originalTargetPosition;

	// Token: 0x040013C2 RID: 5058
	private float _speedBasedTimeToLerp;

	// Token: 0x040013C3 RID: 5059
	private float _rampUpDistance;

	// Token: 0x040013C4 RID: 5060
	private float _rampUpAcceleration;

	// Token: 0x040013C5 RID: 5061
	private float _rampDownDistance;

	// Token: 0x040013C6 RID: 5062
	private float _rampDownAcceleration;

	// Token: 0x040013C7 RID: 5063
	private float _constantSpeedDistance;

	// Token: 0x040013C8 RID: 5064
	private float _constantSpeedTime;

	// Token: 0x040013C9 RID: 5065
	private float _totalDistance;

	// Token: 0x040013CA RID: 5066
	private static DialogueActionLerpTo.UpdateLerps _updater;

	// Token: 0x020002E0 RID: 736
	public enum eLerpToLocationType
	{
		// Token: 0x040013CC RID: 5068
		GameObjectLocation,
		// Token: 0x040013CD RID: 5069
		VectorLocation
	}

	// Token: 0x020002E1 RID: 737
	private class UpdateLerps
	{
		// Token: 0x06001888 RID: 6280 RVA: 0x000A9B74 File Offset: 0x000A7D74
		public IEnumerator Update()
		{
			this.isCoroutineRunning = true;
			while (this.isDialogueActive)
			{
				int lerp = 0;
				while (lerp < this.currentlyLerping.Count)
				{
					if (this.currentlyLerping[lerp].IsFinished() && this.currentlyLerping[lerp]._tryOnce)
					{
						this.currentlyLerping[lerp].Complete();
						this.currentlyLerping[lerp].ClearCachedSceneVariables();
						this.currentlyLerping.RemoveAt(lerp);
					}
					else
					{
						this.currentlyLerping[lerp].DoLerp();
						lerp++;
					}
				}
				yield return null;
			}
			this.isCoroutineRunning = false;
			yield break;
		}

		// Token: 0x040013CE RID: 5070
		public bool isDialogueActive;

		// Token: 0x040013CF RID: 5071
		public bool isCoroutineRunning;

		// Token: 0x040013D0 RID: 5072
		public List<DialogueActionLerpTo> currentlyLerping = new List<DialogueActionLerpTo>();
	}
}
