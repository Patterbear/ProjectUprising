using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A1 RID: 673
[Serializable]
public class GameCameraParams : CameraParams
{
	// Token: 0x060015EB RID: 5611 RVA: 0x0009F670 File Offset: 0x0009D870
	public override int GetId()
	{
		return this.uid;
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x0009F678 File Offset: 0x0009D878
	public override void SetId(int id)
	{
		if (this.uid != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.uid = id;
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x0009F694 File Offset: 0x0009D894
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x0009F69C File Offset: 0x0009D89C
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x0009F6BC File Offset: 0x0009D8BC
	public static void EnterLocalPlayerToGameCamera(GameCameraParams gameCameraParams, PlayerCameraComponent cam, CameraLerp cameraLerp)
	{
		if (gameCameraParams.gameCamera)
		{
			cam.EnterFixedOffsetGameCamera(cameraLerp);
		}
		else
		{
			PlayerController playerController = PlayerManager.LocalPlayerController();
			if (null != playerController)
			{
				List<GameObject> list = new List<GameObject>();
				list.Add(playerController.gameObject);
				cam.EnterGameCamera(ref list, ref gameCameraParams, cameraLerp);
			}
		}
	}

	// Token: 0x04001227 RID: 4647
	private const string InitialName = "GameCameraParams";

	// Token: 0x04001228 RID: 4648
	[Parameter("Internal Name", "")]
	public string internalName = "New_GameCameraParams";

	// Token: 0x04001229 RID: 4649
	public int uid = -1;

	// Token: 0x0400122A RID: 4650
	public bool isExpanded;

	// Token: 0x0400122B RID: 4651
	public bool gameCamera;

	// Token: 0x0400122C RID: 4652
	[Parameter("Distance", "")]
	public float distance = 5f;

	// Token: 0x0400122D RID: 4653
	[Parameter("Pitch Offset", "")]
	public float pitch = 40f;

	// Token: 0x0400122E RID: 4654
	[Parameter("Is Yaw Offset Target Relative", "")]
	public bool isYawOffsetTargetRelative;

	// Token: 0x0400122F RID: 4655
	[Parameter("Yaw Offset", "")]
	public float yawOffset;

	// Token: 0x04001230 RID: 4656
	[Parameter("Height Offset", "")]
	public float heightOffset;

	// Token: 0x04001231 RID: 4657
	[Parameter("Roll", "")]
	public float postRoll;

	// Token: 0x04001232 RID: 4658
	[Parameter("Cam Space Nudge Up", "")]
	public float postNudgeCamUp;

	// Token: 0x04001233 RID: 4659
	[Parameter("Cam Space Nudge Side", "")]
	public float postNudgeCamSide;

	// Token: 0x04001234 RID: 4660
	[Parameter("Cam Space Nudge Forward", "")]
	public float postNudgeCamForward;

	// Token: 0x04001235 RID: 4661
	[Parameter("World Space Nudge Up", "")]
	public float postNudgeCamUpWorldSpace;

	// Token: 0x04001236 RID: 4662
	[Parameter("World Space Nudge Side", "")]
	public float postNudgeCamSideWorldSpace;

	// Token: 0x04001237 RID: 4663
	[Parameter("World Space Nudge Forward", "")]
	public float postNudgeCamForwardWorldSpace;

	// Token: 0x04001238 RID: 4664
	[Parameter("Field Of View", "")]
	public Cinematic.FieldOfViewOverride fieldOfView = new Cinematic.FieldOfViewOverride();
}
