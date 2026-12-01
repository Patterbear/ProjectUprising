using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005D5 RID: 1493
public class SceneLogic : MonoBehaviour
{
	// Token: 0x14000074 RID: 116
	// (add) Token: 0x06002F49 RID: 12105 RVA: 0x00110E5C File Offset: 0x0010F05C
	// (remove) Token: 0x06002F4A RID: 12106 RVA: 0x00110E74 File Offset: 0x0010F074
	public static event Action LevelLoadedEvent;

	// Token: 0x06002F4B RID: 12107 RVA: 0x00110E8C File Offset: 0x0010F08C
	private void OnEnable()
	{
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x00110E90 File Offset: 0x0010F090
	private void Awake()
	{
		AudioListener.volume = ((!UserData.AudioEnabled) ? 0f : 1f);
	}

	// Token: 0x06002F4D RID: 12109 RVA: 0x00110EB0 File Offset: 0x0010F0B0
	private IEnumerator Start()
	{
		while (!this._hasLevelLoaded || Hub.Instance.GameManager.Game == null || global::PlayerManager.sPlayerControllers.Count != Hub.Instance.GameManager.Game.Players.Count || (UIUtils.IsLoadingScreenUp && !GameStateDungeon.FTECinematic))
		{
			yield return null;
		}
		this._hasLevelLoaded = true;
		EventManager.instance.Raise(new LevelStartEvent());
		yield break;
	}

	// Token: 0x06002F4E RID: 12110 RVA: 0x00110ECC File Offset: 0x0010F0CC
	private void OnDestroy()
	{
		EventManager.instance.Raise(new LevelEndEvent());
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x00110EE0 File Offset: 0x0010F0E0
	public static void OnDisconnect()
	{
		if (SceneLogic.LevelLoadedEvent != null)
		{
			SceneLogic.LevelLoadedEvent();
		}
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x00110EF8 File Offset: 0x0010F0F8
	[FusionRPC]
	private void OnNetworkLoadedLevel()
	{
		this._hasLevelLoaded = true;
		if (SceneLogic.LevelLoadedEvent != null)
		{
			SceneLogic.LevelLoadedEvent();
		}
	}

	// Token: 0x0400384F RID: 14415
	private bool _hasLevelLoaded;
}
