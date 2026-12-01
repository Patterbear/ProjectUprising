using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D0 RID: 720
[Serializable]
public class DialogueActionContainer
{
	// Token: 0x1700035B RID: 859
	// (get) Token: 0x0600181A RID: 6170 RVA: 0x000A8370 File Offset: 0x000A6570
	// (set) Token: 0x0600181B RID: 6171 RVA: 0x000A8378 File Offset: 0x000A6578
	public bool isScriptableExpanded { get; set; }

	// Token: 0x0600181C RID: 6172 RVA: 0x000A8384 File Offset: 0x000A6584
	public void StartExecute()
	{
		this.TryStartExecute();
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x000A838C File Offset: 0x000A658C
	public void Update()
	{
		this.TryStartExecute();
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			if (this.dialogueActions[i] != null && this.dialogueActions[i].IsExecuting())
			{
				this.dialogueActions[i].Update();
			}
		}
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x000A83FC File Offset: 0x000A65FC
	public void StopExecute()
	{
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			if (this.dialogueActions[i] != null)
			{
				this.dialogueActions[i].StopExecute();
			}
		}
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x000A8450 File Offset: 0x000A6650
	public bool HaveAllActionsExecuted()
	{
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			if (null != this.dialogueActions[i] && !this.dialogueActions[i].IsExecuting())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x000A84AC File Offset: 0x000A66AC
	public void StartExecuteAndStopExecute()
	{
		this.StartExecute();
		this.StopExecute();
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x000A84BC File Offset: 0x000A66BC
	public bool ContainsScriptableAction<T>() where T : DialogueActionBase
	{
		return null != this.dialogueActions.Find((DialogueActionBase comp) => comp is T);
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x000A84DC File Offset: 0x000A66DC
	public void ForEachScriptableType<T>(Action<T> Func) where T : DialogueActionBase
	{
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			T t = this.dialogueActions[i] as T;
			if (null != t)
			{
				Func(t);
			}
		}
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x000A8534 File Offset: 0x000A6734
	public bool HasActionType(Type t)
	{
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			DialogueActionBase dialogueActionBase = this.dialogueActions[i];
			if (dialogueActionBase != null && dialogueActionBase.GetType() == t)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x000A8588 File Offset: 0x000A6788
	public void GetCharactersInDialogueActionOfType<T>(HashSet<CharacterModel> charactersOut) where T : DialogueActionBase
	{
		if (this.ContainsScriptableAction<T>())
		{
			this.ForEachScriptableType<T>(delegate(T actions)
			{
				actions.CharactersUsed(charactersOut);
			});
		}
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x000A85C0 File Offset: 0x000A67C0
	public void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
		if (this.ContainsScriptableAction<DialogueActionHeadLookAt>())
		{
			this.GetCharactersInDialogueActionOfType<DialogueActionHeadLookAt>(charactersOut);
		}
		if (this.ContainsScriptableAction<DialogueActionAnimation>())
		{
			this.GetCharactersInDialogueActionOfType<DialogueActionAnimation>(charactersOut);
		}
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x000A85F4 File Offset: 0x000A67F4
	public void AddDefaultActions()
	{
		if (!this.HasActionType(typeof(DialogueActionUtterance)))
		{
			DialogueActionUtterance dialogueActionUtterance = (DialogueActionUtterance)ScriptableObject.CreateInstance(typeof(DialogueActionUtterance));
			DialogueActionUtterance.UtteranceSequence utterance = dialogueActionUtterance.utterance;
			utterance.characterSpeaking = null;
			utterance.soundToPlay = FusionAudio.eDialogueEvent.DLG_Blank;
			this.dialogueActions.Add(dialogueActionUtterance);
		}
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x000A8650 File Offset: 0x000A6850
	private void TryStartExecute()
	{
		for (int i = 0; i < this.dialogueActions.Count; i++)
		{
			if (this.dialogueActions[i] != null)
			{
				if (!this.dialogueActions[i].IsExecuting())
				{
					this.dialogueActions[i].StartExecute();
				}
				if (this.dialogueActions[i].IsStallingExecution())
				{
					return;
				}
			}
		}
	}

	// Token: 0x04001372 RID: 4978
	public List<DialogueActionBase> dialogueActions = new List<DialogueActionBase>();
}
