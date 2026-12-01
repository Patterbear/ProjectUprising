using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200043D RID: 1085
[System.Serializable]
public class GlobalCameraData : ScriptableObject
{
	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x0600231B RID: 8987 RVA: 0x000D6BC0 File Offset: 0x000D4DC0
	public static GlobalCameraData Instance
	{
		get
		{
			if (GlobalCameraData._instance == null)
			{
				GlobalCameraData._instance = FusionLoader.Load<GlobalCameraData>(GlobalCameraData.GetDataPath(), eFileExtension.ASSET);
			}
			return GlobalCameraData._instance;
		}
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x000D6BE8 File Offset: 0x000D4DE8
	public GameCameraParams FindGameCameraByName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		return GameCameraCatalog.Instance.GetModel(name);
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x000D6C04 File Offset: 0x000D4E04
	public CameraParams FindCameraParamsByUID(int uid)
	{
		CameraParams model = GameCameraCatalog.Instance.GetModel(uid);
		if (null != model)
		{
			return model;
		}
		return WorldCameraCatalog.Instance.GetModel(uid);
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x000D6C38 File Offset: 0x000D4E38
	public CameraLerp FindLerpByUID(int uid)
	{
		return this.cameraLerps.Find((CameraLerp cam) => null != cam && cam.uid == uid);
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x000D6C6C File Offset: 0x000D4E6C
	public CameraLerp FindLerpByInternalName(string name)
	{
		return this.cameraLerps.Find((CameraLerp cam) => null != cam && cam.name == name);
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x000D6CA0 File Offset: 0x000D4EA0
	public float CalculateDefaultZoom()
	{
		float num = 0f;
		bool flag = GameUtils.CalculateScreenSizeInches(ref num);
		if (GameStateManager.Instance != null && GameStateManager.Instance.State == eGameState.Overworld)
		{
			if (!flag || num > 6.5f)
			{
				return this.ClampZoom(this.gameCameraDefaultZoomInOverworld);
			}
			return this.ClampZoom(this.gameCameraDefaultZoomInOverworldSmallScreen);
		}
		else
		{
			if (!flag || num > 6.5f)
			{
				return this.ClampZoom(this.gameCameraDefaultZoomIn);
			}
			return this.ClampZoom(this.gameCameraDefaultZoomInSmallScreen);
		}
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x000D6D30 File Offset: 0x000D4F30
	public float ClampZoom(float zoom)
	{
		if (GameStateManager.Instance != null && GameStateManager.Instance.State == eGameState.Overworld)
		{
			return Mathf.Clamp(zoom, 0f, this.gameCameraMaxZoomOutOverworld);
		}
		return Mathf.Clamp(zoom, 0f, this.gameCameraMaxZoomOut);
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x000D6D80 File Offset: 0x000D4F80
	public static string GetDataPath()
	{
		return "Bundles/DataModels/GlobalCameraData";
	}

	// Token: 0x04002F54 RID: 12116
	[Parameter("Zoom Speed", "Game Cam Default")]
	public float gameCameraZoomSpeed = 0.5f;

	// Token: 0x04002F55 RID: 12117
	[Parameter("Close Pitch", "Game Cam Default")]
	public float gameCameraClosePitch = 40.4f;

	// Token: 0x04002F56 RID: 12118
	[Parameter("Close Vertical", "Game Cam Default")]
	public float gameCameraCloseVertical = 6f;

	// Token: 0x04002F57 RID: 12119
	[Parameter("Close Dist", "Game Cam Default")]
	public float gameCameraCloseDist = 6f;

	// Token: 0x04002F58 RID: 12120
	[Parameter("Far Pitch", "Game Cam Dungeon")]
	public float gameCameraFarPitch = 42.9f;

	// Token: 0x04002F59 RID: 12121
	[Parameter("Far Vertical", "Game Cam Dungeon")]
	public float gameCameraFarVertical = 17.6f;

	// Token: 0x04002F5A RID: 12122
	[Parameter("Far Dist", "Game Cam Dungeon")]
	public float gameCameraFarDist = 19.3f;

	// Token: 0x04002F5B RID: 12123
	[Range(0f, 1f)]
	[Parameter("Default Zoom (Small Screen)", "Game Cam Dungeon")]
	public float gameCameraDefaultZoomInSmallScreen = 0.6f;

	// Token: 0x04002F5C RID: 12124
	[Range(0f, 1f)]
	[Parameter("Default Zoom", "Game Cam Dungeon")]
	public float gameCameraDefaultZoomIn = 1f;

	// Token: 0x04002F5D RID: 12125
	[Parameter("Max Zoom Out", "Game Cam Dungeon")]
	[Range(0f, 1f)]
	public float gameCameraMaxZoomOut = 1f;

	// Token: 0x04002F5E RID: 12126
	[Parameter("Far Pitch", "Game Cam Overworld")]
	public float gameCameraFarPitchOverworld = 50f;

	// Token: 0x04002F5F RID: 12127
	[Parameter("Far Vertical", "Game Cam Overworld")]
	public float gameCameraFarVerticalOverworld = 28f;

	// Token: 0x04002F60 RID: 12128
	[Parameter("Far Dist", "Game Cam Overworld")]
	public float gameCameraFarDistOverworld = 24.5f;

	// Token: 0x04002F61 RID: 12129
	[Parameter("Default Zoom (Small Screen)", "Game Cam Overworld")]
	[Range(0f, 1f)]
	public float gameCameraDefaultZoomInOverworldSmallScreen = 0.6f;

	// Token: 0x04002F62 RID: 12130
	[Range(0f, 1f)]
	[Parameter("Default Zoom", "Game Cam Overworld")]
	public float gameCameraDefaultZoomInOverworld = 1f;

	// Token: 0x04002F63 RID: 12131
	[Parameter("Max Zoom Out", "Game Cam Overworld")]
	[Range(0f, 1f)]
	public float gameCameraMaxZoomOutOverworld = 1f;

	// Token: 0x04002F64 RID: 12132
	[Parameter("Angle Degrees", "Game Cam Default")]
	public float gameCameraAngleDegrees = 140f;

	// Token: 0x04002F65 RID: 12133
	[Parameter("Field of View", "Game Cam Default")]
	[Range(1f, 179f)]
	public float gameCameraFOV = 45f;

	// Token: 0x04002F66 RID: 12134
	[Range(1E-05f, 100f)]
	[Parameter("Near Clipping Plane", "")]
	public float nearClippingPlane = 0.1f;

	// Token: 0x04002F67 RID: 12135
	public List<CameraLerp> cameraLerps = new List<CameraLerp>();

	// Token: 0x04002F68 RID: 12136
	public List<CinematicCameraParams> cinematicCameraParams = new List<CinematicCameraParams>();

	// Token: 0x04002F69 RID: 12137
	public static GlobalCameraData _instance;
}
