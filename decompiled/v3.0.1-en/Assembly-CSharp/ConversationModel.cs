using System;
using EB;

// Token: 0x02000391 RID: 913
[System.Serializable]
public class ConversationModel : BaseDataModel
{
	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06002035 RID: 8245 RVA: 0x000CE9DC File Offset: 0x000CCBDC
	public bool CutsIntoFirstCamera
	{
		get
		{
			Dialogue.DialogueData.DialoguePointCamera dialoguePointCamera = null;
			Dialogue.DialogueData.DialoguePoint dialoguePoint = null;
			this.FindStartingCamera(ref dialoguePointCamera, ref dialoguePoint);
			return dialoguePointCamera != null && CameraLerp.IsCut(dialoguePointCamera.GetCameraLerp());
		}
	}

	// Token: 0x06002036 RID: 8246 RVA: 0x000CEA10 File Offset: 0x000CCC10
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x000CEA18 File Offset: 0x000CCC18
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002038 RID: 8248 RVA: 0x000CEA34 File Offset: 0x000CCC34
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002039 RID: 8249 RVA: 0x000CEA3C File Offset: 0x000CCC3C
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0600203A RID: 8250 RVA: 0x000CEA5C File Offset: 0x000CCC5C
	public override void OnCreated()
	{
		this.isBark = this.dialogueData.isDuringGameplay;
	}

	// Token: 0x0600203B RID: 8251 RVA: 0x000CEA70 File Offset: 0x000CCC70
	public void FindStartingCamera(ref Dialogue.DialogueData.DialoguePointCamera outStartingCamera, ref Dialogue.DialogueData.DialoguePoint outStartingCameraDialoguePoint)
	{
		outStartingCamera = null;
		outStartingCameraDialoguePoint = null;
		if (this.dialogueData.dialoguePoints.Count > 0)
		{
			Dialogue.DialogueData.DialoguePointCamera startingCamera = null;
			Dialogue.DialogueData.DialoguePoint dialoguePoint = this.dialogueData.dialoguePoints[0];
			dialoguePoint.actions.ForEachScriptableType<DialogueActionCamera>(delegate(DialogueActionCamera cam)
			{
				if (startingCamera == null)
				{
					startingCamera = cam.camera;
				}
			});
			if (startingCamera != null)
			{
				outStartingCamera = startingCamera;
				outStartingCameraDialoguePoint = dialoguePoint;
			}
		}
	}

	// Token: 0x0600203C RID: 8252 RVA: 0x000CEAE8 File Offset: 0x000CCCE8
	public bool ContainsNonBlankAudio()
	{
		bool flag = false;
		for (int i = 0; i < this.dialogueData.dialoguePoints.Count; i++)
		{
			Dialogue.DialogueData.DialoguePoint dialoguePoint = this.dialogueData.dialoguePoints[i];
			for (int j = 0; j < dialoguePoint.actions.dialogueActions.Count; j++)
			{
				DialogueActionUtterance dialogueActionUtterance = dialoguePoint.actions.dialogueActions[j] as DialogueActionUtterance;
				if (dialogueActionUtterance != null)
				{
					FusionAudio.eDialogueEvent soundToPlay = dialogueActionUtterance.utterance.soundToPlay;
					if (soundToPlay != FusionAudio.eDialogueEvent.DLG_Blank && soundToPlay != FusionAudio.eDialogueEvent.None)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	// Token: 0x0600203D RID: 8253 RVA: 0x000CEBA4 File Offset: 0x000CCDA4
	public string GetAudioPrefabName()
	{
		return string.Format("{0}{1}", "DLG_", this.internalName.Replace("/", "_").Replace(".", "-"));
	}

	// Token: 0x0600203E RID: 8254 RVA: 0x000CEBE8 File Offset: 0x000CCDE8
	public string GetAudioPrefabAssetPath()
	{
		Language localizationLanguage = Localizer.GetLocalizationLanguage();
		string text = Localizer.GetLanguageCode(localizationLanguage).Substring(0, 2);
		return string.Format("{0}{1}/{2}{3}", new object[]
		{
			"Assets/Bundles/Audio/Dialog/",
			text,
			"DLG_",
			this.internalName.Replace("/", "_").Replace(".", "-")
		});
	}

	// Token: 0x0600203F RID: 8255 RVA: 0x000CEC58 File Offset: 0x000CCE58
	public static string GetAudioScenePos(char separator = '/')
	{
		return string.Format("Audio{0}Dialog", separator);
	}

	// Token: 0x06002040 RID: 8256 RVA: 0x000CEC6C File Offset: 0x000CCE6C
	public override void Preload()
	{
		base.Preload();
		this.dialogueData.Preload();
	}

	// Token: 0x04001889 RID: 6281
	[Parameter("Internal Name", "")]
	[ServerData]
	public string internalName = "New_Conversation";

	// Token: 0x0400188A RID: 6282
	public Dialogue.DialogueData dialogueData = new Dialogue.DialogueData();

	// Token: 0x0400188B RID: 6283
	public bool isBark;

	// Token: 0x0400188C RID: 6284
	[ServerData]
	public int id;

	// Token: 0x0400188D RID: 6285
	public int num;
}
