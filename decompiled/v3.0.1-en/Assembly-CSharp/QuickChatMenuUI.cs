using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000947 RID: 2375
public class QuickChatMenuUI : MonoBehaviour
{
	// Token: 0x060047BC RID: 18364 RVA: 0x00171FBC File Offset: 0x001701BC
	public void OnEnable()
	{
		this._chatManager = Hub.Instance.GetManager<FusionChatManager>();
		Camera mainCamera = UICamera.mainCamera;
		this.inputBlocker.transform.position = mainCamera.ScreenToWorldPoint(new Vector3((float)mainCamera.pixelWidth / 2f, (float)mainCamera.pixelHeight / 2f, 0f));
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x060047BD RID: 18365 RVA: 0x00172030 File Offset: 0x00170230
	public void OnDisable()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x060047BE RID: 18366 RVA: 0x00172048 File Offset: 0x00170248
	public void OnQuickChat(GameObject test)
	{
		UILabel component = test.transform.Find("Label").GetComponent<UILabel>();
		this._chatManager.SpeakToParty(component.text);
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			PlayerController playerController = global::PlayerManager.LocalPlayerController();
			if (playerController != null)
			{
				playerController.ShowChatIcon();
				if (this._iconSecondsRemaining <= 0f)
				{
					this._iconSecondsRemaining = 3f;
					GameEngine.Instance.StartCoroutine(this.WaitToHideChat(playerController));
				}
				else
				{
					this._iconSecondsRemaining += 3f;
				}
			}
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x060047BF RID: 18367 RVA: 0x001720F4 File Offset: 0x001702F4
	public IEnumerator WaitToHideChat(PlayerController playerController)
	{
		while (this._iconSecondsRemaining > 0f)
		{
			this._iconSecondsRemaining -= Time.deltaTime;
			yield return null;
		}
		if (playerController != null)
		{
			playerController.HideChatIcon();
		}
		yield break;
	}

	// Token: 0x060047C0 RID: 18368 RVA: 0x00172120 File Offset: 0x00170320
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.gameObject.SetActive(false);
	}

	// Token: 0x04004D0E RID: 19726
	public GameObject inputBlocker;

	// Token: 0x04004D0F RID: 19727
	private FusionChatManager _chatManager;

	// Token: 0x04004D10 RID: 19728
	private float _iconSecondsRemaining;
}
