using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x020006AA RID: 1706
	public class PlayGamesHelperObject : MonoBehaviour
	{
		// Token: 0x06002F30 RID: 12080 RVA: 0x000C6688 File Offset: 0x000C4888
		public static void CreateObject()
		{
			if (PlayGamesHelperObject.instance != null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				GameObject gameObject = new GameObject("PlayGames_QueueRunner");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				PlayGamesHelperObject.instance = gameObject.AddComponent<PlayGamesHelperObject>();
			}
			else
			{
				PlayGamesHelperObject.instance = new PlayGamesHelperObject();
				PlayGamesHelperObject.sIsDummy = true;
			}
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x000C66E4 File Offset: 0x000C48E4
		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x000C66F4 File Offset: 0x000C48F4
		private void OnDisable()
		{
			if (PlayGamesHelperObject.instance == this)
			{
				PlayGamesHelperObject.instance = null;
			}
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x000C670C File Offset: 0x000C490C
		public static void RunOnGameThread(Action action)
		{
			if (PlayGamesHelperObject.sIsDummy)
			{
				return;
			}
			List<Action> obj = PlayGamesHelperObject.sQueue;
			lock (obj)
			{
				PlayGamesHelperObject.sQueue.Add(action);
				PlayGamesHelperObject.sQueueEmpty = false;
			}
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x000C676C File Offset: 0x000C496C
		private void Update()
		{
			if (PlayGamesHelperObject.sIsDummy)
			{
				return;
			}
			if (PlayGamesHelperObject.sQueueEmpty)
			{
				return;
			}
			List<Action> list = new List<Action>();
			List<Action> obj = PlayGamesHelperObject.sQueue;
			lock (obj)
			{
				foreach (Action item in PlayGamesHelperObject.sQueue)
				{
					list.Add(item);
				}
				PlayGamesHelperObject.sQueue.Clear();
				PlayGamesHelperObject.sQueueEmpty = true;
			}
			foreach (Action action in list)
			{
				action();
			}
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000C6884 File Offset: 0x000C4A84
		private void OnApplicationFocus(bool focused)
		{
			Logger.d("PlayGamesHelperObject.OnApplicationFocus " + focused);
			if (PlayGamesHelperObject.sFocusCallback != null)
			{
				PlayGamesHelperObject.sFocusCallback(focused);
			}
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x000C68BC File Offset: 0x000C4ABC
		private void OnApplicationPause(bool paused)
		{
			Logger.d("PlayGamesHelperObject.OnApplicationPause " + paused);
			if (PlayGamesHelperObject.sPauseCallback != null)
			{
				PlayGamesHelperObject.sPauseCallback(paused);
			}
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x000C68F4 File Offset: 0x000C4AF4
		public static void SetFocusCallback(Action<bool> callback)
		{
			PlayGamesHelperObject.sFocusCallback = callback;
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x000C68FC File Offset: 0x000C4AFC
		public static void SetPauseCallback(Action<bool> callback)
		{
			PlayGamesHelperObject.sPauseCallback = callback;
		}

		// Token: 0x04001E0D RID: 7693
		private static PlayGamesHelperObject instance = null;

		// Token: 0x04001E0E RID: 7694
		private static bool sIsDummy = false;

		// Token: 0x04001E0F RID: 7695
		private static List<Action> sQueue = new List<Action>();

		// Token: 0x04001E10 RID: 7696
		private static volatile bool sQueueEmpty = true;

		// Token: 0x04001E11 RID: 7697
		private static Action<bool> sPauseCallback = null;

		// Token: 0x04001E12 RID: 7698
		private static Action<bool> sFocusCallback = null;
	}
}
