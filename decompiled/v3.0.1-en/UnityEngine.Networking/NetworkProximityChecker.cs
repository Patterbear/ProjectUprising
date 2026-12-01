using System;
using System.Collections.Generic;

namespace UnityEngine.Networking
{
	// Token: 0x0200002C RID: 44
	[AddComponentMenu("Network/NetworkProximityChecker")]
	[RequireComponent(typeof(NetworkIdentity))]
	public class NetworkProximityChecker : NetworkBehaviour
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000F2E0 File Offset: 0x0000D4E0
		private void Update()
		{
			if (!NetworkServer.active)
			{
				return;
			}
			if (Time.time - this.m_VisUpdateTime > this.visUpdateInterval)
			{
				base.GetComponent<NetworkIdentity>().RebuildObservers(false);
				this.m_VisUpdateTime = Time.time;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000F31C File Offset: 0x0000D51C
		public override bool OnCheckObserver(NetworkConnection newObserver)
		{
			if (this.forceHidden)
			{
				return false;
			}
			GameObject gameObject = null;
			foreach (PlayerController playerController in newObserver.playerControllers)
			{
				if (playerController != null && playerController.gameObject != null)
				{
					gameObject = playerController.gameObject;
					break;
				}
			}
			if (gameObject == null)
			{
				return false;
			}
			Vector3 position = gameObject.transform.position;
			return (position - base.transform.position).magnitude < (float)this.visRange;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000F3E0 File Offset: 0x0000D5E0
		public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
		{
			if (this.forceHidden)
			{
				NetworkIdentity component = base.GetComponent<NetworkIdentity>();
				if (component.connectionToClient != null)
				{
					observers.Add(component.connectionToClient);
				}
				return true;
			}
			NetworkProximityChecker.CheckMethod checkMethod = this.checkMethod;
			if (checkMethod == NetworkProximityChecker.CheckMethod.Physics3D)
			{
				Collider[] array = Physics.OverlapSphere(base.transform.position, (float)this.visRange);
				foreach (Collider collider in array)
				{
					NetworkIdentity component2 = collider.GetComponent<NetworkIdentity>();
					if (component2 != null && component2.connectionToClient != null)
					{
						observers.Add(component2.connectionToClient);
					}
				}
				return true;
			}
			if (checkMethod != NetworkProximityChecker.CheckMethod.Physics2D)
			{
				return false;
			}
			Collider2D[] array3 = Physics2D.OverlapCircleAll(base.transform.position, (float)this.visRange);
			foreach (Collider2D collider2D in array3)
			{
				NetworkIdentity component3 = collider2D.GetComponent<NetworkIdentity>();
				if (component3 != null && component3.connectionToClient != null)
				{
					observers.Add(component3.connectionToClient);
				}
			}
			return true;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000F514 File Offset: 0x0000D714
		public override void OnSetLocalVisibility(bool vis)
		{
			NetworkProximityChecker.SetVis(base.gameObject, vis);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000F524 File Offset: 0x0000D724
		private static void SetVis(GameObject go, bool vis)
		{
			foreach (Renderer renderer in go.GetComponents<Renderer>())
			{
				renderer.enabled = vis;
			}
			for (int j = 0; j < go.transform.childCount; j++)
			{
				Transform child = go.transform.GetChild(j);
				NetworkProximityChecker.SetVis(child.gameObject, vis);
			}
		}

		// Token: 0x04000165 RID: 357
		public int visRange = 10;

		// Token: 0x04000166 RID: 358
		public float visUpdateInterval = 1f;

		// Token: 0x04000167 RID: 359
		public NetworkProximityChecker.CheckMethod checkMethod;

		// Token: 0x04000168 RID: 360
		public bool forceHidden;

		// Token: 0x04000169 RID: 361
		private float m_VisUpdateTime;

		// Token: 0x0200002D RID: 45
		public enum CheckMethod
		{
			// Token: 0x0400016B RID: 363
			Physics3D,
			// Token: 0x0400016C RID: 364
			Physics2D
		}
	}
}
