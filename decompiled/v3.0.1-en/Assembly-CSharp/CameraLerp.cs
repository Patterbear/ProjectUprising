using System;
using UnityEngine;

// Token: 0x0200029B RID: 667
[Serializable]
public class CameraLerp : ScriptableObject
{
	// Token: 0x17000308 RID: 776
	// (get) Token: 0x060015BA RID: 5562 RVA: 0x0009E910 File Offset: 0x0009CB10
	public float LerpTime
	{
		get
		{
			return this.dialogueCameraLerpTime;
		}
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x0009E918 File Offset: 0x0009CB18
	public static bool IsCut(CameraLerp lerp)
	{
		return null == lerp || CameraLerp.IsCut(lerp.LerpTime);
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x0009E934 File Offset: 0x0009CB34
	public static CameraLerp Create()
	{
		CameraLerp cameraLerp = ScriptableObject.CreateInstance<CameraLerp>();
		cameraLerp.name = "CameraLerp";
		return cameraLerp;
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x0009E954 File Offset: 0x0009CB54
	public static CameraLerp.LerpStyle DetermineBestLerpStyle(BaseCameraBehavior from, BaseCameraBehavior to)
	{
		if (from != null && to != null)
		{
			Vector3 zero = Vector3.zero;
			from.GetLookAt(ref zero);
			Vector3 zero2 = Vector3.zero;
			to.GetLookAt(ref zero2);
			if (GameUtils.GetDistSqXZ(zero, zero2) < GameUtils.Square(0.5f))
			{
				return CameraLerp.LerpStyle.keepTargetOnScreen;
			}
		}
		return CameraLerp.LerpStyle.positionToPosition;
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x0009E9A4 File Offset: 0x0009CBA4
	private static bool IsCut(float transitionLength)
	{
		return transitionLength <= 1E-05f;
	}

	// Token: 0x0400120B RID: 4619
	public const int InvalidID = -1;

	// Token: 0x0400120C RID: 4620
	private const string InitialName = "CameraLerp";

	// Token: 0x0400120D RID: 4621
	public int uid = -1;

	// Token: 0x0400120E RID: 4622
	public bool isExpanded;

	// Token: 0x0400120F RID: 4623
	public CameraLerp.LerpSmoothing dialogueCameraLerpSmoothing = CameraLerp.LerpSmoothing.slowFastSlow;

	// Token: 0x04001210 RID: 4624
	public CameraLerp.LerpStyle lerpStyle = CameraLerp.LerpStyle.determineAtRunTime;

	// Token: 0x04001211 RID: 4625
	public float dialogueCameraLerpTime = 1.5f;

	// Token: 0x0200029C RID: 668
	public enum LerpSmoothing
	{
		// Token: 0x04001213 RID: 4627
		linear,
		// Token: 0x04001214 RID: 4628
		slowFastSlow,
		// Token: 0x04001215 RID: 4629
		fastSlow
	}

	// Token: 0x0200029D RID: 669
	public enum LerpStyle
	{
		// Token: 0x04001217 RID: 4631
		keepTargetOnScreen,
		// Token: 0x04001218 RID: 4632
		positionToPosition,
		// Token: 0x04001219 RID: 4633
		determineAtRunTime
	}
}
