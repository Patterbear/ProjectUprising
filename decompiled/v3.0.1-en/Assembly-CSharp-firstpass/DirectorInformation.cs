using System;
using System.Collections.Generic;
using EB.Director;
using UnityEngine;

// Token: 0x020003BE RID: 958
public class DirectorInformation : MonoBehaviour
{
	// Token: 0x04000F45 RID: 3909
	public static bool Paused = false;

	// Token: 0x04000F46 RID: 3910
	public static string CameraToLerpFrom;

	// Token: 0x04000F47 RID: 3911
	public static Vector3 LastPosition = Vector3.zero;

	// Token: 0x04000F48 RID: 3912
	public static Quaternion LastRotation = Quaternion.identity;

	// Token: 0x04000F49 RID: 3913
	public static float LastFOV = 45f;

	// Token: 0x04000F4A RID: 3914
	public static float LastTimeScale = 1f;

	// Token: 0x04000F4B RID: 3915
	public static bool ACameraIsLerping = false;

	// Token: 0x04000F4C RID: 3916
	public static List<EB.Director.Component> LocalToWorldDirectors = new List<EB.Director.Component>();

	// Token: 0x04000F4D RID: 3917
	public static bool LerpToNextCamera = false;

	// Token: 0x04000F4E RID: 3918
	public static float LerpTime = 1f;

	// Token: 0x04000F4F RID: 3919
	public static float LerpProgress = 0f;

	// Token: 0x04000F50 RID: 3920
	public static DirectorInformation.RaceState CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;

	// Token: 0x020003BF RID: 959
	public enum RaceState
	{
		// Token: 0x04000F52 RID: 3922
		REALLY_WINNING,
		// Token: 0x04000F53 RID: 3923
		WINNING,
		// Token: 0x04000F54 RID: 3924
		NECK_WINNING,
		// Token: 0x04000F55 RID: 3925
		NECK_LOSING,
		// Token: 0x04000F56 RID: 3926
		LOSING,
		// Token: 0x04000F57 RID: 3927
		REALLY_LOSING
	}
}
