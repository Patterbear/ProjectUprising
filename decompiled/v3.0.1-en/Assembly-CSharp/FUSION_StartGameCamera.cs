using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006BA RID: 1722
[ActionCategory("Fusion")]
public class FUSION_StartGameCamera : FsmStateAction
{
	// Token: 0x0600345C RID: 13404 RVA: 0x0012816C File Offset: 0x0012636C
	public override void OnEnter()
	{
		Dialogue.DialogueData.DialoguePointCamera dialoguePointCamera = new Dialogue.DialogueData.DialoguePointCamera();
		dialoguePointCamera.cameraLerpOverride = GlobalCameraData.Instance.FindLerpByUID(this.cameraLerpOverrideID);
		dialoguePointCamera.camera = GlobalCameraData.Instance.FindCameraParamsByUID(this.gameCameraID);
		if (null != dialoguePointCamera.camera)
		{
			Camera main = Camera.main;
			PlayerCameraComponent playerCameraComponent = (!(null != main)) ? null : main.GetComponent<PlayerCameraComponent>();
			if (null != playerCameraComponent)
			{
				Type type = dialoguePointCamera.camera.GetType();
				if (typeof(GameCameraParams) == type)
				{
					GameCameraParams gameCameraParams = (GameCameraParams)dialoguePointCamera.camera;
					GameCameraParams.EnterLocalPlayerToGameCamera(gameCameraParams, playerCameraComponent, dialoguePointCamera.cameraLerpOverride);
				}
				else if (typeof(WorldCameraParams) == type)
				{
					WorldCameraParams worldCamParams = (WorldCameraParams)dialoguePointCamera.camera;
					playerCameraComponent.EnterWorldCamera(worldCamParams, dialoguePointCamera.cameraLerpOverride);
				}
			}
		}
		base.Finish();
	}

	// Token: 0x04003C6D RID: 15469
	public int cameraLerpOverrideID = -1;

	// Token: 0x04003C6E RID: 15470
	public int gameCameraID = -1;
}
