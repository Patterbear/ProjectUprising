using System;
using System.Collections;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000244 RID: 580
	public abstract class Task
	{
		// Token: 0x06000A87 RID: 2695 RVA: 0x00024034 File Offset: 0x00022234
		public virtual void OnAwake()
		{
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00024038 File Offset: 0x00022238
		public virtual void OnStart()
		{
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0002403C File Offset: 0x0002223C
		public virtual TaskStatus OnUpdate()
		{
			return TaskStatus.Success;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00024040 File Offset: 0x00022240
		public virtual void OnLateUpdate()
		{
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00024044 File Offset: 0x00022244
		public virtual void OnFixedUpdate()
		{
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00024048 File Offset: 0x00022248
		public virtual void OnEnd()
		{
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0002404C File Offset: 0x0002224C
		public virtual void OnPause(bool paused)
		{
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00024050 File Offset: 0x00022250
		public virtual float GetPriority()
		{
			return 0f;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00024058 File Offset: 0x00022258
		public virtual void OnBehaviorComplete()
		{
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0002405C File Offset: 0x0002225C
		public virtual void OnReset()
		{
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00024060 File Offset: 0x00022260
		public virtual void OnDrawGizmos()
		{
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00024064 File Offset: 0x00022264
		protected void StartCoroutine(string methodName)
		{
			this.Owner.StartTaskCoroutine(this, methodName);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00024074 File Offset: 0x00022274
		protected Coroutine StartCoroutine(IEnumerator routine)
		{
			return this.Owner.StartCoroutine(routine);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00024084 File Offset: 0x00022284
		protected Coroutine StartCoroutine(string methodName, object value)
		{
			return this.Owner.StartTaskCoroutine(this, methodName, value);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00024094 File Offset: 0x00022294
		protected void StopCoroutine(string methodName)
		{
			this.Owner.StopTaskCoroutine(methodName);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000240A4 File Offset: 0x000222A4
		protected void StopAllCoroutines()
		{
			this.Owner.StopAllTaskCoroutines();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000240B4 File Offset: 0x000222B4
		public virtual void OnCollisionEnter(Collision collision)
		{
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000240B8 File Offset: 0x000222B8
		public virtual void OnCollisionExit(Collision collision)
		{
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000240BC File Offset: 0x000222BC
		public virtual void OnCollisionStay(Collision collision)
		{
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000240C0 File Offset: 0x000222C0
		public virtual void OnTriggerEnter(Collider other)
		{
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000240C4 File Offset: 0x000222C4
		public virtual void OnTriggerExit(Collider other)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000240C8 File Offset: 0x000222C8
		public virtual void OnTriggerStay(Collider other)
		{
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000240CC File Offset: 0x000222CC
		public virtual void OnCollisionEnter2D(Collision2D collision)
		{
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000240D0 File Offset: 0x000222D0
		public virtual void OnCollisionExit2D(Collision2D collision)
		{
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000240D4 File Offset: 0x000222D4
		public virtual void OnCollisionStay2D(Collision2D collision)
		{
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x000240D8 File Offset: 0x000222D8
		public virtual void OnTriggerEnter2D(Collider2D other)
		{
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000240DC File Offset: 0x000222DC
		public virtual void OnTriggerExit2D(Collider2D other)
		{
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x000240E0 File Offset: 0x000222E0
		public virtual void OnTriggerStay2D(Collider2D other)
		{
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000240E4 File Offset: 0x000222E4
		public virtual void OnControllerColliderHit(ControllerColliderHit hit)
		{
		}

		// Token: 0x17000088 RID: 136
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x000240E8 File Offset: 0x000222E8
		public GameObject GameObject
		{
			set
			{
				this.gameObject = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000240F4 File Offset: 0x000222F4
		public Transform Transform
		{
			set
			{
				this.transform = value;
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00024100 File Offset: 0x00022300
		protected T GetComponent<T>() where T : Component
		{
			return this.gameObject.GetComponent<T>();
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00024110 File Offset: 0x00022310
		protected Component GetComponent(Type type)
		{
			return this.gameObject.GetComponent(type);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00024120 File Offset: 0x00022320
		protected GameObject GetDefaultGameObject(GameObject go)
		{
			if (go == null)
			{
				return this.gameObject;
			}
			return go;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00024138 File Offset: 0x00022338
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00024140 File Offset: 0x00022340
		public Behavior Owner
		{
			get
			{
				return this.owner;
			}
			set
			{
				this.owner = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0002414C File Offset: 0x0002234C
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x00024154 File Offset: 0x00022354
		public int ID
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00024160 File Offset: 0x00022360
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x00024168 File Offset: 0x00022368
		public string FriendlyName
		{
			get
			{
				return this.friendlyName;
			}
			set
			{
				this.friendlyName = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x00024174 File Offset: 0x00022374
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x0002417C File Offset: 0x0002237C
		public bool IsInstant
		{
			get
			{
				return this.instant;
			}
			set
			{
				this.instant = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00024188 File Offset: 0x00022388
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x00024190 File Offset: 0x00022390
		public int ReferenceID
		{
			get
			{
				return this.referenceID;
			}
			set
			{
				this.referenceID = value;
			}
		}

		// Token: 0x040007D4 RID: 2004
		protected GameObject gameObject;

		// Token: 0x040007D5 RID: 2005
		protected Transform transform;

		// Token: 0x040007D6 RID: 2006
		[SerializeField]
		private Behavior owner;

		// Token: 0x040007D7 RID: 2007
		[SerializeField]
		private int id = -1;

		// Token: 0x040007D8 RID: 2008
		[SerializeField]
		private string friendlyName = string.Empty;

		// Token: 0x040007D9 RID: 2009
		[SerializeField]
		private bool instant = true;

		// Token: 0x040007DA RID: 2010
		private int referenceID = -1;
	}
}
