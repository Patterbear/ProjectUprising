using System;
using UnityEngine;

// Token: 0x020002B7 RID: 695
public class CinematicLinearTiming : CinematicTiming
{
	// Token: 0x060016D8 RID: 5848 RVA: 0x000A30FC File Offset: 0x000A12FC
	public override Cinematic.PosQuatFOV InterpolateBetween(Cinematic.PosQuatFOV fromTransform, float fromCinematicTime, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, float toCinematicTime, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic)
	{
		float cinematicCurrentTime = cinematic.GetCinematicCurrentTime();
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		float num = Mathf.Clamp(cinematicCurrentTime, fromCinematicTime, Mathf.Max(fromCinematicTime, toCinematicTime));
		float num2 = toCinematicTime - fromCinematicTime;
		float num3 = (num2 <= 0.0001f) ? 0f : ((num - fromCinematicTime) / num2);
		num3 = Cinematic.Smooth(num3, cinematic.cameraLerpSmoothing);
		identity.position = cinematic.PathImplementation.LerpPosition(fromTransform, fromWayPoint, toTransform, toWayPoint, cinematic, num3);
		identity.rotation = Cinematic.CameraWayPoint.LerpRotation(fromTransform, fromWayPoint, toTransform, toWayPoint, identity.position, cinematic, num3);
		identity.fieldOfView = Mathf.Lerp(fromTransform.fieldOfView, toTransform.fieldOfView, num3);
		return identity;
	}
}
