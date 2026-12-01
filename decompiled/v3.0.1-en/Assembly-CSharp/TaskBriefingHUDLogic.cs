using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AB4 RID: 2740
public class TaskBriefingHUDLogic : UIModalWindow
{
	// Token: 0x0600542E RID: 21550 RVA: 0x001B2948 File Offset: 0x001B0B48
	private void ShowBriefing()
	{
		base.StartCoroutine(this.ShowBriefingCoroutine());
	}

	// Token: 0x0600542F RID: 21551 RVA: 0x001B2958 File Offset: 0x001B0B58
	public static void StartTaskBriefing(TaskBase task)
	{
		TaskBriefingHUDLogic taskBriefingHUD = TaskBriefingHUDLogic.GetTaskBriefingHUD();
		taskBriefingHUD._taskBase = task;
		taskBriefingHUD.ShowBriefing();
	}

	// Token: 0x06005430 RID: 21552 RVA: 0x001B2978 File Offset: 0x001B0B78
	public void PlayKickOffDialog()
	{
		if (this._taskBase != null && !string.IsNullOrEmpty(this._taskBase.KickOffDialogue))
		{
			ConversationModel dialogue = StoryManager.GetDialogue(this._taskBase.KickOffDialogue);
			if (null != dialogue)
			{
				EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnKickOffDialogueEvent), 0);
				Dialogue.Play(dialogue);
				return;
			}
		}
		Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(QuestDifficulty.QuestDifficultyType.Hard), "false"));
	}

	// Token: 0x06005431 RID: 21553 RVA: 0x001B2A04 File Offset: 0x001B0C04
	private IEnumerator ShowBriefingCoroutine()
	{
		if (this._taskBase != null)
		{
			while (global::PlayerManager.LocalPlayerController() == null || !global::PlayerManager.LocalPlayerController().GetInteractEnabled())
			{
				yield return null;
			}
			UIModalModel model = new UIModalModel();
			model.hasTextBodyBeenPreLocalized = true;
			model.hasTextTitleBeenPreLocalized = true;
			model.textBody = this._taskBase.Briefing;
			if (this._taskBase.Objective.type == QuestObjective.eType.TalkTo && this._taskBase.Objective.QuestGiver.Type == QuestGiver.eType.Character)
			{
				CharacterModel npc = CharacterCatalog.Instance.GetModel(this._taskBase.Objective.QuestGiver.CharacterName);
				this.dungeonImage.LoadMainTexture(npc.ResourcePortraitPath);
				model.textTitle = npc.displayNamesLevelSpecific.GetCurrent().displayName;
			}
			else
			{
				int dungeonID = this._taskBase.GetDungeonIdForDifficulty(null);
				this._dungeon = ((dungeonID == 0) ? null : DungeonCatalog.Instance.GetModel(dungeonID));
				if (null != this._dungeon)
				{
					model.textTitle = this._dungeon.displayName;
					this.dungeonImage.LoadMainTexture(this._dungeon.DungeonAvailableTexturePath);
				}
			}
			NGUITools.SetActive(base.gameObject, true);
			UIModalModel uimodalModel = model;
			uimodalModel.action = (UIModalModel.OnButtonClick)Delegate.Combine(uimodalModel.action, new UIModalModel.OnButtonClick(this.OnAccepted));
			model.Show(this);
		}
		yield break;
	}

	// Token: 0x06005432 RID: 21554 RVA: 0x001B2A20 File Offset: 0x001B0C20
	private void OnAccepted(eModalButtons button)
	{
		UIModalModel model = this._model;
		model.action = (UIModalModel.OnButtonClick)Delegate.Remove(model.action, new UIModalModel.OnButtonClick(this.OnAccepted));
		if (button == eModalButtons.Accept)
		{
			this.PlayKickOffDialog();
		}
	}

	// Token: 0x06005433 RID: 21555 RVA: 0x001B2A70 File Offset: 0x001B0C70
	private void OnKickOffDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnKickOffDialogueEvent));
			Coroutines.Run(StoryLog.Instance.AcceptTask(this._taskBase, new QuestDifficulty.QuestDifficultyType?(QuestDifficulty.QuestDifficultyType.Hard), "false"));
		}
	}

	// Token: 0x06005434 RID: 21556 RVA: 0x001B2AC0 File Offset: 0x001B0CC0
	private static TaskBriefingHUDLogic GetTaskBriefingHUD()
	{
		if (null == TaskBriefingHUDLogic._taskBriefingHud)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(GlobalStoryData.Instance.taskBriefingUI.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, null, false);
			if (null != gameObject)
			{
				TaskBriefingHUDLogic._taskBriefingHud = gameObject.GetComponent<TaskBriefingHUDLogic>();
			}
		}
		return TaskBriefingHUDLogic._taskBriefingHud;
	}

	// Token: 0x040058DB RID: 22747
	public UITextureAsync dungeonImage;

	// Token: 0x040058DC RID: 22748
	private TaskBase _taskBase;

	// Token: 0x040058DD RID: 22749
	private DungeonModel _dungeon;

	// Token: 0x040058DE RID: 22750
	private static TaskBriefingHUDLogic _taskBriefingHud;
}
