using System;
using EB.Replication;
using Fabric;
using UnityEngine;

// Token: 0x0200043A RID: 1082
public class GameVars
{
	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x06002305 RID: 8965 RVA: 0x000D647C File Offset: 0x000D467C
	// (set) Token: 0x06002306 RID: 8966 RVA: 0x000D6494 File Offset: 0x000D4694
	public static bool paused
	{
		get
		{
			return Manager.IsLocalGame && GameVars._paused;
		}
		set
		{
			GameVars._paused = value;
			FabricManager.Instance.Pause(value);
			if (GameVars._paused)
			{
				Camera mainCamera = GameVars.MainCamera;
				if (mainCamera != null)
				{
					PlayerCameraComponent component = mainCamera.gameObject.GetComponent<PlayerCameraComponent>();
					if (component != null)
					{
						component.EndShake();
					}
				}
			}
			if (Manager.IsLocalGame)
			{
				Time.timeScale = ((!GameVars._paused) ? 1f : 0f);
			}
		}
	}

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x06002307 RID: 8967 RVA: 0x000D6514 File Offset: 0x000D4714
	public static Camera MainCamera
	{
		get
		{
			if (!(PlayerCameraComponent.Instance == null) && !(PlayerCameraComponent.Instance.GetCamera == null))
			{
				return PlayerCameraComponent.Instance.GetCamera;
			}
			GameObject gameObject = GameObject.Find("Main Camera");
			if (gameObject != null)
			{
				return gameObject.GetComponent<Camera>();
			}
			return null;
		}
	}

	// Token: 0x04002F0F RID: 12047
	public const float CameraFOV = 10f;

	// Token: 0x04002F10 RID: 12048
	public const string EmptyFilename = "FolderPlaceholder.txt";

	// Token: 0x04002F11 RID: 12049
	public const float SceneFadeTime = 0.5f;

	// Token: 0x04002F12 RID: 12050
	public const int GridSize = 64;

	// Token: 0x04002F13 RID: 12051
	public static Vector3 MainLightPosition = Vector3.zero;

	// Token: 0x04002F14 RID: 12052
	public static Quaternion MainLightRotation = Quaternion.Euler(25f, 340f, 180f);

	// Token: 0x04002F15 RID: 12053
	public static float MainLightIntensity = 0.25f;

	// Token: 0x04002F16 RID: 12054
	public static Color MainLightColor = new Color(1f, 1f, 1f);

	// Token: 0x04002F17 RID: 12055
	public static Vector3 MainLightAngle = new Vector3(35f, 45f, 0f);

	// Token: 0x04002F18 RID: 12056
	public static Color GlobalAmbient = new Color(0.75f, 0.75f, 0.75f);

	// Token: 0x04002F19 RID: 12057
	public static Color FireColor = new Color(0.9019608f, 0.3647059f, 0.015686275f);

	// Token: 0x04002F1A RID: 12058
	public static Color IceColor = new Color(0.47843137f, 0.7529412f, 1f);

	// Token: 0x04002F1B RID: 12059
	public static Color NatureColor = new Color(0.4392157f, 0.75686276f, 0.17254902f);

	// Token: 0x04002F1C RID: 12060
	public static Color ArcaneColor = new Color(1f, 0.95686275f, 0.22352941f);

	// Token: 0x04002F1D RID: 12061
	public static Color VoidColor = new Color(0.6627451f, 0.44313726f, 0.9764706f);

	// Token: 0x04002F1E RID: 12062
	private static bool _paused;
}
