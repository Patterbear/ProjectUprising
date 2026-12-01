using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200056D RID: 1389
	public class NotificationsManager : SubSystem, Updatable
	{
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06002567 RID: 9575 RVA: 0x0009951C File Offset: 0x0009771C
		public override int Version
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002568 RID: 9576 RVA: 0x00099520 File Offset: 0x00097720
		public override string Name
		{
			get
			{
				return "notify";
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x00099528 File Offset: 0x00097728
		public List<NotificationCategory> NotificationCategories
		{
			get
			{
				return new List<NotificationCategory>(this._NotificationCategories.Values);
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x0009953C File Offset: 0x0009773C
		public NotificationParams PrioritizedLocalNotification
		{
			get
			{
				NotificationParams result = null;
				if (this.LocalNotifications.Count > 0)
				{
					return this.LocalNotifications[0];
				}
				return result;
			}
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0009956C File Offset: 0x0009776C
		public void ClearNotifications(bool clearRemote = true)
		{
			this.clearNotificationsAndroid(clearRemote);
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00099578 File Offset: 0x00097778
		public void CancelScheduledNotifications()
		{
			this.cancelScheduledNotificationsAndroid();
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x00099580 File Offset: 0x00097780
		public void SetBadgeNumber(int number)
		{
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x00099584 File Offset: 0x00097784
		public void ForceScheduleAllLocalNotifications()
		{
			this.RescheduleNextFrame = false;
			this.RescheduleAllLocalNotifications();
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00099594 File Offset: 0x00097794
		private void RescheduleAllLocalNotifications()
		{
			this.ClearNotifications(false);
			this.CancelScheduledNotifications();
			foreach (KeyValuePair<string, LocalNotificationNote> keyValuePair in this.ScheduledLocalNotifications)
			{
				LocalNotificationNote value = keyValuePair.Value;
				if (value.IsValid)
				{
					this.scheduleLocalNotificationAndroid(value);
				}
			}
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x0009961C File Offset: 0x0009781C
		public LocalNotificationNote ScheduleClientLocalNotification(string categoryName, string name, string message, int when, string callToAction = "", string action = "", int badge = 1)
		{
			LocalNotificationNote result = null;
			NotificationCategory notificationCategory = null;
			if (!this._NotificationCategories.TryGetValue(categoryName, out notificationCategory))
			{
				notificationCategory = this.GlobalCategory;
			}
			if (notificationCategory != null && notificationCategory.Enabled)
			{
				LocalNotificationNote localNotificationNote = new LocalNotificationNote(notificationCategory.Category, name, message, badge, action, when, callToAction);
				if (localNotificationNote.IsValid)
				{
					result = localNotificationNote;
					Debug.Log(string.Concat(new object[]
					{
						" ScheduleLocalNotification ",
						localNotificationNote.Name,
						" ",
						localNotificationNote.Message,
						" ",
						localNotificationNote.When
					}), new object[0]);
					this.ScheduleLocalNotification(localNotificationNote);
				}
			}
			return result;
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000996D4 File Offset: 0x000978D4
		private void ScheduleLocalNotification(LocalNotificationNote note)
		{
			if (note.IsValid)
			{
				this.ScheduledLocalNotifications[note.UniqueName] = note;
			}
			else
			{
				this.RemoveLocalNotification(note.UniqueName);
			}
			this.RescheduleNextFrame = true;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x00099718 File Offset: 0x00097918
		public void RemoveLocalNotification(string uniqueName)
		{
			LocalNotificationNote localNotificationNote = null;
			this.ScheduledLocalNotifications.TryGetValue(uniqueName, out localNotificationNote);
			if (localNotificationNote != null)
			{
				this.cancelAndroidNotification(localNotificationNote.UniqueName);
			}
			this.ScheduledLocalNotifications.Remove(uniqueName);
			this.RescheduleNextFrame = true;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x0009975C File Offset: 0x0009795C
		public void RemoveAllClientLocalNotifications()
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, LocalNotificationNote> keyValuePair in this.ScheduledLocalNotifications)
			{
				LocalNotificationNote value = keyValuePair.Value;
				if (!value.IsValid)
				{
					list.Add(keyValuePair.Key);
				}
				else if (value.FromClient)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (string uniqueName in list)
			{
				this.RemoveLocalNotification(uniqueName);
			}
			this.RescheduleNextFrame = true;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0009985C File Offset: 0x00097A5C
		public void ProcessLocalNotifications(bool fromLogin)
		{
			this.LocalNotifications.Clear();
			this.ClearNotifications(false);
			this.LocalNotificationsFromLogin = fromLogin;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00099878 File Offset: 0x00097A78
		public void RegisterPushToken(string token)
		{
			this.PushTokenToRegister = token;
			this.PushTokenRegistrationAttempts = 0;
			Debug.Log("NotificationsManager RegisterPushToken Pending: {0}", new object[]
			{
				this.PushTokenToRegister
			});
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000998A4 File Offset: 0x00097AA4
		public void PushNotificationOpened(object trackingData)
		{
			this.SetBadgeNumber(-1);
			Telemetry.Event("notification/opened", 1, trackingData);
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000998BC File Offset: 0x00097ABC
		public bool HandleNotificationCallToAction(bool allowToExecute)
		{
			bool result = false;
			if (!this.LocalNotificationsFromLogin)
			{
				this.ProcessLocalNotifications(false);
			}
			this.LocalNotificationsFromLogin = true;
			NotificationParams prioritizedLocalNotification = this.PrioritizedLocalNotification;
			if (prioritizedLocalNotification != null && allowToExecute && !string.IsNullOrEmpty(prioritizedLocalNotification.CallToAction))
			{
				result = Hub.Instance.URLManager.HandleUrl(prioritizedLocalNotification.CallToAction);
			}
			this.ClearNotifications(true);
			return result;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00099928 File Offset: 0x00097B28
		public override void Initialize(Config config)
		{
			this._config = config.NotificationConfig;
			if (this._config != null)
			{
				Debug.Log("NotificationsManager Initialize", new object[0]);
				this.initializeGCM(config);
			}
			this.Api = new NotificationsAPI(base.Hub.ApiEndPoint);
			this.ScheduledLocalNotifications.Clear();
			this.ProcessLocalNotifications(true);
			this.ClearNotifications(false);
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x00099994 File Offset: 0x00097B94
		public override void Connect()
		{
			this.RegisteredAppToken = false;
			Hashtable hashtable = Dot.Object("notify", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.LocalNotifications.Clear();
				Hashtable data = Dot.Object("launch", hashtable, null);
				NotificationParams notificationParams = new NotificationParams(data);
				if (notificationParams.IsValid)
				{
					this.LocalNotifications.Add(notificationParams);
				}
				this._NotificationCategories.Clear();
				this.GlobalCategory = null;
				List<NotificationCategory> list = Dot.List<NotificationCategory>("categories", hashtable, null, false);
				if (list != null)
				{
					foreach (NotificationCategory notificationCategory in list)
					{
						this._NotificationCategories.Add(notificationCategory.Category, notificationCategory);
						if (notificationCategory.Category == "global")
						{
							this.GlobalCategory = notificationCategory;
						}
					}
				}
				else
				{
					Debug.LogError("[Push Notifications] No categories were found.  Make sure notifications are setup correctly in the Sparx Admin Tool.", new object[0]);
				}
				this.NotificationStackingGroups.Clear();
				List<NotificationStackingGroup> list2 = Dot.List<NotificationStackingGroup>("stackingGroups", hashtable, null, false);
				if (list2 != null)
				{
					foreach (NotificationStackingGroup notificationStackingGroup in list2)
					{
						this.NotificationStackingGroups.Add(notificationStackingGroup.Name, notificationStackingGroup);
					}
				}
				this.ActiveRegistrationHooks = Dot.StringList("regHooks", hashtable, this.ActiveRegistrationHooks);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00099B60 File Offset: 0x00097D60
		public override void Disconnect(bool isLogout)
		{
			this.PushTokenToRegister = string.Empty;
			this.PushTokenRegistrationAttempts = 0;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x00099B74 File Offset: 0x00097D74
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00099B78 File Offset: 0x00097D78
		public void Update()
		{
			if (base.State == SubSystemState.Connected && !string.IsNullOrEmpty(this.PushTokenToRegister) && !this.RegisteringPushToken && this.PushTokenRegistrationAttempts < 3)
			{
				Debug.Log("NotificationsManager RegisterPushToken Registering: {0}", new object[]
				{
					this.PushTokenToRegister
				});
				this.RegisteringPushToken = true;
				this.Api.RegisterPushToken(this.PushTokenToRegister, delegate(string error, bool success)
				{
					this.RegisteringPushToken = false;
					this.PushTokenRegistrationAttempts++;
					if (success)
					{
						Debug.Log("NotificationsManager RegisterPushToken Success: {0}", new object[]
						{
							this.PushTokenToRegister
						});
						this.PushTokenToRegister = string.Empty;
					}
					else
					{
						Debug.Log("NotificationsManager RegisterPushToken Failed: {0} Attempt:{1}", new object[]
						{
							this.PushTokenToRegister,
							this.PushTokenRegistrationAttempts
						});
					}
				});
			}
			if (this.RescheduleNextFrame)
			{
				this.RescheduleNextFrame = false;
				this.RescheduleAllLocalNotifications();
			}
			this.onUpdateAndroid();
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x00099C14 File Offset: 0x00097E14
		public override void OnEnteredForeground()
		{
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00099C18 File Offset: 0x00097E18
		public void ExternallyRegisteredAppToken()
		{
			this.RegisteredAppToken = true;
			this.RescheduleNextFrame = true;
			Debug.Log("NotificationsManager RegisteredAppToken {0} RegistrationError {1}", new object[]
			{
				this.RegisteredAppToken,
				this.RegistrationError
			});
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x00099C60 File Offset: 0x00097E60
		public void RegisterForNotifications()
		{
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x00099C64 File Offset: 0x00097E64
		public bool PushNotificationRegistrationHook(string key)
		{
			return true;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x00099C68 File Offset: 0x00097E68
		private void ScheduleAsyncNotificationList(object payload)
		{
			IEnumerable enumerable = payload as IEnumerable;
			if (payload == null)
			{
				Debug.LogWarning("Async notifications weren't a list", new object[0]);
				return;
			}
			foreach (object obj in enumerable)
			{
				LocalNotificationNote localNotificationNote = new LocalNotificationNote(obj as Hashtable);
				if (localNotificationNote != null && !string.IsNullOrEmpty(localNotificationNote.Name))
				{
					this.ScheduleLocalNotification(localNotificationNote);
				}
			}
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x00099D10 File Offset: 0x00097F10
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "update":
			{
				LocalNotificationNote localNotificationNote = new LocalNotificationNote(payload as Hashtable);
				if (localNotificationNote != null && !string.IsNullOrEmpty(localNotificationNote.Name))
				{
					this.ScheduleLocalNotification(localNotificationNote);
				}
				else
				{
					this.ScheduleAsyncNotificationList(payload);
				}
				break;
			}
			case "update-multi":
				this.ScheduleAsyncNotificationList(payload);
				break;
			case "remove":
			{
				LocalNotificationNote localNotificationNote2 = new LocalNotificationNote(payload as Hashtable);
				if (localNotificationNote2 != null)
				{
					this.RemoveLocalNotification(localNotificationNote2.UniqueName);
				}
				break;
			}
			}
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00099E00 File Offset: 0x00098000
		public void AdjustNotificationFilters(Action<string, bool> onComplete)
		{
			this.Api.AdjustNotificationFilters(this.NotificationCategories, delegate(string error, Hashtable data)
			{
				if (!string.IsNullOrEmpty(error))
				{
					onComplete(error, false);
				}
				if (data != null)
				{
					onComplete(null, false);
				}
			});
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00099E38 File Offset: 0x00098038
		private void clearNotificationsAndroid(bool clearRemote)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.explodingbarrel.notifications.LocalNotificationManager"))
			{
				object[] args = new object[]
				{
					@static
				};
				androidJavaClass2.CallStatic("clearAllNotifications", args);
			}
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x00099EAC File Offset: 0x000980AC
		private void cancelScheduledNotificationsAndroid()
		{
			string[] array = new string[this.ScheduledLocalNotifications.Count];
			int num = 0;
			foreach (KeyValuePair<string, LocalNotificationNote> keyValuePair in this.ScheduledLocalNotifications)
			{
				array[num++] = keyValuePair.Value.UniqueName;
			}
			this.cancelAndroidNotifications(array);
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x00099F38 File Offset: 0x00098138
		private NotificationStackingGroup getStackingGroupForCategory(string category)
		{
			foreach (KeyValuePair<string, NotificationStackingGroup> keyValuePair in this.NotificationStackingGroups)
			{
				if (keyValuePair.Value.Categories.Contains(category))
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x00099FC0 File Offset: 0x000981C0
		private void scheduleLocalNotificationAndroid(LocalNotificationNote note)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			NotificationStackingGroup stackingGroupForCategory = this.getStackingGroupForCategory(note.Category);
			string text = string.Empty;
			string text2 = string.Empty;
			if (stackingGroupForCategory != null)
			{
				text = stackingGroupForCategory.Name;
				text2 = stackingGroupForCategory.SummaryText;
			}
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.explodingbarrel.notifications.LocalNotificationManager"))
			{
				object[] args = new object[]
				{
					note.When,
					note.Category,
					note.Message,
					note.UniqueName,
					text,
					text2,
					JSON.Stringify(note.MetaData),
					@static
				};
				string text3 = androidJavaClass2.CallStatic<string>("scheduleLocalNotification", args);
				Debug.Log(string.Concat(new object[]
				{
					"Notification ID: ",
					text3,
					"  scheduled for: ",
					note.When
				}), new object[0]);
			}
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x0009A0E4 File Offset: 0x000982E4
		private void cancelAndroidNotification(string uniqueName)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.explodingbarrel.notifications.LocalNotificationManager"))
			{
				object[] args = new object[]
				{
					@static,
					uniqueName
				};
				androidJavaClass2.CallStatic("cancelNotification", args);
			}
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x0009A15C File Offset: 0x0009835C
		private void cancelAndroidNotifications(string[] uniqueNames)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.explodingbarrel.notifications.LocalNotificationManager"))
			{
				object[] args = new object[]
				{
					@static,
					uniqueNames
				};
				androidJavaClass2.CallStatic("cancelNotifications", args);
			}
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x0009A1D4 File Offset: 0x000983D4
		private void initializeGCM(Config config)
		{
			GCM.Initialize();
			if (!string.IsNullOrEmpty(this._config.SenderID))
			{
				GCM.Register(this._config.SenderID);
			}
			else
			{
				Debug.LogError("NotificationsManager: No SENDER_ID provided for GCM!  Unable to register for GCM push messages", new object[0]);
			}
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x0009A220 File Offset: 0x00098420
		private void onUpdateAndroid()
		{
			if (!this.RegisteredAppToken)
			{
				this.ExternallyRegisteredAppToken();
			}
		}

		// Token: 0x0400172B RID: 5931
		private NotificationConfig _config = new NotificationConfig();

		// Token: 0x0400172C RID: 5932
		private NotificationsAPI Api;

		// Token: 0x0400172D RID: 5933
		private string PushTokenToRegister = string.Empty;

		// Token: 0x0400172E RID: 5934
		private bool RegisteringPushToken;

		// Token: 0x0400172F RID: 5935
		private int PushTokenRegistrationAttempts;

		// Token: 0x04001730 RID: 5936
		private bool RegisteredAppToken;

		// Token: 0x04001731 RID: 5937
		private bool RegistrationError;

		// Token: 0x04001732 RID: 5938
		private bool RescheduleNextFrame;

		// Token: 0x04001733 RID: 5939
		private List<string> ActiveRegistrationHooks = new List<string>
		{
			"FTEComplete"
		};

		// Token: 0x04001734 RID: 5940
		private NotificationCategory GlobalCategory;

		// Token: 0x04001735 RID: 5941
		private Dictionary<string, NotificationCategory> _NotificationCategories = new Dictionary<string, NotificationCategory>();

		// Token: 0x04001736 RID: 5942
		private Dictionary<string, NotificationStackingGroup> NotificationStackingGroups = new Dictionary<string, NotificationStackingGroup>();

		// Token: 0x04001737 RID: 5943
		private Dictionary<string, LocalNotificationNote> ScheduledLocalNotifications = new Dictionary<string, LocalNotificationNote>();

		// Token: 0x04001738 RID: 5944
		private bool LocalNotificationsFromLogin;

		// Token: 0x04001739 RID: 5945
		public List<NotificationParams> LocalNotifications = new List<NotificationParams>();
	}
}
