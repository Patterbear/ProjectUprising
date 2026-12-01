using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020004BE RID: 1214
public class StoryManager
{
	// Token: 0x060027A4 RID: 10148 RVA: 0x000EBFB8 File Offset: 0x000EA1B8
	private StoryManager()
	{
		StoryQuestGiverManager.Create();
		ServerConditionTests.Create();
		StoryLog.Create();
		StoryTaskMonitor.Create();
		this.RegisterForGameCallbacks();
	}

	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x060027A6 RID: 10150 RVA: 0x000EBFF8 File Offset: 0x000EA1F8
	public static StoryManager Instance
	{
		get
		{
			return StoryManager.Create();
		}
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x000EC000 File Offset: 0x000EA200
	public static StoryManager Create()
	{
		if (StoryManager._instance == null)
		{
			StoryManager._instance = new StoryManager();
		}
		return StoryManager._instance;
	}

	// Token: 0x060027A8 RID: 10152 RVA: 0x000EC01C File Offset: 0x000EA21C
	public static ConversationModel GetDialogue(string IdString)
	{
		return string.IsNullOrEmpty(IdString) ? null : ConversationCatalog.Instance.GetModel(IdString);
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x000EC03C File Offset: 0x000EA23C
	private void OnInteractEvent(OnInteractEvent evt)
	{
		if (!global::PlayerManager.IsLocalPlayer(evt.player))
		{
			return;
		}
		QuestGiver questGiver = StoryDataInterface.FindQuestGiverData(evt.interactable);
		if (null == questGiver)
		{
			return;
		}
		evt.Use();
		Coroutines.Run(this.OnInteractwithQuestGiver(questGiver));
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x000EC088 File Offset: 0x000EA288
	private IEnumerator OnInteractwithQuestGiver(QuestGiver questGiverData)
	{
		yield return Coroutines.Run(StoryTaskMonitor.Instance.OnPlayerInteractWithQuestGiver(questGiverData));
		if (!LoginListenerFusion.IsLoggedIn)
		{
			yield break;
		}
		StoryQuestGiverManager.Instance.OnPlayerInteractWithQuestGiver(questGiverData);
		yield break;
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x000EC0AC File Offset: 0x000EA2AC
	private void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 2);
	}

	// Token: 0x04003192 RID: 12690
	public StoryUIManager UIManager = new StoryUIManager();

	// Token: 0x04003193 RID: 12691
	private static StoryManager _instance;
}
