using System;
using UnityEngine;

// Token: 0x020002B6 RID: 694
public class CinematicSpeedBasedTiming : CinematicTiming
{
	// Token: 0x060016CD RID: 5837 RVA: 0x000A2D7C File Offset: 0x000A0F7C
	public override float CalculateCinematicTotalTime(Cinematic cinematic)
	{
		this.CalculateLerpTimes(cinematic);
		return base.CalculateCinematicTotalTime(cinematic);
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x000A2D8C File Offset: 0x000A0F8C
	public override void CalculateLerpTimes(Cinematic cinematic)
	{
		float initialSpeed = 0f;
		float num = 0f;
		for (int i = 0; i < cinematic.cameraWayPoints.Count; i++)
		{
			float num2 = cinematic.PathImplementation.CalculateLengthAlongPath(cinematic, cinematic.cameraWayPoints[i]);
			float distanceToTravel = num2 - num;
			cinematic.cameraWayPoints[i].lerpInTime = this.CalculateTravelTime(initialSpeed, cinematic.cameraWayPoints[i].inSpeed, distanceToTravel);
			cinematic.cameraWayPoints[i].lerpOutTime = 0f;
			num = num2;
			initialSpeed = cinematic.cameraWayPoints[i].outSpeed;
		}
		if (cinematic.cameraWayPoints.Count > 0)
		{
			float distanceToTravel2 = cinematic.PathImplementation.CalculateTotalLengthAlongPath(cinematic) - num;
			cinematic.cameraWayPoints[cinematic.cameraWayPoints.Count - 1].lerpOutTime = this.CalculateTravelTime(initialSpeed, 0f, distanceToTravel2);
		}
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x000A2E80 File Offset: 0x000A1080
	public override Cinematic.PosQuatFOV InterpolateBetween(Cinematic.PosQuatFOV fromTransform, float fromCinematicTime, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, float toCinematicTime, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic)
	{
		float cinematicCurrentTime = cinematic.GetCinematicCurrentTime();
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		float num = Mathf.Clamp(cinematicCurrentTime, fromCinematicTime, Mathf.Max(fromCinematicTime, toCinematicTime));
		float num2 = toCinematicTime - fromCinematicTime;
		float num3 = GameUtils.IsVeryCloseToZero(num2) ? 0f : ((num - fromCinematicTime) / num2);
		num3 = Cinematic.Smooth(num3, cinematic.cameraLerpSmoothing);
		float num4 = (fromWayPoint == null) ? 0f : cinematic.PathImplementation.CalculateLengthAlongPath(cinematic, fromWayPoint);
		float num5 = (toWayPoint == null) ? cinematic.PathImplementation.CalculateTotalLengthAlongPath(cinematic) : cinematic.PathImplementation.CalculateLengthAlongPath(cinematic, toWayPoint);
		float num6 = num5 - num4;
		if (GameUtils.IsVeryCloseToZero(num6) || GameUtils.IsVeryCloseToZero(num2))
		{
			num3 = 0f;
		}
		else
		{
			float time = num3 * num2;
			float initialSpeed = (fromWayPoint == null) ? 0f : fromWayPoint.outSpeed;
			float finalSpeed = (toWayPoint == null) ? 0f : toWayPoint.inSpeed;
			float num7 = CinematicSpeedBasedTiming.CalculateDistanceTravelledFromAcceleration(initialSpeed, time, CinematicSpeedBasedTiming.CalculateAccelerationFromDistance(initialSpeed, finalSpeed, num6));
			num3 = num7 / num6;
		}
		identity.position = cinematic.PathImplementation.LerpPosition(fromTransform, fromWayPoint, toTransform, toWayPoint, cinematic, num3);
		float num8 = Cinematic.Smooth(num3, CameraLerp.LerpSmoothing.slowFastSlow);
		identity.rotation = Cinematic.CameraWayPoint.LerpRotation(fromTransform, fromWayPoint, toTransform, toWayPoint, identity.position, cinematic, num8);
		identity.fieldOfView = Mathf.Lerp(fromTransform.fieldOfView, toTransform.fieldOfView, num8);
		return identity;
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x000A300C File Offset: 0x000A120C
	private float CalculateTravelTime(float initialSpeed, float finalSpeed, float distanceToTravel)
	{
		float num = CinematicSpeedBasedTiming.CalculateAccelerationFromDistance(initialSpeed, finalSpeed, distanceToTravel);
		if (!GameUtils.IsVeryCloseToZero(num))
		{
			return (finalSpeed - initialSpeed) / num;
		}
		if (GameUtils.IsVeryCloseToZero(initialSpeed))
		{
			return 0f;
		}
		return distanceToTravel / initialSpeed;
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x000A304C File Offset: 0x000A124C
	public static float CalculateAccelerationFromDistance(float initialSpeed, float finalSpeed, float distanceToTravel)
	{
		if (GameUtils.IsVeryCloseToZero(distanceToTravel))
		{
			return 0f;
		}
		return (finalSpeed * finalSpeed - initialSpeed * initialSpeed) / (2f * distanceToTravel);
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x000A307C File Offset: 0x000A127C
	public static float CalculateAccelerationFromTime(float initialSpeed, float finalSpeed, float time)
	{
		float distanceToTravel = CinematicSpeedBasedTiming.CalculateDistanceTravelledFromFinalSpeed(initialSpeed, time, finalSpeed);
		return CinematicSpeedBasedTiming.CalculateAccelerationFromDistance(initialSpeed, finalSpeed, distanceToTravel);
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x000A309C File Offset: 0x000A129C
	public static float CalculateDistanceTravelledFromAcceleration(float initialSpeed, float time, float acceleration)
	{
		return initialSpeed * time + 0.5f * acceleration * (time * time);
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x000A30B0 File Offset: 0x000A12B0
	public static float CalculateDistanceTravelledFromFinalSpeed(float initialSpeed, float time, float finalSpeed)
	{
		return 0.5f * (initialSpeed + finalSpeed) * time;
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x000A30C0 File Offset: 0x000A12C0
	public static float CalculateFinalSpeedFromDistance(float initialSpeed, float time, float distance)
	{
		float num = distance - initialSpeed * time;
		num /= time * time;
		float acceleration = num / 0.5f;
		return CinematicSpeedBasedTiming.CalculateFinalSpeedFromAcceleration(initialSpeed, time, acceleration);
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x000A30EC File Offset: 0x000A12EC
	public static float CalculateFinalSpeedFromAcceleration(float initialSpeed, float time, float acceleration)
	{
		return time * acceleration + initialSpeed;
	}
}
