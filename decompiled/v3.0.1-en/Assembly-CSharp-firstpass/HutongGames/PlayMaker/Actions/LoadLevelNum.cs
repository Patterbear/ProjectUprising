using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FC RID: 2044
	[ActionCategory(ActionCategory.Level)]
	[Tooltip("Loads a Level by Index number. Before you can load a level, you have to add it to the list of levels defined in File->Build Settings...")]
	public class LoadLevelNum : FsmStateAction
	{
		// Token: 0x06003686 RID: 13958 RVA: 0x000E7C14 File Offset: 0x000E5E14
		public override void Reset()
		{
			this.levelIndex = null;
			this.additive = false;
			this.loadedEvent = null;
			this.dontDestroyOnLoad = false;
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x000E7C38 File Offset: 0x000E5E38
		public override void OnEnter()
		{
			if (this.dontDestroyOnLoad.Value)
			{
				Transform root = base.Owner.transform.root;
				UnityEngine.Object.DontDestroyOnLoad(root.gameObject);
			}
			if (this.additive)
			{
				SceneManager.LoadScene(this.levelIndex.Value, LoadSceneMode.Additive);
			}
			else
			{
				SceneManager.LoadScene(this.levelIndex.Value);
			}
			base.Fsm.Event(this.loadedEvent);
			base.Finish();
		}

		// Token: 0x040024E9 RID: 9449
		[Tooltip("The level index in File->Build Settings")]
		[RequiredField]
		public FsmInt levelIndex;

		// Token: 0x040024EA RID: 9450
		[Tooltip("Load the level additively, keeping the current scene.")]
		public bool additive;

		// Token: 0x040024EB RID: 9451
		[Tooltip("Event to send after the level is loaded.")]
		public FsmEvent loadedEvent;

		// Token: 0x040024EC RID: 9452
		[Tooltip("Keep this GameObject in the new level. NOTE: The GameObject and components is disabled then enabled on load; uncheck Reset On Disable to keep the active state.")]
		public FsmBool dontDestroyOnLoad;
	}
}
