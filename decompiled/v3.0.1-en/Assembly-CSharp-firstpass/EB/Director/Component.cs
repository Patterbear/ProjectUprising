using System;
using System.Collections.Generic;
using EB.Director.Runtime;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020003B4 RID: 948
	public class Component : MonoBehaviour
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x00063480 File Offset: 0x00061680
		public List<GroupInstance> Instances
		{
			get
			{
				return this._instances;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x00063488 File Offset: 0x00061688
		public bool IsPlaying
		{
			get
			{
				return this._playing;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x00063490 File Offset: 0x00061690
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x00063498 File Offset: 0x00061698
		public float PlayTime
		{
			get
			{
				return this._playTime;
			}
			set
			{
				this._playTime = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x000634A4 File Offset: 0x000616A4
		public virtual bool IsPaused
		{
			get
			{
				return this._paused;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x000634AC File Offset: 0x000616AC
		// (set) Token: 0x06001785 RID: 6021 RVA: 0x000634B4 File Offset: 0x000616B4
		public GameObject DirectorCamera { get; set; }

		// Token: 0x06001786 RID: 6022 RVA: 0x000634C0 File Offset: 0x000616C0
		public string[] GetEvents()
		{
			List<string> list = new List<string>();
			Group groupByType = this.GetGroupByType(GroupType.Event);
			if (groupByType != null)
			{
				foreach (Track track in groupByType.tracks)
				{
					if (track.type == TrackType.Event)
					{
						foreach (KeyFrame keyFrame in track.frames)
						{
							string stringValue = keyFrame.StringValue;
							if (!list.Contains(stringValue))
							{
								list.Add(stringValue);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000635B4 File Offset: 0x000617B4
		public Group GetGroupByType(GroupType type)
		{
			foreach (Group group in this.Groups)
			{
				if (group.type == type)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0006362C File Offset: 0x0006182C
		public GroupInstance GetGroupInstanceById(int id)
		{
			foreach (GroupInstance groupInstance in this._instances)
			{
				if (groupInstance._group.id == id)
				{
					return groupInstance;
				}
			}
			return null;
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x000636A8 File Offset: 0x000618A8
		public Group GetGroupById(int id)
		{
			foreach (Group group in this.Groups)
			{
				if (group.id == id)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x00063720 File Offset: 0x00061920
		public bool AddGroup(Group group)
		{
			if (!Utils.HasGroupInput(group.type) && this.GetGroupByType(group.type) != null)
			{
				return false;
			}
			group.id = this._nextId++;
			this.Groups.Add(group);
			this.Groups.Sort(delegate(Group group1, Group group2)
			{
				if (group1.type == group2.type)
				{
					return group1.id - group2.id;
				}
				return group1.type - group2.type;
			});
			return true;
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0006379C File Offset: 0x0006199C
		public void Pause()
		{
			this._paused = true;
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x000637A8 File Offset: 0x000619A8
		public void Resume()
		{
			this._paused = false;
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000637B4 File Offset: 0x000619B4
		public void FireEvent(string eventName)
		{
			Trigger trigger;
			if (this._action != null && this._events.TryGetValue(eventName, out trigger))
			{
				trigger.Invoke();
			}
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000637E8 File Offset: 0x000619E8
		public void Bind(SequenceAction_Director action)
		{
			this._action = action;
			this._events.Clear();
			string[] events = this.GetEvents();
			action.Events = new Trigger[events.Length];
			for (int i = 0; i < events.Length; i++)
			{
				action.Events[i] = new Trigger();
				this._events[events[i]] = action.Events[i];
			}
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x00063854 File Offset: 0x00061A54
		public void Play()
		{
			this._paused = false;
			if (!this._playing)
			{
				this._instances.Clear();
				int num = 0;
				foreach (Group group in this.Groups)
				{
					Variable variable = Variable.Null;
					if (Utils.HasGroupInput(group.type) && this._action != null)
					{
						if (num < this._action.Groups.Length)
						{
							variable = this._action.Groups[num];
						}
						num++;
					}
					GroupInstance item = new GroupInstance(this, group, variable);
					this._instances.Add(item);
				}
				if (this._action != null)
				{
					this._action.Started.Invoke();
				}
				this._playTime = 0f;
				this._playRealTime = Time.realtimeSinceStartup;
				this._playing = true;
				this._doStop = false;
				this._inUpdate = false;
				this.OnPlay();
				this.UpdateTracks(0f);
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x00063988 File Offset: 0x00061B88
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x00063994 File Offset: 0x00061B94
		public void Stop(bool notify)
		{
			if (this._inUpdate)
			{
				this._doStop = true;
				return;
			}
			if (this._playing)
			{
				foreach (GroupInstance groupInstance in this._instances)
				{
					groupInstance.Restore();
				}
				this._instances.Clear();
				this._playing = false;
				this._doStop = false;
				this.OnStop();
				if (this._action != null && notify)
				{
					this._action.Stopped.Invoke();
				}
			}
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00063A58 File Offset: 0x00061C58
		public virtual void OnPlay()
		{
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x00063A5C File Offset: 0x00061C5C
		public virtual void OnStop()
		{
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x00063A60 File Offset: 0x00061C60
		public void LateUpdate()
		{
			float num = Time.realtimeSinceStartup - this._playRealTime;
			this._playRealTime = Time.realtimeSinceStartup;
			num = Mathf.Min(num, 1f);
			this.UpdateTracks(num);
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00063A98 File Offset: 0x00061C98
		public void UpdateTracks(float dT)
		{
			if (this._playing)
			{
				this._playTime += ((!this.IsPaused) ? (dT * this._playSpeed) : 0f);
				bool flag = false;
				if (this._playTime > this.Length)
				{
					this._playTime = this.Length;
					flag = true;
				}
				float frameTime = this._playTime * 15f;
				this._inUpdate = true;
				foreach (GroupInstance groupInstance in this._instances)
				{
					groupInstance.Update(frameTime);
				}
				this._inUpdate = false;
				if (flag || this._doStop)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x04000F02 RID: 3842
		public const int kFPS = 15;

		// Token: 0x04000F03 RID: 3843
		public float Length = 10f;

		// Token: 0x04000F04 RID: 3844
		public int _nextId = 1;

		// Token: 0x04000F05 RID: 3845
		public List<Group> Groups = new List<Group>();

		// Token: 0x04000F06 RID: 3846
		private bool _playing;

		// Token: 0x04000F07 RID: 3847
		private bool _paused;

		// Token: 0x04000F08 RID: 3848
		private bool _inUpdate;

		// Token: 0x04000F09 RID: 3849
		private bool _doStop;

		// Token: 0x04000F0A RID: 3850
		private float _playSpeed = 1f;

		// Token: 0x04000F0B RID: 3851
		private float _playTime;

		// Token: 0x04000F0C RID: 3852
		private float _playRealTime;

		// Token: 0x04000F0D RID: 3853
		private SequenceAction_Director _action;

		// Token: 0x04000F0E RID: 3854
		private List<GroupInstance> _instances = new List<GroupInstance>();

		// Token: 0x04000F0F RID: 3855
		private Dictionary<string, Trigger> _events = new Dictionary<string, Trigger>();
	}
}
