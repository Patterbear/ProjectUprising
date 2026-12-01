using System;

// Token: 0x020002B5 RID: 693
public abstract class CinematicTiming
{
	// Token: 0x060016C9 RID: 5833 RVA: 0x000A2CF0 File Offset: 0x000A0EF0
	public virtual void CalculateLerpTimes(Cinematic cinematic)
	{
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x000A2CF4 File Offset: 0x000A0EF4
	public virtual float CalculateCinematicTotalTime(Cinematic cinematic)
	{
		float num = 0f;
		for (int i = 0; i < cinematic.cameraWayPoints.Count; i++)
		{
			num += cinematic.cameraWayPoints[i].lerpInTime;
			num += cinematic.cameraWayPoints[i].holdTime;
			if (cinematic.cameraWayPoints.Count - 1 == i)
			{
				num += cinematic.cameraWayPoints[i].lerpOutTime;
			}
		}
		return num;
	}

	// Token: 0x060016CB RID: 5835
	public abstract Cinematic.PosQuatFOV InterpolateBetween(Cinematic.PosQuatFOV fromTransform, float fromTime, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, float toTime, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic);
}
