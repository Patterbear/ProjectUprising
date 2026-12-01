using System;
using UnityEngine;

// Token: 0x0200068C RID: 1676
public class GCMReceiver : MonoBehaviour
{
	// Token: 0x06002E2C RID: 11820 RVA: 0x000C3F54 File Offset: 0x000C2154
	private void Awake()
	{
		Debug.Log("Initializing GCMReceiver Object!");
		UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x000C3F70 File Offset: 0x000C2170
	private void OnError(string errorId)
	{
		Debug.Log("GCMReceiver Error: " + errorId);
		if (GCMReceiver._onError != null)
		{
			GCMReceiver._onError(errorId);
		}
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x000C3F98 File Offset: 0x000C2198
	private void OnMessage(string message)
	{
		Debug.Log("GCMReceiver MetaData: " + message);
		if (GCMReceiver._onMessage != null)
		{
			GCMReceiver._onMessage(message);
		}
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x000C3FC0 File Offset: 0x000C21C0
	private void MessageOpened(string messageData)
	{
		Debug.Log("GCMReceiver Message Opened: " + messageData);
		if (GCMReceiver._onMessageOpened != null)
		{
			GCMReceiver._onMessageOpened(messageData);
		}
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x000C3FE8 File Offset: 0x000C21E8
	private void OnRegistered(string registrationId)
	{
		Debug.Log("GCMReceiver Registered: " + registrationId);
		PlayerPrefs.SetString("Fuse_AndroidToken", registrationId);
		if (GCMReceiver._onRegistered != null)
		{
			GCMReceiver._onRegistered(registrationId);
		}
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x000C4028 File Offset: 0x000C2228
	private void OnUnregistered(string registrationId)
	{
		Debug.Log("GCMReceiver Unregistered: " + registrationId);
		if (GCMReceiver._onUnregistered != null)
		{
			GCMReceiver._onUnregistered(registrationId);
		}
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x000C4050 File Offset: 0x000C2250
	private void OnDeleteMessages(string total)
	{
		Debug.Log("GCMReceiver DeleteMessages: " + total);
		if (GCMReceiver._onDeleteMessages != null)
		{
			int obj = Convert.ToInt32(total);
			GCMReceiver._onDeleteMessages(obj);
		}
	}

	// Token: 0x04001D9F RID: 7583
	public static Action<string> _onError;

	// Token: 0x04001DA0 RID: 7584
	public static Action<string> _onMessage;

	// Token: 0x04001DA1 RID: 7585
	public static Action<string> _onRegistered;

	// Token: 0x04001DA2 RID: 7586
	public static Action<string> _onUnregistered;

	// Token: 0x04001DA3 RID: 7587
	public static Action<string> _onMessageOpened;

	// Token: 0x04001DA4 RID: 7588
	public static Action<int> _onDeleteMessages;
}
