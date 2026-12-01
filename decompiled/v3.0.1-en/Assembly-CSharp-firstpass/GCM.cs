using System;
using GooglePlayGames.Android;
using UnityEngine;

// Token: 0x0200068B RID: 1675
public class GCM
{
	// Token: 0x06002E23 RID: 11811 RVA: 0x000C3E44 File Offset: 0x000C2044
	public static void Initialize()
	{
		if (Application.platform == RuntimePlatform.Android && !AndroidClient.SkipPlayServicesInitialization() && GCM._receiver == null)
		{
			GCM._receiver = new GameObject("GCMReceiver");
			GCM._receiver.AddComponent<GCMReceiver>();
		}
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x000C3E94 File Offset: 0x000C2094
	public static void Register(string senderId)
	{
		if (Application.platform == RuntimePlatform.Android && !AndroidClient.SkipPlayServicesInitialization())
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.explodingbarrel.notifications.GCMRegistration"))
			{
				androidJavaClass2.CallStatic("Register", new object[]
				{
					senderId,
					@static
				});
			}
		}
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x000C3F20 File Offset: 0x000C2120
	public static void SetErrorCallback(Action<string> onError)
	{
		GCMReceiver._onError = onError;
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x000C3F28 File Offset: 0x000C2128
	public static void SetMessageCallback(Action<string> onMessage)
	{
		GCMReceiver._onMessage = onMessage;
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x000C3F30 File Offset: 0x000C2130
	public static void SetRegisteredCallback(Action<string> onRegistered)
	{
		GCMReceiver._onRegistered = onRegistered;
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x000C3F38 File Offset: 0x000C2138
	public static void SetUnregisteredCallback(Action<string> onUnregistered)
	{
		GCMReceiver._onUnregistered = onUnregistered;
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x000C3F40 File Offset: 0x000C2140
	public static void SetDeleteMessagesCallback(Action<int> onDeleteMessages)
	{
		GCMReceiver._onDeleteMessages = onDeleteMessages;
	}

	// Token: 0x04001D9E RID: 7582
	private static GameObject _receiver;
}
