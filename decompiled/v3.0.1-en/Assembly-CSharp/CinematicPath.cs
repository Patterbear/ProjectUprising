using System;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public abstract class CinematicPath
{
	// Token: 0x060016B6 RID: 5814
	public abstract float CalculateLengthAlongPath(Cinematic cinematic, Cinematic.CameraWayPoint cameraWayPoint);

	// Token: 0x060016B7 RID: 5815
	public abstract float CalculateTotalLengthAlongPath(Cinematic cinematic);

	// Token: 0x060016B8 RID: 5816
	public abstract Vector3 CalculateWayPointPosition(Cinematic.CameraWayPoint wayPoint, Cinematic cinematic);

	// Token: 0x060016B9 RID: 5817 RVA: 0x000A2764 File Offset: 0x000A0964
	public virtual bool IsCinematicAuthoredCorrectly(Cinematic cinematic)
	{
		return true;
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x000A2768 File Offset: 0x000A0968
	public virtual void SnapToGameCamera(Cinematic cinematic)
	{
	}

	// Token: 0x060016BB RID: 5819
	public abstract Vector3 LerpPosition(Cinematic.PosQuatFOV fromTransform, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, Cinematic.CameraWayPoint toWayPoint, Cinematic cinematic, float interpolationValue);
}
