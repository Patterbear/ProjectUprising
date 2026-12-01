using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200096B RID: 2411
public class DialogueHUDLogic : FusionScreenUI
{
	// Token: 0x17000C03 RID: 3075
	// (get) Token: 0x060048A2 RID: 18594 RVA: 0x00176684 File Offset: 0x00174884
	public static DialogueHUDLogic HudLogic
	{
		get
		{
			return DialogueHUDLogic._interactionHud;
		}
	}

	// Token: 0x17000C04 RID: 3076
	// (get) Token: 0x060048A3 RID: 18595 RVA: 0x0017668C File Offset: 0x0017488C
	// (set) Token: 0x060048A4 RID: 18596 RVA: 0x00176694 File Offset: 0x00174894
	public bool DontHideOtherUI { get; set; }

	// Token: 0x17000C05 RID: 3077
	// (get) Token: 0x060048A5 RID: 18597 RVA: 0x001766A0 File Offset: 0x001748A0
	public override bool IsFullscreen
	{
		get
		{
			return !this.DontHideOtherUI;
		}
	}

	// Token: 0x17000C06 RID: 3078
	// (get) Token: 0x060048A6 RID: 18598 RVA: 0x001766AC File Offset: 0x001748AC
	public override bool AutoOpenWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C07 RID: 3079
	// (get) Token: 0x060048A7 RID: 18599 RVA: 0x001766B0 File Offset: 0x001748B0
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C08 RID: 3080
	// (get) Token: 0x060048A8 RID: 18600 RVA: 0x001766B4 File Offset: 0x001748B4
	public override bool RenderWorldWhileFullscreen
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000C09 RID: 3081
	// (get) Token: 0x060048A9 RID: 18601 RVA: 0x001766B8 File Offset: 0x001748B8
	public override float BackgroundUIFadeTime
	{
		get
		{
			if (this.DontHideOtherUI)
			{
				return 0f;
			}
			return 1f;
		}
	}

	// Token: 0x060048AA RID: 18602 RVA: 0x001766D0 File Offset: 0x001748D0
	public static void CreateDialogueHUD()
	{
		if (null == DialogueHUDLogic._interactionHud)
		{
			UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_DialogueBubble_Container", UIHierarchyHelper.eUIType.NewPanel, null, true);
		}
	}

	// Token: 0x060048AB RID: 18603 RVA: 0x00176708 File Offset: 0x00174908
	public static void DestroyDialogueHUD()
	{
		if (null != DialogueHUDLogic._interactionHud)
		{
			UnityEngine.Object.Destroy(DialogueHUDLogic._interactionHud.gameObject);
		}
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x0017672C File Offset: 0x0017492C
	public void OnEnable()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		Dialogue.AddStartCallback(new Dialogue.InteractionStartDelegate(this.OnInteractionStart));
		this.DeactivateImediate();
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x00176768 File Offset: 0x00174968
	public void OnDisable()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		Dialogue.RemoveStartCallback(new Dialogue.InteractionStartDelegate(this.OnInteractionStart));
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x00176794 File Offset: 0x00174994
	public bool IsOnUIStack()
	{
		return this.numTimesAddedToUIStack > 0;
	}

	// Token: 0x060048AF RID: 18607 RVA: 0x001767A0 File Offset: 0x001749A0
	public override IEnumerator OnOpened()
	{
		this.numTimesAddedToUIStack++;
		NGUITools.SetActive(base.gameObject, true);
		return base.OnOpened();
	}

	// Token: 0x060048B0 RID: 18608 RVA: 0x001767D0 File Offset: 0x001749D0
	public override IEnumerator OnClosed()
	{
		this.numTimesAddedToUIStack--;
		NGUITools.SetActive(base.gameObject, false);
		yield break;
	}

	// Token: 0x060048B1 RID: 18609 RVA: 0x001767EC File Offset: 0x001749EC
	public void Update()
	{
		Interaction activeInteraction = Dialogue.GetActiveInteraction();
		if (activeInteraction == null)
		{
			return;
		}
		if (null != PlayerCameraComponent.Instance)
		{
			PlayerCameraComponent.Instance.SetTargetParallaxEffectMagnifierForFrame(0f);
		}
		if (this._doRefreshPanel)
		{
			this._uiPanel.Refresh();
			this._doRefreshPanel = false;
		}
		if (!this._hasStarted)
		{
			this._hasStarted = true;
			activeInteraction.Start(new Interaction.DialogueAdvanceDelegate(this.Advance));
		}
		activeInteraction.Update();
		if (this._currentPoint == null)
		{
			return;
		}
		if (this.AreAllComponentsCached())
		{
			if (this._waitingToContinueDialogue && Interaction.CanDialogueContinue(this._currentPoint.actions))
			{
				this._waitingToContinueDialogue = false;
				this.SetUpNewConversation(this._currentPoint);
			}
			if (!this._waitingToContinueDialogue)
			{
				Vector3 zero = Vector3.zero;
				Quaternion identity = Quaternion.identity;
				float latestBehaviorFieldOfView = 0f;
				this.GetLatestCameraTransform(this._currentPoint, ref zero, ref identity, ref latestBehaviorFieldOfView);
				this.PositionBubbleTailHorizontally(this._currentPoint, zero, identity, latestBehaviorFieldOfView);
			}
		}
		else
		{
			Debug.LogWarning("areallcomponents cached not (If Dialog isn't working do not ignore me)");
		}
		activeInteraction.TryRaiseDialogueEvent();
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x0017690C File Offset: 0x00174B0C
	public void SetFixedTailTarget(Vector3 target)
	{
		this._fixedTailTarget = new Vector3?(target);
	}

	// Token: 0x060048B3 RID: 18611 RVA: 0x0017691C File Offset: 0x00174B1C
	public void OnForgroundScreenBlockerClicked()
	{
		Interaction activeInteraction = Dialogue.GetActiveInteraction();
		if (activeInteraction == null)
		{
			Debug.LogError("DialogueHUDLogic.OnForgroundScreenBlockerClicked() : There is no active interaction");
		}
		else if (!this._waitingToContinueDialogue && this._hasStarted && activeInteraction.IsTapToProgress())
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_DLGNext, true);
			activeInteraction.StepInteraction(true);
		}
	}

	// Token: 0x060048B4 RID: 18612 RVA: 0x00176978 File Offset: 0x00174B78
	protected override void OnDestroy()
	{
		base.OnDestroy();
		DialogueHUDLogic._interactionHud = null;
	}

	// Token: 0x060048B5 RID: 18613 RVA: 0x00176988 File Offset: 0x00174B88
	private void Awake()
	{
		DialogueHUDLogic._interactionHud = this;
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x00176990 File Offset: 0x00174B90
	private bool IsPointInLeftThirdOfScreenWidth(Vector3 screenPoint)
	{
		return screenPoint.x < this.CalculateOneThirdOfScreenWidth();
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x001769A4 File Offset: 0x00174BA4
	private bool IsPointInRightThirdOfScreenWidth(Vector3 screenPoint)
	{
		return screenPoint.x > 2f * this.CalculateOneThirdOfScreenWidth();
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x001769BC File Offset: 0x00174BBC
	private float CalculateOneThirdOfScreenWidth()
	{
		float num = (float)Screen.width;
		return num / 3f;
	}

	// Token: 0x060048B9 RID: 18617 RVA: 0x001769DC File Offset: 0x00174BDC
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnForgroundScreenBlockerClicked();
	}

	// Token: 0x060048BA RID: 18618 RVA: 0x001769EC File Offset: 0x00174BEC
	private void PositionBubbleHorizontally(Dialogue.DialogueData.DialoguePoint conversationPoint, Vector3 latestBehaviorPosition, Quaternion latestBehaviorRotation, float latestBehaviorFieldOfView)
	{
		if (conversationPoint.IsPIPScreenRequired())
		{
			return;
		}
		GameObject gameObject = CharacterComponent.FindCharacter(conversationPoint.caller, SpawnerLocationComponent.eConversationTag.None);
		if (null != gameObject && null != UICamera.mainCamera && null != Camera.main)
		{
			Vector3 screenPoint = this.WorldToScreenPoint(gameObject.transform.position, latestBehaviorPosition, latestBehaviorRotation, latestBehaviorFieldOfView, Camera.main);
			if (this.IsPointInLeftThirdOfScreenWidth(screenPoint))
			{
				this.mainBubble.bubbleContainer.transform.localPosition = new Vector3(-250f, 0f, 0f);
			}
			else if (this.IsPointInRightThirdOfScreenWidth(screenPoint))
			{
				this.mainBubble.bubbleContainer.transform.localPosition = new Vector3(250f, 0f, 0f);
			}
			else
			{
				this.mainBubble.bubbleContainer.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x060048BB RID: 18619 RVA: 0x00176AE8 File Offset: 0x00174CE8
	private void PositionBubbleTailHorizontally(Dialogue.DialogueData.DialoguePoint conversationPoint, Vector3 latestBehaviorPosition, Quaternion latestBehaviorRotation, float latestBehaviorFieldOfView)
	{
		if (conversationPoint.IsPIPScreenRequired())
		{
			return;
		}
		GameObject gameObject = CharacterComponent.FindCharacter(conversationPoint.caller, SpawnerLocationComponent.eConversationTag.None);
		Vector3 worldPos = Vector3.zero;
		Vector3? fixedTailTarget = this._fixedTailTarget;
		if (fixedTailTarget != null)
		{
			Camera mainCamera = UICamera.mainCamera;
			Vector3? fixedTailTarget2 = this._fixedTailTarget;
			worldPos = mainCamera.ScreenToWorldPoint(fixedTailTarget2.Value);
			worldPos.z = 0f;
		}
		else if (null != gameObject && null != UICamera.mainCamera && null != Camera.main)
		{
			Vector3 position = this.WorldToScreenPoint(gameObject.transform.position, latestBehaviorPosition, latestBehaviorRotation, latestBehaviorFieldOfView, Camera.main);
			worldPos = UICamera.mainCamera.ScreenToWorldPoint(position);
			worldPos.z = 0f;
		}
		this.PositionSpeechBubbleTailFromWorldPoint(worldPos);
		this.PositionThoughtBubbleTailFromWorldPoint(worldPos);
	}

	// Token: 0x060048BC RID: 18620 RVA: 0x00176BC0 File Offset: 0x00174DC0
	private Vector3 WorldToScreenPoint(Vector3 point, Vector3 cameraPosition, Quaternion cameraRotation, float cameraFieldOfView, Camera mainCam)
	{
		Vector3 vector = Matrix4x4.TRS(cameraPosition, cameraRotation, Vector3.one).inverse.MultiplyVector(point - cameraPosition);
		if (vector.z >= mainCam.nearClipPlane)
		{
			float num = Mathf.Tan(cameraFieldOfView * 0.5f * 0.017453292f) * mainCam.nearClipPlane;
			Vector3 vector2 = new Vector3(0f, vector.y, vector.z);
			vector2.Normalize();
			float f = Mathf.Acos(vector2.z);
			float num2 = Mathf.Tan(f) * mainCam.nearClipPlane;
			float num3 = num2 / num;
			float num4 = 0.5f * (float)Screen.height;
			float y = num4 + ((vector2.y <= 0f) ? (-(num3 * num4)) : (num3 * num4));
			Vector3 vector3 = new Vector3(vector.x, 0f, vector.z);
			vector3.Normalize();
			f = Mathf.Acos(vector3.z);
			float num5 = Mathf.Tan(f) * mainCam.nearClipPlane;
			float num6 = num * mainCam.aspect;
			float num7 = num5 / num6;
			float num8 = 0.5f * (float)Screen.width;
			float x = num8 + ((vector3.x <= 0f) ? (-(num7 * num8)) : (num7 * num8));
			return new Vector3(x, y, vector.z);
		}
		return new Vector3((float)Screen.width * 2f, (float)Screen.height * 2f, vector.z);
	}

	// Token: 0x060048BD RID: 18621 RVA: 0x00176D58 File Offset: 0x00174F58
	private void PositionSpeechBubbleTailFromWorldPoint(Vector3 worldPos)
	{
		this.PositionTailFromWorldPoint(worldPos, this.speechTail, this._uiSpriteSpeechTail, this._initialLocalTailY);
	}

	// Token: 0x060048BE RID: 18622 RVA: 0x00176D74 File Offset: 0x00174F74
	private void PositionThoughtBubbleTailFromWorldPoint(Vector3 worldPos)
	{
		this.PositionTailFromWorldPoint(worldPos, this.thoughtTail, this._uiSpriteThoughtTail, this._initialLocalThoughtTailY);
	}

	// Token: 0x060048BF RID: 18623 RVA: 0x00176D90 File Offset: 0x00174F90
	private void PositionTailFromWorldPoint(Vector3 worldPos, GameObject tail, UISprite tailSprite, float initialY)
	{
		tail.transform.position = worldPos;
		float x = tail.transform.localPosition.x + tailSprite.localSize.x * 0.5f;
		this.PositionTailLocally(tail, new Vector3(x, initialY, tail.transform.localPosition.z));
	}

	// Token: 0x060048C0 RID: 18624 RVA: 0x00176DF4 File Offset: 0x00174FF4
	private void PositionTailLocally(GameObject tail, Vector3 localPosition)
	{
		float num = this.CalculateMainBubbleMaxXExtent();
		float x = Mathf.Clamp(localPosition.x, -num, num);
		tail.transform.localPosition = new Vector3(x, localPosition.y, localPosition.z);
		tail.GetComponent<UISprite>().UpdateAnchors();
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x00176E44 File Offset: 0x00175044
	private float CalculateMainBubbleMaxXExtent()
	{
		return this.mainBubble.dialogueBody.localSize.x * 0.5f * 0.75f;
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x00176E78 File Offset: 0x00175078
	private DialogueHUDLogic.DialogueBubble GetCurrentBubble(Dialogue.DialogueData.DialoguePoint conversationPoint)
	{
		if (conversationPoint.IsPIPScreenRequired())
		{
			return this.PIPBubble;
		}
		if (conversationPoint.IsVoiceAnonymousScreenRequired())
		{
			return this.voiceAnonymousBubble;
		}
		return this.mainBubble;
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x00176EB0 File Offset: 0x001750B0
	private void SetCharacterName(Dialogue.DialogueData.DialoguePoint conversationPoint)
	{
		UILabel characterName = this.GetCurrentBubble(conversationPoint).characterName;
		if (null == characterName)
		{
			return;
		}
		CharacterModel caller = conversationPoint.caller;
		bool flag = Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIPAnonymous == conversationPoint.bubbleType;
		if (flag)
		{
			characterName.text = "ID_ANONYMOUS";
			return;
		}
		if (null != caller)
		{
			if (caller.isPlayer)
			{
				PlayerController playerController = PlayerManager.LocalPlayerController();
				if (GameConstants.UseCustomDialogueColors)
				{
					bool flag2 = false;
					if (playerController && playerController.ItemInventory)
					{
						DyeModel armorDye = playerController.ItemInventory.GetArmorDye();
						if (armorDye)
						{
							characterName.color = new Color(armorDye.displayColor.r, armorDye.displayColor.g, armorDye.displayColor.b, 1f);
							flag2 = true;
						}
					}
					if (!flag2)
					{
						CharacterModel localPlayerCharacterModel = GameUtils.GetLocalPlayerCharacterModel();
						if (null != localPlayerCharacterModel)
						{
							characterName.color = localPlayerCharacterModel.dialogueTextColor;
						}
					}
				}
				else
				{
					characterName.color = GameConstants.DefaultPlayerTextColor;
				}
				characterName.text = "ID_TOKEN_CHAR_NAME";
			}
			else
			{
				characterName.color = ((!GameConstants.UseCustomDialogueColors) ? caller.nameColor : caller.dialogueTextColor);
				OpportunitySpawnerComponent opportunitySpawner = OpportunitySpawnerComponent.GetOpportunitySpawner(eOpportunitySpawnLocationType.Cartel);
				if (null != opportunitySpawner && opportunitySpawner.IsMajordomoCharacter(caller))
				{
					characterName.LiteralText = opportunitySpawner.GetSpawnedMajordomoCharacterName();
				}
				else
				{
					characterName.text = caller.displayNamesLevelSpecific.GetCurrent().displayName;
				}
			}
		}
		else
		{
			characterName.text = string.Empty;
		}
		NGUITools.SetActive(characterName.gameObject, true);
	}

	// Token: 0x060048C4 RID: 18628 RVA: 0x00177064 File Offset: 0x00175264
	private bool AreAllComponentsCached()
	{
		return null != GlobalCameraData.Instance && null != this.screenBlocker && this.mainBubble.AreAllCached() && this.PIPBubble.AreAllCached() && this.voiceAnonymousBubble.AreAllCached() && null != this.arrow && null != this._uiSpriteSpeechTail && null != this.thoughtBubbleContainer && null != this._uiSpriteThoughtTail && null != this._uiPanel;
	}

	// Token: 0x060048C5 RID: 18629 RVA: 0x00177118 File Offset: 0x00175318
	private void CacheComponents()
	{
		if (null != this.speechTail)
		{
			this._uiSpriteSpeechTail = this.speechTail.GetComponent<UISprite>();
		}
		if (null != this.thoughtTail)
		{
			this._uiSpriteThoughtTail = this.thoughtTail.GetComponent<UISprite>();
		}
		this._uiPanel = base.GetComponent<UIPanel>();
	}

	// Token: 0x060048C6 RID: 18630 RVA: 0x00177178 File Offset: 0x00175378
	private void OnInteractionStart(Dialogue.DialogueData interactionContainer)
	{
		this._hasStarted = false;
		this.CacheComponents();
		if (this.AreAllComponentsCached())
		{
			this._initialLocalTailY = this.speechTail.transform.localPosition.y;
			this._initialLocalThoughtTailY = this.thoughtTail.transform.localPosition.y;
			this.DeactivateImediate();
		}
		Dialogue.GetActiveInteraction().PreStart(ref interactionContainer);
		if (null != this.screenBlocker)
		{
			NGUITools.SetActive(this.screenBlocker, true);
		}
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x00177208 File Offset: 0x00175408
	private void Advance(Dialogue.DialogueData.DialoguePoint conversation)
	{
		this._currentPoint = conversation;
		if (conversation != null && this.AreAllComponentsCached())
		{
			this.mainBubble.TweenLogic.Activate(false);
			this.PIPBubble.TweenLogic.Activate(false);
			this.voiceAnonymousBubble.TweenLogic.Activate(false);
			if (!Interaction.CanDialogueContinue(this._currentPoint.actions))
			{
				this._waitingToContinueDialogue = true;
			}
			else
			{
				this.SetUpNewConversation(conversation);
			}
		}
	}

	// Token: 0x060048C8 RID: 18632 RVA: 0x00177288 File Offset: 0x00175488
	private void DeactivateImediate()
	{
		this._fixedTailTarget = null;
		this.mainBubble.TweenLogic.DeactivateImediate();
		this.PIPBubble.TweenLogic.DeactivateImediate();
		this.voiceAnonymousBubble.TweenLogic.DeactivateImediate();
	}

	// Token: 0x060048C9 RID: 18633 RVA: 0x001772D4 File Offset: 0x001754D4
	private void SetUPPIPPortrait(Dialogue.DialogueData.DialoguePoint conversationPoint)
	{
		UITextureAsync portrait = this.GetCurrentBubble(conversationPoint).portrait;
		switch (conversationPoint.bubbleType)
		{
		case Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIP:
		case Dialogue.DialogueData.DialoguePoint.ConversationBubble.voiceAnonymous:
			NGUITools.SetActive(portrait.gameObject, true);
			portrait.enabled = true;
			if (null != conversationPoint.caller)
			{
				if (conversationPoint.bubbleType == Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIP)
				{
					portrait.LoadMainTexture(conversationPoint.caller.ResourcePIPPortraitPath);
				}
				else
				{
					portrait.LoadMainTexture(conversationPoint.caller.ResourceDreamPortraitPath);
				}
			}
			break;
		case Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIPAnonymous:
			NGUITools.SetActive(portrait.gameObject, false);
			break;
		}
	}

	// Token: 0x060048CA RID: 18634 RVA: 0x00177384 File Offset: 0x00175584
	private void SetUpNewConversation(Dialogue.DialogueData.DialoguePoint conversation)
	{
		if (conversation.actionsOnly)
		{
			return;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.DLG_common, true);
		this.mainBubble.TweenLogic.Activate(conversation.IsDefaultScreenRequired());
		this.PIPBubble.TweenLogic.Activate(conversation.IsPIPScreenRequired());
		this.voiceAnonymousBubble.TweenLogic.Activate(conversation.IsVoiceAnonymousScreenRequired());
		this.SetUPPIPPortrait(conversation);
		this.SetCharacterName(conversation);
		this.SetDialogueText(conversation);
		NGUITools.SetActive(this.mainBubble.dialogueBody.gameObject, true);
		this.ToggleThoughtAndSpeechBubbleType(conversation);
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		float latestBehaviorFieldOfView = 0f;
		this.GetLatestCameraTransform(conversation, ref zero, ref identity, ref latestBehaviorFieldOfView);
		this.PositionBubbleHorizontally(conversation, zero, identity, latestBehaviorFieldOfView);
		this.PositionBubbleTailHorizontally(conversation, zero, identity, latestBehaviorFieldOfView);
		this._doRefreshPanel = true;
	}

	// Token: 0x060048CB RID: 18635 RVA: 0x00177458 File Offset: 0x00175658
	private void SetDialogueText(Dialogue.DialogueData.DialoguePoint conversationPoint)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter == null || currentCharacter.GeneralRecord.gender == eGender.Male)
		{
			this.GetCurrentBubble(conversationPoint).dialogueBody.text = GlobalStringData.GetKeyFromCommentedKey(conversationPoint.callForMalePlayerCharacter);
		}
		else
		{
			this.GetCurrentBubble(conversationPoint).dialogueBody.text = GlobalStringData.GetKeyFromCommentedKey(conversationPoint.callForFemalePlayerCharacter);
		}
	}

	// Token: 0x060048CC RID: 18636 RVA: 0x001774D4 File Offset: 0x001756D4
	private void ToggleThoughtAndSpeechBubbleType(Dialogue.DialogueData.DialoguePoint conversation)
	{
		bool flag = conversation.bubbleType == Dialogue.DialogueData.DialoguePoint.ConversationBubble.thought;
		if (null != this.thoughtBubbleContainer)
		{
			NGUITools.SetActive(this.thoughtBubbleContainer, flag);
		}
		if (null != this.speechTail)
		{
			NGUITools.SetActive(this.speechTail, !flag);
		}
	}

	// Token: 0x060048CD RID: 18637 RVA: 0x00177534 File Offset: 0x00175734
	private void GetLatestCameraTransform(Dialogue.DialogueData.DialoguePoint conversation, ref Vector3 outPosition, ref Quaternion outRotation, ref float fieldOfView)
	{
		if (Cinematic.IsCinematicActive())
		{
			Cinematic.GetCurrentCinematicTransform(ref outPosition, ref outRotation, ref fieldOfView);
		}
		else if (PlayerCameraComponent.Instance != null)
		{
			PlayerCameraComponent.Instance.GetNewestCameraBehaviorTransform(ref outPosition, ref outRotation, ref fieldOfView);
		}
	}

	// Token: 0x04004DDE RID: 19934
	public GameObject screenBlocker;

	// Token: 0x04004DDF RID: 19935
	public GameObject bubbleCorner;

	// Token: 0x04004DE0 RID: 19936
	public GameObject arrow;

	// Token: 0x04004DE1 RID: 19937
	public GameObject speechTail;

	// Token: 0x04004DE2 RID: 19938
	public GameObject thoughtBubbleContainer;

	// Token: 0x04004DE3 RID: 19939
	public GameObject thoughtTail;

	// Token: 0x04004DE4 RID: 19940
	public DialogueHUDLogic.DialogueBubble mainBubble = default(DialogueHUDLogic.DialogueBubble);

	// Token: 0x04004DE5 RID: 19941
	public DialogueHUDLogic.DialogueBubble PIPBubble = default(DialogueHUDLogic.DialogueBubble);

	// Token: 0x04004DE6 RID: 19942
	public DialogueHUDLogic.DialogueBubble voiceAnonymousBubble = default(DialogueHUDLogic.DialogueBubble);

	// Token: 0x04004DE7 RID: 19943
	public DialogueHUDLogic.DialogueBubble loudspeakerBubble = default(DialogueHUDLogic.DialogueBubble);

	// Token: 0x04004DE8 RID: 19944
	private UISprite _uiSpriteSpeechTail;

	// Token: 0x04004DE9 RID: 19945
	private UISprite _uiSpriteThoughtTail;

	// Token: 0x04004DEA RID: 19946
	private UIPanel _uiPanel;

	// Token: 0x04004DEB RID: 19947
	private float _initialLocalTailY;

	// Token: 0x04004DEC RID: 19948
	private float _initialLocalThoughtTailY;

	// Token: 0x04004DED RID: 19949
	private bool _waitingToContinueDialogue;

	// Token: 0x04004DEE RID: 19950
	private Dialogue.DialogueData.DialoguePoint _currentPoint;

	// Token: 0x04004DEF RID: 19951
	private bool _hasStarted;

	// Token: 0x04004DF0 RID: 19952
	private bool _doRefreshPanel;

	// Token: 0x04004DF1 RID: 19953
	private int numTimesAddedToUIStack;

	// Token: 0x04004DF2 RID: 19954
	private Vector3? _fixedTailTarget;

	// Token: 0x04004DF3 RID: 19955
	private static DialogueHUDLogic _interactionHud;

	// Token: 0x0200096C RID: 2412
	[Serializable]
	public struct DialogueBubble
	{
		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060048CE RID: 18638 RVA: 0x00177578 File Offset: 0x00175778
		public DialogueHUDTweenLogic TweenLogic
		{
			get
			{
				if (this._tweenLogic == null && null != this.bubbleContainer)
				{
					this._tweenLogic = new DialogueHUDTweenLogic(this.bubbleContainer);
				}
				return this._tweenLogic;
			}
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x001775B0 File Offset: 0x001757B0
		public bool AreAllCached()
		{
			return null != this.bubbleContainer && null != this.characterName && null != this.dialogueBody;
		}

		// Token: 0x04004DF5 RID: 19957
		public GameObject bubbleContainer;

		// Token: 0x04004DF6 RID: 19958
		public UILabel characterName;

		// Token: 0x04004DF7 RID: 19959
		public UILabel dialogueBody;

		// Token: 0x04004DF8 RID: 19960
		public UITextureAsync portrait;

		// Token: 0x04004DF9 RID: 19961
		private DialogueHUDTweenLogic _tweenLogic;
	}
}
