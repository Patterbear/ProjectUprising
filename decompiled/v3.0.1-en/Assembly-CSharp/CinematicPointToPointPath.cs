using System;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class CinematicPointToPointPath : CinematicPath
{
	// Token: 0x060016C4 RID: 5828 RVA: 0x000A2BC0 File Offset: 0x000A0DC0
	public override float CalculateLengthAlongPath(Cinematic cinematic, Cinematic.CameraWayPoint cameraWayPoint)
	{
		float num = 0f;
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		PlayerCameraComponent playerCameraComponent = cinematic.CacheCamera();
		if (null != playerCameraComponent)
		{
			playerCameraComponent.GetGameCameraTransform(ref identity.position, ref identity.rotation, ref identity.fieldOfView);
		}
		Cinematic.PosQuatFOV posQuatFOV = identity;
		for (int i = 0; i < cinematic.cameraWayPoints.Count; i++)
		{
			Cinematic.PosQuatFOV posQuatFOV2 = cinematic.cameraWayPoints[i].CalculateTransform(cinematic);
			num += (posQuatFOV2.position - posQuatFOV.position).magnitude;
			if (cameraWayPoint == cinematic.cameraWayPoints[i])
			{
				return num;
			}
			posQuatFOV = posQuatFOV2;
		}
		return num + (identity.position - posQuatFOV.position).magnitude;
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x000A2C98 File Offset: 0x000A0E98
	public override float CalculateTotalLengthAlongPath(Cinematic cinematic)
	{
		return this.CalculateLengthAlongPath(cinematic, null);
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x000A2CA4 File Offset: 0x000A0EA4
	public override Vector3 CalculateWayPointPosition(Cinematic.CameraWayPoint cameraWayPoint, Cinematic cinematic)
	{
		if (null == cameraWayPoint.wayPointObject)
		{
			return Vector3.zero;
		}
		return cameraWayPoint.wayPointObject.transform.position;
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x000A2CD0 File Offset: 0x000A0ED0
	public override Vector3 LerpPosition(Cinematic.PosQuatFOV fromTransform, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic, float interpolationValue)
	{
		return Vector3.Lerp(fromTransform.position, toTransform.position, interpolationValue);
	}
}
