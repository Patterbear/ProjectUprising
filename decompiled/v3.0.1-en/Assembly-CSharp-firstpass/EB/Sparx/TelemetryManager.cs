using System;
using System.Collections;
using System.Collections.Generic;
using com.adjust.sdk;
using EB.Collections;
using MATSDK;

namespace EB.Sparx
{
	// Token: 0x020005C0 RID: 1472
	public class TelemetryManager : SubSystem, Updatable
	{
		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x000A53A8 File Offset: 0x000A35A8
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x000A53B0 File Offset: 0x000A35B0
		public static int UserLevel { get; set; }

		// Token: 0x06002891 RID: 10385 RVA: 0x000A53B8 File Offset: 0x000A35B8
		public override void Initialize(Config config)
		{
			TelemetryManager.UserLevel = 1;
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x000A53D4 File Offset: 0x000A35D4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000A53D8 File Offset: 0x000A35D8
		public override void Connect()
		{
			Hashtable obj = Dot.Object("tele", base.Hub.LoginManager.LoginData, null);
			TelemetryManager._flushInterval = Dot.Single("interval", obj, TelemetryManager._flushInterval);
			TelemetryManager._flushTimer = ((TelemetryManager._buffer.Count <= 0) ? TelemetryManager._flushInterval : 0f);
			ArrayList arrayList = Dot.Array("filter", obj, null);
			if (arrayList != null)
			{
				TelemetryManager._filter.Clear();
				foreach (object obj2 in arrayList)
				{
					TelemetryManager._filter.Add(obj2.ToString());
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x000A54C4 File Offset: 0x000A36C4
		public void Update()
		{
			TelemetryManager._flushTimer -= Time.deltaTime;
			if (TelemetryManager._flushTimer < 0f)
			{
				this.Flush();
			}
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x000A54EC File Offset: 0x000A36EC
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.Flush();
			}
			TelemetryManager._buffer.Clear();
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x000A5504 File Offset: 0x000A3704
		private static bool IsFiltered(string name)
		{
			foreach (string value in TelemetryManager._filter)
			{
				if (name.StartsWith(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000A5578 File Offset: 0x000A3778
		public static void Event(string name, int value, object eventData)
		{
			TelemetryManager.EventInternal(Time.Now, name, value, eventData);
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000A5588 File Offset: 0x000A3788
		private static void EventInternal(int time, string name, int value, object eventData)
		{
			if (name.Contains("/"))
			{
				name = StringUtil.SafeKey(name, TelemetryManager._valid);
			}
			else
			{
				name = StringUtil.SafeKey(name);
			}
			if (TelemetryManager.IsFiltered(name))
			{
				Debug.Log("[SparxEvent] filtering out event " + name, new object[0]);
				return;
			}
			Debug.Log("[SparxEvent] Event: '{0}' '{1}' '{2}'", new object[]
			{
				name,
				value,
				(eventData != null) ? JSON.Stringify(eventData) : string.Empty
			});
			TelemetryManager._buffer.Push(new object[]
			{
				time,
				name,
				value,
				TelemetryManager.UserLevel,
				eventData
			});
			if (TelemetryManager._flushTimer < 0f)
			{
				TelemetryManager._flushTimer = 0.5f;
			}
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000A5668 File Offset: 0x000A3868
		public void Flush()
		{
			if (TelemetryManager._buffer.Count > 0 && base.Hub.LoginManager.LocalUserId != Id.Null)
			{
				object[] value = TelemetryManager._buffer.ToArray();
				TelemetryManager._buffer.Clear();
				Request request = this._ep.Post("/telemetry");
				request.AddData("events", value);
				this._ep.Service(request, delegate(Response r)
				{
				});
				TelemetryManager._flushTimer = TelemetryManager._flushInterval;
			}
			else
			{
				TelemetryManager._flushTimer = 1f;
			}
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000A571C File Offset: 0x000A391C
		public void TutorialComplete()
		{
			try
			{
				MATBinding.SetUserId(base.Hub.LoginManager.LocalUserId.ToString());
				MATBinding.MeasureEvent("tutorial_complete");
			}
			catch
			{
			}
			try
			{
				FB.AppEvents.LogEvent("fb_mobile_tutorial_completion", null, null);
			}
			catch
			{
			}
			string text = Dot.String("tutorial_complete", Hub.Instance.LoginManager.AdjustEvent, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				Adjust.trackEvent(new AdjustEvent(text));
			}
		}

		// Token: 0x040018EC RID: 6380
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x040018ED RID: 6381
		private static List<string> _filter = new List<string>();

		// Token: 0x040018EE RID: 6382
		private static float _flushInterval = 60f;

		// Token: 0x040018EF RID: 6383
		private static float _flushTimer = 0f;

		// Token: 0x040018F0 RID: 6384
		private EndPoint _ep;

		// Token: 0x040018F1 RID: 6385
		private static char[] _valid = "abcdefghijklmnopqrstuvwxyz0123456789/_-".ToCharArray();
	}
}
