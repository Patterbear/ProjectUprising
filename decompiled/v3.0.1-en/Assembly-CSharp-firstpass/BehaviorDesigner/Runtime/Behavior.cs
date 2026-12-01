using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x020001FD RID: 509
	[Serializable]
	public abstract class Behavior : MonoBehaviour, IBehavior
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x000195F8 File Offset: 0x000177F8
		public Behavior()
		{
			this.mBehaviorSource = new BehaviorSource(this);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000860 RID: 2144 RVA: 0x0001962C File Offset: 0x0001782C
		// (remove) Token: 0x06000861 RID: 2145 RVA: 0x00019648 File Offset: 0x00017848
		public event Behavior.BehaviorHandler OnBehaviorStart;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000862 RID: 2146 RVA: 0x00019664 File Offset: 0x00017864
		// (remove) Token: 0x06000863 RID: 2147 RVA: 0x00019680 File Offset: 0x00017880
		public event Behavior.BehaviorHandler OnBehaviorRestart;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000864 RID: 2148 RVA: 0x0001969C File Offset: 0x0001789C
		// (remove) Token: 0x06000865 RID: 2149 RVA: 0x000196B8 File Offset: 0x000178B8
		public event Behavior.BehaviorHandler OnBehaviorEnd;

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x000196D4 File Offset: 0x000178D4
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x000196DC File Offset: 0x000178DC
		public bool StartWhenEnabled
		{
			get
			{
				return this.startWhenEnabled;
			}
			set
			{
				this.startWhenEnabled = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x000196E8 File Offset: 0x000178E8
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x000196F0 File Offset: 0x000178F0
		public bool PauseWhenDisabled
		{
			get
			{
				return this.pauseWhenDisabled;
			}
			set
			{
				this.pauseWhenDisabled = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x000196FC File Offset: 0x000178FC
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x00019704 File Offset: 0x00017904
		public bool RestartWhenComplete
		{
			get
			{
				return this.restartWhenComplete;
			}
			set
			{
				this.restartWhenComplete = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x00019710 File Offset: 0x00017910
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x00019718 File Offset: 0x00017918
		public bool LogTaskChanges
		{
			get
			{
				return this.logTaskChanges;
			}
			set
			{
				this.logTaskChanges = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x00019724 File Offset: 0x00017924
		// (set) Token: 0x0600086F RID: 2159 RVA: 0x0001972C File Offset: 0x0001792C
		public int Group
		{
			get
			{
				return this.group;
			}
			set
			{
				this.group = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00019738 File Offset: 0x00017938
		// (set) Token: 0x06000871 RID: 2161 RVA: 0x00019740 File Offset: 0x00017940
		public bool ResetValuesOnRestart
		{
			get
			{
				return this.resetValuesOnRestart;
			}
			set
			{
				this.resetValuesOnRestart = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001974C File Offset: 0x0001794C
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x00019754 File Offset: 0x00017954
		public ExternalBehavior ExternalBehavior
		{
			get
			{
				return this.externalBehavior;
			}
			set
			{
				if (this.externalBehavior != value)
				{
					if (BehaviorManager.instance != null)
					{
						BehaviorManager.instance.DisableBehavior(this);
					}
					this.mBehaviorSource.HasSerialized = false;
				}
				this.externalBehavior = value;
				if (this.startWhenEnabled)
				{
					this.EnableBehavior();
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x000197B4 File Offset: 0x000179B4
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x000197BC File Offset: 0x000179BC
		public bool HasInheritedVariables
		{
			get
			{
				return this.hasInheritedVariables;
			}
			set
			{
				this.hasInheritedVariables = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x000197C8 File Offset: 0x000179C8
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x000197D8 File Offset: 0x000179D8
		public string BehaviorName
		{
			get
			{
				return this.mBehaviorSource.behaviorName;
			}
			set
			{
				this.mBehaviorSource.behaviorName = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x000197E8 File Offset: 0x000179E8
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x000197F8 File Offset: 0x000179F8
		public string BehaviorDescription
		{
			get
			{
				return this.mBehaviorSource.behaviorDescription;
			}
			set
			{
				this.mBehaviorSource.behaviorDescription = value;
			}
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00019808 File Offset: 0x00017A08
		public BehaviorSource GetBehaviorSource()
		{
			return this.mBehaviorSource;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00019810 File Offset: 0x00017A10
		public void SetBehaviorSource(BehaviorSource behaviorSource)
		{
			this.mBehaviorSource = behaviorSource;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001981C File Offset: 0x00017A1C
		public UnityEngine.Object GetObject()
		{
			return this;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00019820 File Offset: 0x00017A20
		public string GetOwnerName()
		{
			return base.gameObject.name;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x00019830 File Offset: 0x00017A30
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x00019838 File Offset: 0x00017A38
		public TaskStatus ExecutionStatus
		{
			get
			{
				return this.executionStatus;
			}
			set
			{
				this.executionStatus = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00019844 File Offset: 0x00017A44
		public bool[] HasEvent
		{
			get
			{
				return this.hasEvent;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001984C File Offset: 0x00017A4C
		public void Start()
		{
			if (this.startWhenEnabled)
			{
				this.EnableBehavior();
			}
			this.initialized = true;
			for (int i = 0; i < 15; i++)
			{
				this.hasEvent[i] = this.TaskContainsMethod(((Behavior.EventTypes)i).ToString(), this.mBehaviorSource.RootTask);
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000198A8 File Offset: 0x00017AA8
		private bool TaskContainsMethod(string methodName, Task task)
		{
			if (task == null)
			{
				return false;
			}
			MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null && task.GetType().Equals(method.DeclaringType))
			{
				return true;
			}
			if (task is ParentTask)
			{
				ParentTask parentTask = task as ParentTask;
				if (parentTask.Children != null)
				{
					for (int i = 0; i < parentTask.Children.Count; i++)
					{
						if (this.TaskContainsMethod(methodName, parentTask.Children[i]))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00019940 File Offset: 0x00017B40
		public void EnableBehavior()
		{
			Behavior.CreateBehaviorManager();
			if (BehaviorManager.instance != null)
			{
				BehaviorManager.instance.EnableBehavior(this);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00019964 File Offset: 0x00017B64
		public void DisableBehavior()
		{
			if (BehaviorManager.instance != null)
			{
				BehaviorManager.instance.DisableBehavior(this, this.pauseWhenDisabled);
				this.isPaused = this.pauseWhenDisabled;
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00019994 File Offset: 0x00017B94
		public void DisableBehavior(bool pause)
		{
			if (BehaviorManager.instance != null)
			{
				BehaviorManager.instance.DisableBehavior(this, pause);
				this.isPaused = pause;
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000199BC File Offset: 0x00017BBC
		public void OnEnable()
		{
			if (BehaviorManager.instance != null && this.isPaused)
			{
				BehaviorManager.instance.EnableBehavior(this);
				this.isPaused = false;
			}
			else if (this.startWhenEnabled && this.initialized)
			{
				this.EnableBehavior();
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00019A18 File Offset: 0x00017C18
		public void OnDestroy()
		{
			this.DisableBehavior();
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00019A20 File Offset: 0x00017C20
		public void OnDisable()
		{
			this.DisableBehavior();
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00019A28 File Offset: 0x00017C28
		public SharedVariable GetVariable(string name)
		{
			this.CheckForSerialization();
			return this.mBehaviorSource.GetVariable(name);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00019A3C File Offset: 0x00017C3C
		public void SetVariable(string name, SharedVariable item)
		{
			this.CheckForSerialization();
			this.mBehaviorSource.SetVariable(name, item);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00019A54 File Offset: 0x00017C54
		public void SetVariableValue(string name, object value)
		{
			SharedVariable variable = this.GetVariable(name);
			if (variable != null)
			{
				variable.SetValue(value);
				variable.ValueChanged();
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00019A7C File Offset: 0x00017C7C
		public List<SharedVariable> GetAllVariables()
		{
			this.CheckForSerialization();
			return this.mBehaviorSource.GetAllVariables();
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00019A90 File Offset: 0x00017C90
		private void CheckForSerialization()
		{
			if (this.ExternalBehavior != null)
			{
				this.externalBehavior.BehaviorSource.Owner = this.externalBehavior;
				this.externalBehavior.BehaviorSource.CheckForSerialization(false, this.mBehaviorSource);
			}
			else
			{
				this.mBehaviorSource.CheckForSerialization(false, null);
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00019AF0 File Offset: 0x00017CF0
		public void OnCollisionEnter(Collision collision)
		{
			if (this.hasEvent[0] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionEnter(collision, this);
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00019B1C File Offset: 0x00017D1C
		public void OnCollisionExit(Collision collision)
		{
			if (this.hasEvent[2] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionExit(collision, this);
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00019B48 File Offset: 0x00017D48
		public void OnCollisionStay(Collision collision)
		{
			if (this.hasEvent[1] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionStay(collision, this);
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00019B74 File Offset: 0x00017D74
		public void OnTriggerEnter(Collider other)
		{
			if (this.hasEvent[3] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerEnter(other, this);
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00019BA0 File Offset: 0x00017DA0
		public void OnTriggerExit(Collider other)
		{
			if (this.hasEvent[5] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerExit(other, this);
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00019BCC File Offset: 0x00017DCC
		public void OnTriggerStay(Collider other)
		{
			if (this.hasEvent[4] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerStay(other, this);
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00019BF8 File Offset: 0x00017DF8
		public void OnCollisionEnter2D(Collision2D collision)
		{
			if (this.hasEvent[6] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionEnter2D(collision, this);
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00019C24 File Offset: 0x00017E24
		public void OnCollisionExit2D(Collision2D collision)
		{
			if (this.hasEvent[8] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionExit2D(collision, this);
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00019C50 File Offset: 0x00017E50
		public void OnCollisionStay2D(Collision2D collision)
		{
			if (this.hasEvent[7] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnCollisionStay2D(collision, this);
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00019C7C File Offset: 0x00017E7C
		public void OnTriggerEnter2D(Collider2D other)
		{
			if (this.hasEvent[9] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerEnter2D(other, this);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00019CB4 File Offset: 0x00017EB4
		public void OnTriggerExit2D(Collider2D other)
		{
			if (this.hasEvent[11] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerExit2D(other, this);
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00019CEC File Offset: 0x00017EEC
		public void OnTriggerStay2D(Collider2D other)
		{
			if (this.hasEvent[10] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnTriggerStay2D(other, this);
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00019D24 File Offset: 0x00017F24
		public void OnControllerColliderHit(ControllerColliderHit hit)
		{
			if (this.hasEvent[12] && BehaviorManager.instance != null)
			{
				BehaviorManager.instance.BehaviorOnControllerColliderHit(hit, this);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00019D5C File Offset: 0x00017F5C
		public T FindTask<T>() where T : Task
		{
			return this.FindTask<T>(this.mBehaviorSource.RootTask);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00019D70 File Offset: 0x00017F70
		private T FindTask<T>(Task task) where T : Task
		{
			if (task.GetType().Equals(typeof(T)))
			{
				return (T)((object)task);
			}
			ParentTask parentTask;
			if ((parentTask = (task as ParentTask)) != null && parentTask.Children != null)
			{
				for (int i = 0; i < parentTask.Children.Count; i++)
				{
					T result = (T)((object)null);
					if ((result = this.FindTask<T>(parentTask.Children[i])) != null)
					{
						return result;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00019E00 File Offset: 0x00018000
		public List<T> FindTasks<T>() where T : Task
		{
			List<T> result = new List<T>();
			this.FindTasks<T>(this.mBehaviorSource.RootTask, ref result);
			return result;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00019E28 File Offset: 0x00018028
		private void FindTasks<T>(Task task, ref List<T> taskList) where T : Task
		{
			if (task.GetType().Equals(typeof(T)))
			{
				taskList.Add((T)((object)task));
			}
			ParentTask parentTask;
			if ((parentTask = (task as ParentTask)) != null && parentTask.Children != null)
			{
				for (int i = 0; i < parentTask.Children.Count; i++)
				{
					this.FindTasks<T>(parentTask.Children[i], ref taskList);
				}
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00019EA4 File Offset: 0x000180A4
		public Task FindTaskWithName(string taskName)
		{
			return this.FindTaskWithName(taskName, this.mBehaviorSource.RootTask);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00019EB8 File Offset: 0x000180B8
		private Task FindTaskWithName(string taskName, Task task)
		{
			if (task.FriendlyName.Equals(taskName))
			{
				return task;
			}
			ParentTask parentTask;
			if ((parentTask = (task as ParentTask)) != null && parentTask.Children != null)
			{
				for (int i = 0; i < parentTask.Children.Count; i++)
				{
					Task result;
					if ((result = this.FindTaskWithName(taskName, parentTask.Children[i])) != null)
					{
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00019F2C File Offset: 0x0001812C
		public List<Task> FindTasksWithName(string taskName)
		{
			List<Task> result = new List<Task>();
			this.FindTasksWithName(taskName, this.mBehaviorSource.RootTask, ref result);
			return result;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00019F54 File Offset: 0x00018154
		private void FindTasksWithName(string taskName, Task task, ref List<Task> taskList)
		{
			if (task.FriendlyName.Equals(taskName))
			{
				taskList.Add(task);
			}
			ParentTask parentTask;
			if ((parentTask = (task as ParentTask)) != null && parentTask.Children != null)
			{
				for (int i = 0; i < parentTask.Children.Count; i++)
				{
					this.FindTasksWithName(taskName, parentTask.Children[i], ref taskList);
				}
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00019FC4 File Offset: 0x000181C4
		public List<Task> GetActiveTasks()
		{
			if (BehaviorManager.instance == null)
			{
				return null;
			}
			return BehaviorManager.instance.GetActiveTasks(this);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00019FE4 File Offset: 0x000181E4
		public Coroutine StartTaskCoroutine(Task task, string methodName)
		{
			MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				Debug.LogError("Unable to start coroutine " + methodName + ": method not found");
				return null;
			}
			if (this.activeTaskCoroutines == null)
			{
				this.activeTaskCoroutines = new Dictionary<string, List<TaskCoroutine>>();
			}
			TaskCoroutine taskCoroutine = new TaskCoroutine(this, (IEnumerator)method.Invoke(task, new object[0]), methodName);
			if (this.activeTaskCoroutines.ContainsKey(methodName))
			{
				List<TaskCoroutine> list = this.activeTaskCoroutines[methodName];
				list.Add(taskCoroutine);
				this.activeTaskCoroutines[methodName] = list;
			}
			else
			{
				List<TaskCoroutine> list2 = new List<TaskCoroutine>();
				list2.Add(taskCoroutine);
				this.activeTaskCoroutines.Add(methodName, list2);
			}
			return taskCoroutine.Coroutine;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0001A0A4 File Offset: 0x000182A4
		public Coroutine StartTaskCoroutine(Task task, string methodName, object value)
		{
			MethodInfo method = task.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				Debug.LogError("Unable to start coroutine " + methodName + ": method not found");
				return null;
			}
			if (this.activeTaskCoroutines == null)
			{
				this.activeTaskCoroutines = new Dictionary<string, List<TaskCoroutine>>();
			}
			TaskCoroutine taskCoroutine = new TaskCoroutine(this, (IEnumerator)method.Invoke(task, new object[]
			{
				value
			}), methodName);
			if (this.activeTaskCoroutines.ContainsKey(methodName))
			{
				List<TaskCoroutine> list = this.activeTaskCoroutines[methodName];
				list.Add(taskCoroutine);
				this.activeTaskCoroutines[methodName] = list;
			}
			else
			{
				List<TaskCoroutine> list2 = new List<TaskCoroutine>();
				list2.Add(taskCoroutine);
				this.activeTaskCoroutines.Add(methodName, list2);
			}
			return taskCoroutine.Coroutine;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0001A168 File Offset: 0x00018368
		public void StopTaskCoroutine(string methodName)
		{
			if (!this.activeTaskCoroutines.ContainsKey(methodName))
			{
				return;
			}
			List<TaskCoroutine> list = this.activeTaskCoroutines[methodName];
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Stop();
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0001A1B8 File Offset: 0x000183B8
		public void StopAllTaskCoroutines()
		{
			base.StopAllCoroutines();
			foreach (KeyValuePair<string, List<TaskCoroutine>> keyValuePair in this.activeTaskCoroutines)
			{
				List<TaskCoroutine> value = keyValuePair.Value;
				for (int i = 0; i < value.Count; i++)
				{
					value[i].Stop();
				}
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0001A248 File Offset: 0x00018448
		public void TaskCoroutineEnded(TaskCoroutine taskCoroutine, string coroutineName)
		{
			if (this.activeTaskCoroutines.ContainsKey(coroutineName))
			{
				List<TaskCoroutine> list = this.activeTaskCoroutines[coroutineName];
				if (list.Count == 1)
				{
					this.activeTaskCoroutines.Remove(coroutineName);
				}
				else
				{
					list.Remove(taskCoroutine);
					this.activeTaskCoroutines[coroutineName] = list;
				}
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0001A2A8 File Offset: 0x000184A8
		public void OnBehaviorStarted()
		{
			if (this.OnBehaviorStart != null)
			{
				this.OnBehaviorStart();
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0001A2C0 File Offset: 0x000184C0
		public void OnBehaviorRestarted()
		{
			if (this.OnBehaviorRestart != null)
			{
				this.OnBehaviorRestart();
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0001A2D8 File Offset: 0x000184D8
		public void OnBehaviorEnded()
		{
			if (this.OnBehaviorEnd != null)
			{
				this.OnBehaviorEnd();
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0001A2F0 File Offset: 0x000184F0
		private void RegisterEvent(string name, Delegate handler)
		{
			if (this.eventTable == null)
			{
				this.eventTable = new Dictionary<Type, Dictionary<string, Delegate>>();
			}
			Dictionary<string, Delegate> dictionary;
			if (!this.eventTable.TryGetValue(handler.GetType(), out dictionary))
			{
				dictionary = new Dictionary<string, Delegate>();
				this.eventTable.Add(handler.GetType(), dictionary);
			}
			Delegate a;
			if (dictionary.TryGetValue(name, out a))
			{
				dictionary[name] = Delegate.Combine(a, handler);
			}
			else
			{
				dictionary.Add(name, handler);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0001A36C File Offset: 0x0001856C
		public void RegisterEvent(string name, System.Action handler)
		{
			this.RegisterEvent(name, handler);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0001A378 File Offset: 0x00018578
		public void RegisterEvent<T>(string name, Action<T> handler)
		{
			this.RegisterEvent(name, handler);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0001A384 File Offset: 0x00018584
		public void RegisterEvent<T, U>(string name, Action<T, U> handler)
		{
			this.RegisterEvent(name, handler);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0001A390 File Offset: 0x00018590
		public void RegisterEvent<T, U, V>(string name, Action<T, U, V> handler)
		{
			this.RegisterEvent(name, handler);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0001A39C File Offset: 0x0001859C
		private Delegate GetDelegate(string name, Type type)
		{
			Dictionary<string, Delegate> dictionary;
			Delegate result;
			if (this.eventTable != null && this.eventTable.TryGetValue(type, out dictionary) && dictionary.TryGetValue(name, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0001A3D8 File Offset: 0x000185D8
		public void SendEvent(string name)
		{
			System.Action action = this.GetDelegate(name, typeof(System.Action)) as System.Action;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0001A408 File Offset: 0x00018608
		public void SendEvent<T>(string name, T arg1)
		{
			Action<T> action = this.GetDelegate(name, typeof(Action<T>)) as Action<T>;
			if (action != null)
			{
				action(arg1);
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0001A43C File Offset: 0x0001863C
		public void SendEvent<T, U>(string name, T arg1, U arg2)
		{
			Action<T, U> action = this.GetDelegate(name, typeof(Action<T, U>)) as Action<T, U>;
			if (action != null)
			{
				action(arg1, arg2);
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0001A470 File Offset: 0x00018670
		public void SendEvent<T, U, V>(string name, T arg1, U arg2, V arg3)
		{
			Action<T, U, V> action = this.GetDelegate(name, typeof(Action<T, U, V>)) as Action<T, U, V>;
			if (action != null)
			{
				action(arg1, arg2, arg3);
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0001A4A4 File Offset: 0x000186A4
		private void UnregisterEvent(string name, Delegate handler)
		{
			Dictionary<string, Delegate> dictionary;
			Delegate source;
			if (this.eventTable.TryGetValue(handler.GetType(), out dictionary) && dictionary.TryGetValue(name, out source))
			{
				dictionary[name] = Delegate.Remove(source, handler);
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0001A4E8 File Offset: 0x000186E8
		public void UnregisterEvent(string name, System.Action handler)
		{
			this.UnregisterEvent(name, handler);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001A4F4 File Offset: 0x000186F4
		public void UnregisterEvent<T>(string name, Action<T> handler)
		{
			this.UnregisterEvent(name, handler);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0001A500 File Offset: 0x00018700
		public void UnregisterEvent<T, U>(string name, Action<T, U> handler)
		{
			this.UnregisterEvent(name, handler);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0001A50C File Offset: 0x0001870C
		public void UnregisterEvent<T, U, V>(string name, Action<T, U, V> handler)
		{
			this.UnregisterEvent(name, handler);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0001A518 File Offset: 0x00018718
		public void SaveResetValues()
		{
			if (this.defaultValues == null)
			{
				this.defaultValues = new List<Dictionary<string, object>>();
				this.defaultVariableValues = new Dictionary<string, object>();
				this.SaveValues();
			}
			else
			{
				this.ResetValues();
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0001A558 File Offset: 0x00018758
		private void SaveValues()
		{
			List<SharedVariable> allVariables = this.mBehaviorSource.GetAllVariables();
			for (int i = 0; i < allVariables.Count; i++)
			{
				this.defaultVariableValues.Add(allVariables[i].Name, allVariables[i].GetValue());
			}
			this.SaveValue(this.mBehaviorSource.RootTask);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0001A5BC File Offset: 0x000187BC
		private void SaveValue(Task task)
		{
			if (task == null)
			{
				return;
			}
			FieldInfo[] publicFields = TaskUtility.GetPublicFields(task.GetType());
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			int i = 0;
			while (i < publicFields.Length)
			{
				object value = publicFields[i].GetValue(task);
				if (!(value is SharedVariable))
				{
					goto IL_5A;
				}
				SharedVariable sharedVariable = value as SharedVariable;
				if (!sharedVariable.IsGlobal && !sharedVariable.IsShared)
				{
					goto IL_5A;
				}
				IL_71:
				i++;
				continue;
				IL_5A:
				dictionary.Add(publicFields[i].Name, publicFields[i].GetValue(task));
				goto IL_71;
			}
			this.defaultValues.Add(dictionary);
			if (task is ParentTask)
			{
				ParentTask parentTask = task as ParentTask;
				if (parentTask.Children != null)
				{
					for (int j = 0; j < parentTask.Children.Count; j++)
					{
						this.SaveValue(parentTask.Children[j]);
					}
				}
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0001A6A8 File Offset: 0x000188A8
		private void ResetValues()
		{
			foreach (KeyValuePair<string, object> keyValuePair in this.defaultVariableValues)
			{
				this.SetVariableValue(keyValuePair.Key, keyValuePair.Value);
			}
			int num = 0;
			this.ResetValue(this.mBehaviorSource.RootTask, ref num);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0001A730 File Offset: 0x00018930
		private void ResetValue(Task task, ref int index)
		{
			if (task == null)
			{
				return;
			}
			Dictionary<string, object> dictionary = this.defaultValues[index];
			index++;
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				FieldInfo field = task.GetType().GetField(keyValuePair.Key);
				if (field != null)
				{
					field.SetValue(task, keyValuePair.Value);
				}
			}
			if (task is ParentTask)
			{
				ParentTask parentTask = task as ParentTask;
				if (parentTask.Children != null)
				{
					for (int i = 0; i < parentTask.Children.Count; i++)
					{
						this.ResetValue(parentTask.Children[i], ref index);
					}
				}
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0001A824 File Offset: 0x00018A24
		public override string ToString()
		{
			return this.mBehaviorSource.ToString();
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0001A834 File Offset: 0x00018A34
		public static BehaviorManager CreateBehaviorManager()
		{
			if (BehaviorManager.instance == null && Application.isPlaying)
			{
				return new GameObject
				{
					name = "Behavior Manager"
				}.AddComponent<BehaviorManager>();
			}
			return null;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0001A874 File Offset: 0x00018A74
		virtual int GetInstanceID()
		{
			return base.GetInstanceID();
		}

		// Token: 0x040006CE RID: 1742
		[SerializeField]
		private bool startWhenEnabled = true;

		// Token: 0x040006CF RID: 1743
		[SerializeField]
		private bool pauseWhenDisabled;

		// Token: 0x040006D0 RID: 1744
		[SerializeField]
		private bool restartWhenComplete;

		// Token: 0x040006D1 RID: 1745
		[SerializeField]
		private bool logTaskChanges;

		// Token: 0x040006D2 RID: 1746
		[SerializeField]
		private int group;

		// Token: 0x040006D3 RID: 1747
		[SerializeField]
		private bool resetValuesOnRestart;

		// Token: 0x040006D4 RID: 1748
		[SerializeField]
		private ExternalBehavior externalBehavior;

		// Token: 0x040006D5 RID: 1749
		[SerializeField]
		private bool hasInheritedVariables;

		// Token: 0x040006D6 RID: 1750
		[SerializeField]
		private BehaviorSource mBehaviorSource;

		// Token: 0x040006D7 RID: 1751
		private bool isPaused;

		// Token: 0x040006D8 RID: 1752
		private TaskStatus executionStatus;

		// Token: 0x040006D9 RID: 1753
		private bool initialized;

		// Token: 0x040006DA RID: 1754
		private List<Dictionary<string, object>> defaultValues;

		// Token: 0x040006DB RID: 1755
		private Dictionary<string, object> defaultVariableValues;

		// Token: 0x040006DC RID: 1756
		private bool[] hasEvent = new bool[15];

		// Token: 0x040006DD RID: 1757
		private Dictionary<string, List<TaskCoroutine>> activeTaskCoroutines;

		// Token: 0x040006DE RID: 1758
		private Dictionary<Type, Dictionary<string, Delegate>> eventTable;

		// Token: 0x020001FE RID: 510
		public enum EventTypes
		{
			// Token: 0x040006E3 RID: 1763
			OnCollisionEnter,
			// Token: 0x040006E4 RID: 1764
			OnCollisionStay,
			// Token: 0x040006E5 RID: 1765
			OnCollisionExit,
			// Token: 0x040006E6 RID: 1766
			OnTriggerEnter,
			// Token: 0x040006E7 RID: 1767
			OnTriggerStay,
			// Token: 0x040006E8 RID: 1768
			OnTriggerExit,
			// Token: 0x040006E9 RID: 1769
			OnCollisionEnter2D,
			// Token: 0x040006EA RID: 1770
			OnCollisionStay2D,
			// Token: 0x040006EB RID: 1771
			OnCollisionExit2D,
			// Token: 0x040006EC RID: 1772
			OnTriggerEnter2D,
			// Token: 0x040006ED RID: 1773
			OnTriggerStay2D,
			// Token: 0x040006EE RID: 1774
			OnTriggerExit2D,
			// Token: 0x040006EF RID: 1775
			OnControllerColliderHit,
			// Token: 0x040006F0 RID: 1776
			OnLateUpdate,
			// Token: 0x040006F1 RID: 1777
			OnFixedUpdate,
			// Token: 0x040006F2 RID: 1778
			None
		}

		// Token: 0x02000912 RID: 2322
		// (Invoke) Token: 0x06003C19 RID: 15385
		public delegate void BehaviorHandler();
	}
}
