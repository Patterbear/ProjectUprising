using System;
using UnityEngine;

// Token: 0x020002B3 RID: 691
public class CinematicSplinePath : CinematicPath
{
	// Token: 0x060016BD RID: 5821 RVA: 0x000A2774 File Offset: 0x000A0974
	public override float CalculateLengthAlongPath(Cinematic cinematic, Cinematic.CameraWayPoint cameraWayPoint)
	{
		if (cameraWayPoint != null && cinematic.attachStartPointToGameCamera && cinematic.attachEndPointToGameCamera)
		{
			return cameraWayPoint.wayPointSplineTime * cinematic.Spline.GetSplineLength();
		}
		float num = 0f;
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		PlayerCameraComponent playerCameraComponent = cinematic.CacheCamera();
		if (null != playerCameraComponent)
		{
			playerCameraComponent.GetGameCameraTransform(ref identity.position, ref identity.rotation, ref identity.fieldOfView);
		}
		float num2 = 0f;
		for (int i = 0; i < cinematic.cameraWayPoints.Count; i++)
		{
			float num3 = cinematic.Spline.GetSplineLength() * cinematic.cameraWayPoints[i].wayPointSplineTime;
			if (i == 0 && !cinematic.attachStartPointToGameCamera)
			{
				num = (identity.position - this.CalculateWayPointPosition(cinematic.cameraWayPoints[i], cinematic)).magnitude;
			}
			else
			{
				num += num3 - num2;
			}
			if (cameraWayPoint == cinematic.cameraWayPoints[i])
			{
				return num;
			}
			if (i == cinematic.cameraWayPoints.Count - 1)
			{
				if (cinematic.attachEndPointToGameCamera)
				{
					num += cinematic.Spline.GetSplineLength() - num3;
				}
				else
				{
					num += (identity.position - this.CalculateWayPointPosition(cinematic.cameraWayPoints[i], cinematic)).magnitude;
				}
			}
			num2 = num3;
		}
		return num;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x000A28F4 File Offset: 0x000A0AF4
	public override float CalculateTotalLengthAlongPath(Cinematic cinematic)
	{
		if (cinematic.attachStartPointToGameCamera && cinematic.attachEndPointToGameCamera)
		{
			return cinematic.Spline.GetSplineLength();
		}
		return this.CalculateLengthAlongPath(cinematic, null);
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x000A292C File Offset: 0x000A0B2C
	public override Vector3 CalculateWayPointPosition(Cinematic.CameraWayPoint cameraWayPoint, Cinematic cinematic)
	{
		return cinematic.Spline.CalculatePointFromTime(cameraWayPoint.wayPointSplineTime);
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x000A2940 File Offset: 0x000A0B40
	public override bool IsCinematicAuthoredCorrectly(Cinematic cinematic)
	{
		BezierSpline spline = cinematic.Spline;
		if (null == spline)
		{
			Debug.LogError("CinematicSpeedSpline.IsCinematicAuthoredCorrectly() : cinematic has no spline");
			return false;
		}
		if (spline.CurveCount <= 0)
		{
			Debug.LogError("CinematicSpeedSpline.IsCinematicAuthoredCorrectly() : cinematic spline has no curves");
			return false;
		}
		return true;
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x000A2988 File Offset: 0x000A0B88
	public override void SnapToGameCamera(Cinematic cinematic)
	{
		if ((cinematic.attachStartPointToGameCamera || cinematic.attachEndPointToGameCamera) && null != cinematic.CacheCamera())
		{
			Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
			cinematic.CacheCamera().GetGameCameraTransform(ref identity.position, ref identity.rotation, ref identity.fieldOfView);
			if (cinematic.attachStartPointToGameCamera)
			{
				Vector3 a = cinematic.transform.TransformPoint(cinematic.Spline.GetControlPoint(0));
				if (!GameUtils.IsVeryCloseToZero((a - identity.position).sqrMagnitude))
				{
					cinematic.Spline.SetControlPoint(0, cinematic.transform.InverseTransformPoint(identity.position));
				}
			}
			if (cinematic.attachEndPointToGameCamera)
			{
				Vector3 a2 = cinematic.transform.TransformPoint(cinematic.Spline.GetControlPoint(cinematic.Spline.ControlPointCount - 1));
				if (!GameUtils.IsVeryCloseToZero((a2 - identity.position).sqrMagnitude))
				{
					cinematic.Spline.SetControlPoint(cinematic.Spline.ControlPointCount - 1, cinematic.transform.InverseTransformPoint(identity.position));
				}
			}
		}
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x000A2ABC File Offset: 0x000A0CBC
	public override Vector3 LerpPosition(Cinematic.PosQuatFOV fromTransform, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic, float interpolationValue)
	{
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		PlayerCameraComponent playerCameraComponent = cinematic.CacheCamera();
		if (null != playerCameraComponent)
		{
			playerCameraComponent.GetGameCameraTransform(ref identity.position, ref identity.rotation, ref identity.fieldOfView);
		}
		if (fromWayPoint == null && toWayPoint != null && !cinematic.attachStartPointToGameCamera)
		{
			return Vector3.Lerp(identity.position, this.CalculateWayPointPosition(toWayPoint, cinematic), interpolationValue);
		}
		if (fromWayPoint != null && toWayPoint == null && !cinematic.attachEndPointToGameCamera)
		{
			return Vector3.Lerp(this.CalculateWayPointPosition(fromWayPoint, cinematic), identity.position, interpolationValue);
		}
		if (fromWayPoint == toWayPoint)
		{
			return fromTransform.position;
		}
		float a = (fromWayPoint == null) ? 0f : fromWayPoint.wayPointSplineTime;
		float b = (toWayPoint == null) ? 1f : toWayPoint.wayPointSplineTime;
		return cinematic.Spline.CalculatePointFromTime(Mathf.Lerp(a, b, interpolationValue));
	}
}
