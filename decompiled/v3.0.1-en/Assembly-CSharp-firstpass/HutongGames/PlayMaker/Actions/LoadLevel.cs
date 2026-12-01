using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FB RID: 2043
	[Tooltip("Loads a Level by Name. NOTE: Before you can load a level, you have to add it to the list of levels defined in File->Build Settings...")]
	[ActionCategory(ActionCategory.Level)]
	public class LoadLevel : FsmStateAction
	{
		// Token: 0x06003682 RID: 13954 RVA: 0x000E7A70 File Offset: 0x000E5C70
		public override void Reset()
		{
			this.levelName = string.Empty;
			this.additive = false;
			this.async = false;
			this.loadedEvent = null;
			this.dontDestroyOnLoad = false;
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x000E7AA4 File Offset: 0x000E5CA4
		public override void OnEnter()
		{
			if (this.dontDestroyOnLoad.Value)
			{
				Transform root = base.Owner.transform.root;
				UnityEngine.Object.DontDestroyOnLoad(root.gameObject);
			}
			if (this.additive)
			{
				if (this.async)
				{
					this.asyncOperation = SceneManager.LoadSceneAsync(this.levelName.Value, LoadSceneMode.Additive);
					Debug.Log("LoadLevelAdditiveAsyc: " + this.levelName.Value);
					return;
				}
				SceneManager.LoadScene(this.levelName.Value, LoadSceneMode.Additive);
				Debug.Log("LoadLevelAdditive: " + this.levelName.Value);
			}
			else
			{
				if (this.async)
				{
					this.asyncOperation = SceneManager.LoadSceneAsync(this.levelName.Value);
					Debug.Log("LoadLevelAsync: " + this.levelName.Value);
					return;
				}
				SceneManager.LoadScene(this.levelName.Value);
				Debug.Log("LoadLevel: " + this.levelName.Value);
			}
			this.Log("LOAD COMPLETE");
			base.Fsm.Event(this.loadedEvent);
			base.Finish();
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x000E7BE0 File Offset: 0x000E5DE0
		public override void OnUpdate()
		{
			if (this.asyncOperation.isDone)
			{
				base.Fsm.Event(this.loadedEvent);
				base.Finish();
			}
		}

		// Token: 0x040024E3 RID: 9443
		[RequiredField]
		[Tooltip("The name of the level to load. NOTE: Must be in the list of levels defined in File->Build Settings... ")]
		public FsmString levelName;

		// Token: 0x040024E4 RID: 9444
		[Tooltip("Load the level additively, keeping the current scene.")]
		public bool additive;

		// Token: 0x040024E5 RID: 9445
		[Tooltip("Load the level asynchronously in the background.")]
		public bool async;

		// Token: 0x040024E6 RID: 9446
		[Tooltip("Event to send when the level has loaded. NOTE: This only makes sense if the FSM is still in the scene!")]
		public FsmEvent loadedEvent;

		// Token: 0x040024E7 RID: 9447
		[Tooltip("Keep this GameObject in the new level. NOTE: The GameObject and components is disabled then enabled on load; uncheck Reset On Disable to keep the active state.")]
		public FsmBool dontDestroyOnLoad;

		// Token: 0x040024E8 RID: 9448
		private AsyncOperation asyncOperation;
	}
}
