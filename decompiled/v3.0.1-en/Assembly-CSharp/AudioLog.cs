using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000217 RID: 535
public static class AudioLog
{
	// Token: 0x06001262 RID: 4706 RVA: 0x0008C798 File Offset: 0x0008A998
	static AudioLog()
	{
		if (!Application.isEditor)
		{
			AudioLog._messageList.Add(new AudioLog.Message("Audio log only available in Unity editor"));
		}
	}

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x06001263 RID: 4707 RVA: 0x0008C7D0 File Offset: 0x0008A9D0
	// (remove) Token: 0x06001264 RID: 4708 RVA: 0x0008C7E8 File Offset: 0x0008A9E8
	public static event AudioLog.AddMessageNotification AddMessageNotificationEvent;

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06001265 RID: 4709 RVA: 0x0008C800 File Offset: 0x0008AA00
	public static List<AudioLog.Message> LogMessageList
	{
		get
		{
			return AudioLog._messageList;
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x0008C808 File Offset: 0x0008AA08
	public static void AddMessage(string text, AudioLog.Message.eType type = AudioLog.Message.eType.General)
	{
		if (Application.isEditor)
		{
			AudioLog.Message message = new AudioLog.Message(text, type);
			AudioLog._messageList.Add(message);
			if (AudioLog.AddMessageNotificationEvent != null)
			{
				AudioLog.AddMessageNotificationEvent(message);
			}
		}
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x0008C848 File Offset: 0x0008AA48
	public static void ClearMessages()
	{
		if (Application.isEditor)
		{
			AudioLog._messageList.Clear();
		}
	}

	// Token: 0x04000E46 RID: 3654
	private static List<AudioLog.Message> _messageList = new List<AudioLog.Message>();

	// Token: 0x02000218 RID: 536
	public class Message
	{
		// Token: 0x06001268 RID: 4712 RVA: 0x0008C860 File Offset: 0x0008AA60
		public Message(string msg, AudioLog.Message.eType type)
		{
			this._text = msg;
			this._Type = type;
			if (type == AudioLog.Message.eType.Warning || type == AudioLog.Message.eType.Error || (type == AudioLog.Message.eType.Sound && AudioPreferences.SaveCallstackSoundLogMsg) || (type == AudioLog.Message.eType.DebugInfo && AudioPreferences.SaveCallstackDebugMsg))
			{
				this._stackTrace = StackTraceUtility.ExtractStackTrace();
			}
			else
			{
				this._stackTrace = string.Empty;
			}
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0008C8CC File Offset: 0x0008AACC
		public Message(string msg)
		{
			this._text = msg;
			this._Type = AudioLog.Message.eType.General;
			this._stackTrace = string.Empty;
		}

		// Token: 0x04000E48 RID: 3656
		public string _text;

		// Token: 0x04000E49 RID: 3657
		public AudioLog.Message.eType _Type;

		// Token: 0x04000E4A RID: 3658
		public string _stackTrace;

		// Token: 0x02000219 RID: 537
		public enum eType
		{
			// Token: 0x04000E4C RID: 3660
			General,
			// Token: 0x04000E4D RID: 3661
			Warning,
			// Token: 0x04000E4E RID: 3662
			Error,
			// Token: 0x04000E4F RID: 3663
			Sound,
			// Token: 0x04000E50 RID: 3664
			GameState,
			// Token: 0x04000E51 RID: 3665
			DebugInfo,
			// Token: 0x04000E52 RID: 3666
			VolumeUpdate
		}
	}

	// Token: 0x02000B50 RID: 2896
	// (Invoke) Token: 0x0600587C RID: 22652
	public delegate void AddMessageNotification(AudioLog.Message msg);
}
