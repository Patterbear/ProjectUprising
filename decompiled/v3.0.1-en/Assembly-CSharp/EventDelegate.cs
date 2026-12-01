using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000137 RID: 311
[Serializable]
public class EventDelegate
{
	// Token: 0x06000A8E RID: 2702 RVA: 0x0005D330 File Offset: 0x0005B530
	public EventDelegate()
	{
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x0005D338 File Offset: 0x0005B538
	public EventDelegate(EventDelegate.Callback call)
	{
		this.Set(call);
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x0005D348 File Offset: 0x0005B548
	public EventDelegate(MonoBehaviour target, string methodName)
	{
		this.Set(target, methodName);
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000A92 RID: 2706 RVA: 0x0005D36C File Offset: 0x0005B56C
	// (set) Token: 0x06000A93 RID: 2707 RVA: 0x0005D374 File Offset: 0x0005B574
	public MonoBehaviour target
	{
		get
		{
			return this.mTarget;
		}
		set
		{
			this.mTarget = value;
			this.mCachedCallback = null;
			this.mRawDelegate = false;
			this.mCached = false;
			this.mMethod = null;
			this.mParameters = null;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000A94 RID: 2708 RVA: 0x0005D3AC File Offset: 0x0005B5AC
	// (set) Token: 0x06000A95 RID: 2709 RVA: 0x0005D3B4 File Offset: 0x0005B5B4
	public string methodName
	{
		get
		{
			return this.mMethodName;
		}
		set
		{
			this.mMethodName = value;
			this.mCachedCallback = null;
			this.mRawDelegate = false;
			this.mCached = false;
			this.mMethod = null;
			this.mParameters = null;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0005D3EC File Offset: 0x0005B5EC
	public EventDelegate.Callback callback
	{
		get
		{
			return (!this.mRawDelegate) ? null : this.mCachedCallback;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0005D408 File Offset: 0x0005B608
	public EventDelegate.Parameter[] parameters
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			return this.mParameters;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0005D424 File Offset: 0x0005B624
	public bool isValid
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			return (this.mRawDelegate && this.mCachedCallback != null) || (this.mTarget != null && !string.IsNullOrEmpty(this.mMethodName));
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0005D480 File Offset: 0x0005B680
	public bool isEnabled
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mRawDelegate && this.mCachedCallback != null)
			{
				return true;
			}
			if (this.mTarget == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = this.mTarget;
			return monoBehaviour == null || monoBehaviour.enabled;
		}
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x0005D4E8 File Offset: 0x0005B6E8
	private static string GetMethodName(EventDelegate.Callback callback)
	{
		return callback.Method.Name;
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x0005D4F8 File Offset: 0x0005B6F8
	private static bool IsValid(EventDelegate.Callback callback)
	{
		return callback != null && callback.Method != null;
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x0005D510 File Offset: 0x0005B710
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return !this.isValid;
		}
		if (obj is EventDelegate.Callback)
		{
			EventDelegate.Callback callback = obj as EventDelegate.Callback;
			if (callback.Equals(this.mCachedCallback))
			{
				return true;
			}
			MonoBehaviour y = callback.Target as MonoBehaviour;
			return this.mTarget == y && string.Equals(this.mMethodName, EventDelegate.GetMethodName(callback));
		}
		else
		{
			if (obj is EventDelegate)
			{
				EventDelegate eventDelegate = obj as EventDelegate;
				return this.mTarget == eventDelegate.mTarget && string.Equals(this.mMethodName, eventDelegate.mMethodName);
			}
			return false;
		}
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0005D5C4 File Offset: 0x0005B7C4
	public override int GetHashCode()
	{
		return EventDelegate.s_Hash;
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0005D5CC File Offset: 0x0005B7CC
	private void Set(EventDelegate.Callback call)
	{
		this.Clear();
		if (call != null && EventDelegate.IsValid(call))
		{
			this.mTarget = (call.Target as MonoBehaviour);
			if (this.mTarget == null)
			{
				this.mRawDelegate = true;
				this.mCachedCallback = call;
				this.mMethodName = null;
			}
			else
			{
				this.mMethodName = EventDelegate.GetMethodName(call);
				this.mRawDelegate = false;
			}
		}
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x0005D640 File Offset: 0x0005B840
	public void Set(MonoBehaviour target, string methodName)
	{
		this.Clear();
		this.mTarget = target;
		this.mMethodName = methodName;
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x0005D658 File Offset: 0x0005B858
	private void Cache()
	{
		this.mCached = true;
		if (this.mRawDelegate)
		{
			return;
		}
		if ((this.mCachedCallback == null || this.mCachedCallback.Target as MonoBehaviour != this.mTarget || EventDelegate.GetMethodName(this.mCachedCallback) != this.mMethodName) && this.mTarget != null && !string.IsNullOrEmpty(this.mMethodName))
		{
			Type type = this.mTarget.GetType();
			this.mMethod = null;
			while (type != null)
			{
				try
				{
					this.mMethod = type.GetMethod(this.mMethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (this.mMethod != null)
					{
						break;
					}
				}
				catch (Exception)
				{
				}
				type = type.BaseType;
			}
			if (this.mMethod == null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Could not find method '",
					this.mMethodName,
					"' on ",
					this.mTarget.GetType()
				}), this.mTarget);
				return;
			}
			if (this.mMethod.ReturnType != typeof(void))
			{
				Debug.LogError(string.Concat(new object[]
				{
					this.mTarget.GetType(),
					".",
					this.mMethodName,
					" must have a 'void' return type."
				}), this.mTarget);
				return;
			}
			ParameterInfo[] parameters = this.mMethod.GetParameters();
			if (parameters.Length == 0)
			{
				this.mCachedCallback = (EventDelegate.Callback)Delegate.CreateDelegate(typeof(EventDelegate.Callback), this.mTarget, this.mMethodName);
				this.mArgs = null;
				this.mParameters = null;
				return;
			}
			this.mCachedCallback = null;
			if (this.mParameters == null || this.mParameters.Length != parameters.Length)
			{
				this.mParameters = new EventDelegate.Parameter[parameters.Length];
				int i = 0;
				int num = this.mParameters.Length;
				while (i < num)
				{
					this.mParameters[i] = new EventDelegate.Parameter();
					i++;
				}
			}
			int j = 0;
			int num2 = this.mParameters.Length;
			while (j < num2)
			{
				this.mParameters[j].expectedType = parameters[j].ParameterType;
				j++;
			}
		}
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x0005D8CC File Offset: 0x0005BACC
	public bool Execute()
	{
		if (!this.mCached)
		{
			this.Cache();
		}
		if (this.mCachedCallback != null)
		{
			this.mCachedCallback();
			return true;
		}
		if (this.mMethod != null)
		{
			if (this.mParameters == null || this.mParameters.Length == 0)
			{
				this.mMethod.Invoke(this.mTarget, null);
			}
			else
			{
				if (this.mArgs == null || this.mArgs.Length != this.mParameters.Length)
				{
					this.mArgs = new object[this.mParameters.Length];
				}
				int i = 0;
				int num = this.mParameters.Length;
				while (i < num)
				{
					this.mArgs[i] = this.mParameters[i].value;
					i++;
				}
				try
				{
					this.mMethod.Invoke(this.mTarget, this.mArgs);
				}
				catch (ArgumentException ex)
				{
					string text = "Error calling ";
					if (this.mTarget == null)
					{
						text += this.mMethod.Name;
					}
					else
					{
						string text2 = text;
						text = string.Concat(new object[]
						{
							text2,
							this.mTarget.GetType(),
							".",
							this.mMethod.Name
						});
					}
					text = text + ": " + ex.Message;
					text += "\n  Expected: ";
					ParameterInfo[] parameters = this.mMethod.GetParameters();
					if (parameters.Length == 0)
					{
						text += "no arguments";
					}
					else
					{
						text += parameters[0];
						for (int j = 1; j < parameters.Length; j++)
						{
							text = text + ", " + parameters[j].ParameterType;
						}
					}
					text += "\n  Received: ";
					if (this.mParameters.Length == 0)
					{
						text += "no arguments";
					}
					else
					{
						text += this.mParameters[0].type;
						for (int k = 1; k < this.mParameters.Length; k++)
						{
							text = text + ", " + this.mParameters[k].type;
						}
					}
					text += "\n";
					Debug.LogError(text);
				}
				int l = 0;
				int num2 = this.mArgs.Length;
				while (l < num2)
				{
					this.mArgs[l] = null;
					l++;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x0005DB9C File Offset: 0x0005BD9C
	public void Clear()
	{
		this.mTarget = null;
		this.mMethodName = null;
		this.mRawDelegate = false;
		this.mCachedCallback = null;
		this.mParameters = null;
		this.mCached = false;
		this.mMethod = null;
		this.mArgs = null;
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x0005DBE4 File Offset: 0x0005BDE4
	public override string ToString()
	{
		if (!(this.mTarget != null))
		{
			return (!this.mRawDelegate) ? null : "[delegate]";
		}
		string text = this.mTarget.GetType().ToString();
		int num = text.LastIndexOf('.');
		if (num > 0)
		{
			text = text.Substring(num + 1);
		}
		if (!string.IsNullOrEmpty(this.methodName))
		{
			return text + "/" + this.methodName;
		}
		return text + "/[delegate]";
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x0005DC74 File Offset: 0x0005BE74
	public static void Execute(List<EventDelegate> list)
	{
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null)
				{
					eventDelegate.Execute();
					if (i >= list.Count)
					{
						break;
					}
					if (list[i] != eventDelegate)
					{
						continue;
					}
					if (eventDelegate.oneShot)
					{
						list.RemoveAt(i);
						continue;
					}
				}
			}
		}
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x0005DCF0 File Offset: 0x0005BEF0
	public static bool IsValid(List<EventDelegate> list)
	{
		if (list != null)
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null && eventDelegate.isValid)
				{
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x0005DD38 File Offset: 0x0005BF38
	public static EventDelegate Set(List<EventDelegate> list, EventDelegate.Callback callback)
	{
		if (list != null)
		{
			EventDelegate eventDelegate = new EventDelegate(callback);
			list.Clear();
			list.Add(eventDelegate);
			return eventDelegate;
		}
		return null;
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x0005DD64 File Offset: 0x0005BF64
	public static void Set(List<EventDelegate> list, EventDelegate del)
	{
		if (list != null)
		{
			list.Clear();
			list.Add(del);
		}
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x0005DD7C File Offset: 0x0005BF7C
	public static EventDelegate Add(List<EventDelegate> list, EventDelegate.Callback callback)
	{
		return EventDelegate.Add(list, callback, false);
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x0005DD88 File Offset: 0x0005BF88
	public static EventDelegate Add(List<EventDelegate> list, EventDelegate.Callback callback, bool oneShot)
	{
		if (list != null)
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null && eventDelegate.Equals(callback))
				{
					return eventDelegate;
				}
				i++;
			}
			EventDelegate eventDelegate2 = new EventDelegate(callback);
			eventDelegate2.oneShot = oneShot;
			list.Add(eventDelegate2);
			return eventDelegate2;
		}
		Debug.LogWarning("Attempting to add a callback to a list that's null");
		return null;
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x0005DDF4 File Offset: 0x0005BFF4
	public static void Add(List<EventDelegate> list, EventDelegate ev)
	{
		EventDelegate.Add(list, ev, ev.oneShot);
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x0005DE04 File Offset: 0x0005C004
	public static void Add(List<EventDelegate> list, EventDelegate ev, bool oneShot)
	{
		if (ev.mRawDelegate || ev.target == null || string.IsNullOrEmpty(ev.methodName))
		{
			EventDelegate.Add(list, ev.mCachedCallback, oneShot);
		}
		else if (list != null)
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null && eventDelegate.Equals(ev))
				{
					return;
				}
				i++;
			}
			EventDelegate eventDelegate2 = new EventDelegate(ev.target, ev.methodName);
			eventDelegate2.oneShot = oneShot;
			if (ev.mParameters != null && ev.mParameters.Length > 0)
			{
				eventDelegate2.mParameters = new EventDelegate.Parameter[ev.mParameters.Length];
				for (int j = 0; j < ev.mParameters.Length; j++)
				{
					eventDelegate2.mParameters[j] = ev.mParameters[j];
				}
			}
			list.Add(eventDelegate2);
		}
		else
		{
			Debug.LogWarning("Attempting to add a callback to a list that's null");
		}
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x0005DF14 File Offset: 0x0005C114
	public static bool Remove(List<EventDelegate> list, EventDelegate.Callback callback)
	{
		if (list != null)
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null && eventDelegate.Equals(callback))
				{
					list.RemoveAt(i);
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x0005DF64 File Offset: 0x0005C164
	public static bool Remove(List<EventDelegate> list, EventDelegate ev)
	{
		if (list != null)
		{
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				EventDelegate eventDelegate = list[i];
				if (eventDelegate != null && eventDelegate.Equals(ev))
				{
					list.RemoveAt(i);
					return true;
				}
				i++;
			}
		}
		return false;
	}

	// Token: 0x040008C3 RID: 2243
	[SerializeField]
	private MonoBehaviour mTarget;

	// Token: 0x040008C4 RID: 2244
	[SerializeField]
	private string mMethodName;

	// Token: 0x040008C5 RID: 2245
	[SerializeField]
	private EventDelegate.Parameter[] mParameters;

	// Token: 0x040008C6 RID: 2246
	public bool oneShot;

	// Token: 0x040008C7 RID: 2247
	[NonSerialized]
	private EventDelegate.Callback mCachedCallback;

	// Token: 0x040008C8 RID: 2248
	[NonSerialized]
	private bool mRawDelegate;

	// Token: 0x040008C9 RID: 2249
	[NonSerialized]
	private bool mCached;

	// Token: 0x040008CA RID: 2250
	[NonSerialized]
	private MethodInfo mMethod;

	// Token: 0x040008CB RID: 2251
	[NonSerialized]
	private object[] mArgs;

	// Token: 0x040008CC RID: 2252
	private static int s_Hash = "EventDelegate".GetHashCode();

	// Token: 0x02000138 RID: 312
	[Serializable]
	public class Parameter
	{
		// Token: 0x06000AAE RID: 2734 RVA: 0x0005DFB4 File Offset: 0x0005C1B4
		public Parameter()
		{
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0005DFCC File Offset: 0x0005C1CC
		public Parameter(UnityEngine.Object obj, string field)
		{
			this.obj = obj;
			this.field = field;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0005E000 File Offset: 0x0005C200
		public object value
		{
			get
			{
				if (!this.cached)
				{
					this.cached = true;
					this.fieldInfo = null;
					this.propInfo = null;
					if (this.obj != null && !string.IsNullOrEmpty(this.field))
					{
						Type type = this.obj.GetType();
						this.propInfo = type.GetProperty(this.field);
						if (this.propInfo == null)
						{
							this.fieldInfo = type.GetField(this.field);
						}
					}
				}
				if (this.propInfo != null)
				{
					return this.propInfo.GetValue(this.obj, null);
				}
				if (this.fieldInfo != null)
				{
					return this.fieldInfo.GetValue(this.obj);
				}
				if (this.obj != null)
				{
					return this.obj;
				}
				if (this.expectedType.IsValueType)
				{
					return null;
				}
				return Convert.ChangeType(null, this.expectedType);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x0005E0FC File Offset: 0x0005C2FC
		public Type type
		{
			get
			{
				if (this.obj == null)
				{
					return typeof(void);
				}
				return this.obj.GetType();
			}
		}

		// Token: 0x040008CD RID: 2253
		public UnityEngine.Object obj;

		// Token: 0x040008CE RID: 2254
		public string field;

		// Token: 0x040008CF RID: 2255
		[NonSerialized]
		public Type expectedType = typeof(void);

		// Token: 0x040008D0 RID: 2256
		[NonSerialized]
		public bool cached;

		// Token: 0x040008D1 RID: 2257
		[NonSerialized]
		public PropertyInfo propInfo;

		// Token: 0x040008D2 RID: 2258
		[NonSerialized]
		public FieldInfo fieldInfo;
	}

	// Token: 0x02000B3B RID: 2875
	// (Invoke) Token: 0x06005828 RID: 22568
	public delegate void Callback();
}
