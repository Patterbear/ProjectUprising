using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200001E RID: 30
	public abstract class GraphModifier : MonoBehaviour
	{
		// Token: 0x06000156 RID: 342 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public static void FindAllModifiers()
		{
			GraphModifier[] array = UnityEngine.Object.FindObjectsOfType(typeof(GraphModifier)) as GraphModifier[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnEnable();
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000DAAC File Offset: 0x0000BCAC
		public static void TriggerEvent(GraphModifier.EventType type)
		{
			if (!Application.isPlaying)
			{
				GraphModifier.FindAllModifiers();
			}
			GraphModifier graphModifier = GraphModifier.root;
			switch (type)
			{
			case GraphModifier.EventType.PostScan:
				while (graphModifier != null)
				{
					graphModifier.OnPostScan();
					graphModifier = graphModifier.next;
				}
				break;
			case GraphModifier.EventType.PreScan:
				while (graphModifier != null)
				{
					graphModifier.OnPreScan();
					graphModifier = graphModifier.next;
				}
				break;
			default:
				if (type != GraphModifier.EventType.PostUpdate)
				{
					if (type == GraphModifier.EventType.PostCacheLoad)
					{
						while (graphModifier != null)
						{
							graphModifier.OnPostCacheLoad();
							graphModifier = graphModifier.next;
						}
					}
				}
				else
				{
					while (graphModifier != null)
					{
						graphModifier.OnGraphsPostUpdate();
						graphModifier = graphModifier.next;
					}
				}
				break;
			case GraphModifier.EventType.LatePostScan:
				while (graphModifier != null)
				{
					graphModifier.OnLatePostScan();
					graphModifier = graphModifier.next;
				}
				break;
			case GraphModifier.EventType.PreUpdate:
				while (graphModifier != null)
				{
					graphModifier.OnGraphsPreUpdate();
					graphModifier = graphModifier.next;
				}
				break;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
		protected virtual void OnEnable()
		{
			this.OnDisable();
			if (GraphModifier.root == null)
			{
				GraphModifier.root = this;
			}
			else
			{
				this.next = GraphModifier.root;
				GraphModifier.root.prev = this;
				GraphModifier.root = this;
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000DC20 File Offset: 0x0000BE20
		protected virtual void OnDisable()
		{
			if (GraphModifier.root == this)
			{
				GraphModifier.root = this.next;
				if (GraphModifier.root != null)
				{
					GraphModifier.root.prev = null;
				}
			}
			else
			{
				if (this.prev != null)
				{
					this.prev.next = this.next;
				}
				if (this.next != null)
				{
					this.next.prev = this.prev;
				}
			}
			this.prev = null;
			this.next = null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000DCBC File Offset: 0x0000BEBC
		public virtual void OnPostScan()
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		public virtual void OnPreScan()
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		public virtual void OnLatePostScan()
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public virtual void OnPostCacheLoad()
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000DCCC File Offset: 0x0000BECC
		public virtual void OnGraphsPreUpdate()
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		public virtual void OnGraphsPostUpdate()
		{
		}

		// Token: 0x0400012F RID: 303
		private static GraphModifier root;

		// Token: 0x04000130 RID: 304
		private GraphModifier prev;

		// Token: 0x04000131 RID: 305
		private GraphModifier next;

		// Token: 0x0200001F RID: 31
		public enum EventType
		{
			// Token: 0x04000133 RID: 307
			PostScan = 1,
			// Token: 0x04000134 RID: 308
			PreScan,
			// Token: 0x04000135 RID: 309
			LatePostScan = 4,
			// Token: 0x04000136 RID: 310
			PreUpdate = 8,
			// Token: 0x04000137 RID: 311
			PostUpdate = 16,
			// Token: 0x04000138 RID: 312
			PostCacheLoad = 32
		}
	}
}
