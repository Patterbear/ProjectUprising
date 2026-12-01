using System;
using System.Reflection;
using EB.Sparx;
using UnityEngine;

namespace EB.Replication
{
	// Token: 0x02000423 RID: 1059
	[AddComponentMenu("Replication/View")]
	public class View : MonoBehaviour
	{
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00070030 File Offset: 0x0006E230
		// (set) Token: 0x06001A22 RID: 6690 RVA: 0x00070038 File Offset: 0x0006E238
		public ViewId viewId { get; private set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00070044 File Offset: 0x0006E244
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x0007004C File Offset: 0x0006E24C
		public uint instantiatorId { get; private set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x00070058 File Offset: 0x0006E258
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x00070060 File Offset: 0x0006E260
		public int lastHash { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x0007006C File Offset: 0x0006E26C
		public bool isMine
		{
			get
			{
				return Manager.IsMine(this.viewId);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x0007007C File Offset: 0x0006E27C
		public uint ownerId
		{
			get
			{
				return this.viewId.p;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x00070098 File Offset: 0x0006E298
		public Player ownerPlayer
		{
			get
			{
				return Manager.GetPlayer(this.viewId.p);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x000700B8 File Offset: 0x0006E2B8
		public Player instantiatorPlayer
		{
			get
			{
				return Manager.GetPlayer(this.instantiatorId);
			}
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x000700C8 File Offset: 0x0006E2C8
		public void AllocateId()
		{
			try
			{
				this.viewId = Manager.Register(this);
			}
			catch (Exception)
			{
				Debug.LogWarning("Could not register replication view. Do you have a Sparx game?", new object[0]);
			}
			this.instantiatorId = this.viewId.p;
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x0007012C File Offset: 0x0006E32C
		private void OnDestroy()
		{
			Manager.Unregister(this);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00070134 File Offset: 0x0006E334
		public void Unregister()
		{
			Manager.Unregister(this);
			this.viewId = default(ViewId);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x00070158 File Offset: 0x0006E358
		public void TransferOwnership()
		{
			Manager.Unregister(this);
			this.viewId = Manager.Register(this);
			if (this.observed != null)
			{
				this.observed.SendMessage("OnTransferedOwnership", SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0007019C File Offset: 0x0006E39C
		public void RPC(string name, RPCMode mode, params object[] args)
		{
			if (this.observed != null)
			{
				Type type = this.observed.GetType();
				if (type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null)
				{
					Manager.ViewRPC(name, this.viewId, mode, args);
				}
				else
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"skipping rpc (",
						name,
						") on type  ",
						this.observed.GetType()
					}), new object[0]);
				}
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00070220 File Offset: 0x0006E420
		public void Serialize(BitStream bs)
		{
			if (this.observed == null)
			{
				throw new Exception("View Is in a invalid state " + this.viewId);
			}
			if (bs.isWriting)
			{
				if (this.updateInterval > 0f && Time.realtimeSinceStartup - this._lastUpdate < this.updateInterval)
				{
					return;
				}
				this._lastUpdate = Time.realtimeSinceStartup;
			}
			if (this.observed is Transform)
			{
				Transform transform = (Transform)this.observed;
				if (bs.isWriting)
				{
					Vector3 localPosition = transform.localPosition;
					Vector3 eulerAngles = transform.localRotation.eulerAngles;
					int index = bs.Reserve();
					int num = 0;
					if (localPosition.x != 0f)
					{
						num |= 1;
						bs.Serialize(ref localPosition.x);
					}
					if (localPosition.y != 0f)
					{
						num |= 2;
						bs.Serialize(ref localPosition.y);
					}
					if (localPosition.z != 0f)
					{
						num |= 4;
						bs.Serialize(ref localPosition.z);
					}
					if (eulerAngles.x != 0f)
					{
						num |= 8;
						bs.Serialize(ref eulerAngles.x);
					}
					if (eulerAngles.y != 0f)
					{
						num |= 16;
						bs.Serialize(ref eulerAngles.y);
					}
					if (eulerAngles.z != 0f)
					{
						num |= 32;
						bs.Serialize(ref eulerAngles.z);
					}
					bs.Poke(index, (byte)num);
				}
				else
				{
					byte b = 0;
					bs.Serialize(ref b);
					Vector3 zero = Vector3.zero;
					Vector3 zero2 = Vector3.zero;
					if ((b & 1) != 0)
					{
						bs.Serialize(ref zero.x);
					}
					if ((b & 2) != 0)
					{
						bs.Serialize(ref zero.y);
					}
					if ((b & 4) != 0)
					{
						bs.Serialize(ref zero.z);
					}
					if ((b & 8) != 0)
					{
						bs.Serialize(ref zero2.x);
					}
					if ((b & 16) != 0)
					{
						bs.Serialize(ref zero2.y);
					}
					if ((b & 32) != 0)
					{
						bs.Serialize(ref zero2.z);
					}
					transform.localPosition = zero;
					transform.localRotation = Quaternion.Euler(zero2);
				}
			}
			else if (this.observed is MonoBehaviour)
			{
				MonoBehaviour monoBehaviour = (MonoBehaviour)this.observed;
				monoBehaviour.GetType().InvokeMember("OnSerializeView", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, monoBehaviour, new object[]
				{
					bs
				});
			}
			else
			{
				if (!(this.observed is Rigidbody))
				{
					throw new Exception("Unsupported observed type: " + this.observed.GetType());
				}
				Vector3 position = base.transform.position;
				Quaternion rotation = base.transform.rotation;
				Vector3 velocity = base.GetComponent<Rigidbody>().velocity;
				Vector3 angularVelocity = base.GetComponent<Rigidbody>().angularVelocity;
				bs.Serialize(ref position.x);
				bs.Serialize(ref position.y);
				bs.Serialize(ref position.z);
				bs.Serialize(ref velocity.x);
				bs.Serialize(ref velocity.y);
				bs.Serialize(ref velocity.z);
				if ((base.GetComponent<Rigidbody>().constraints & RigidbodyConstraints.FreezeRotationX) != RigidbodyConstraints.None)
				{
					bs.Serialize(ref rotation.x);
					bs.Serialize(ref angularVelocity.x);
				}
				if ((base.GetComponent<Rigidbody>().constraints & RigidbodyConstraints.FreezeRotationY) != RigidbodyConstraints.None)
				{
					bs.Serialize(ref rotation.y);
					bs.Serialize(ref angularVelocity.y);
				}
				if ((base.GetComponent<Rigidbody>().constraints & RigidbodyConstraints.FreezeRotationZ) != RigidbodyConstraints.None)
				{
					bs.Serialize(ref rotation.z);
					bs.Serialize(ref angularVelocity.z);
				}
				if (bs.isReading)
				{
					base.transform.position = position;
					base.transform.rotation = rotation;
					base.GetComponent<Rigidbody>().velocity = velocity;
					base.GetComponent<Rigidbody>().angularVelocity = angularVelocity;
				}
			}
		}

		// Token: 0x0400118E RID: 4494
		public Component observed;

		// Token: 0x0400118F RID: 4495
		public NetworkStateSynchronization stateSynchronization;

		// Token: 0x04001190 RID: 4496
		public NetworkMigrationSynchronization migrationSynchronization;

		// Token: 0x04001191 RID: 4497
		public float updateInterval;

		// Token: 0x04001192 RID: 4498
		private float _lastUpdate;

		// Token: 0x02000424 RID: 1060
		private enum TransformFlags
		{
			// Token: 0x04001197 RID: 4503
			P_X = 1,
			// Token: 0x04001198 RID: 4504
			P_Y,
			// Token: 0x04001199 RID: 4505
			P_Z = 4,
			// Token: 0x0400119A RID: 4506
			R_X = 8,
			// Token: 0x0400119B RID: 4507
			R_Y = 16,
			// Token: 0x0400119C RID: 4508
			R_Z = 32
		}
	}
}
