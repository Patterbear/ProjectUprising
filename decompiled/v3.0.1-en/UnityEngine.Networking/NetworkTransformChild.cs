using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000054 RID: 84
	[AddComponentMenu("Network/NetworkTransformChild")]
	public class NetworkTransformChild : NetworkBehaviour
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00015250 File Offset: 0x00013450
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00015258 File Offset: 0x00013458
		public Transform target
		{
			get
			{
				return this.m_Target;
			}
			set
			{
				this.m_Target = value;
				this.OnValidate();
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00015268 File Offset: 0x00013468
		public uint childIndex
		{
			get
			{
				return this.m_ChildIndex;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00015270 File Offset: 0x00013470
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00015278 File Offset: 0x00013478
		public float sendInterval
		{
			get
			{
				return this.m_SendInterval;
			}
			set
			{
				this.m_SendInterval = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00015284 File Offset: 0x00013484
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0001528C File Offset: 0x0001348C
		public NetworkTransform.AxisSyncMode syncRotationAxis
		{
			get
			{
				return this.m_SyncRotationAxis;
			}
			set
			{
				this.m_SyncRotationAxis = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00015298 File Offset: 0x00013498
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x000152A0 File Offset: 0x000134A0
		public NetworkTransform.CompressionSyncMode rotationSyncCompression
		{
			get
			{
				return this.m_RotationSyncCompression;
			}
			set
			{
				this.m_RotationSyncCompression = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x000152AC File Offset: 0x000134AC
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x000152B4 File Offset: 0x000134B4
		public float movementThreshold
		{
			get
			{
				return this.m_MovementThreshold;
			}
			set
			{
				this.m_MovementThreshold = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000152C0 File Offset: 0x000134C0
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x000152C8 File Offset: 0x000134C8
		public float interpolateRotation
		{
			get
			{
				return this.m_InterpolateRotation;
			}
			set
			{
				this.m_InterpolateRotation = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000152D4 File Offset: 0x000134D4
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000152DC File Offset: 0x000134DC
		public float interpolateMovement
		{
			get
			{
				return this.m_InterpolateMovement;
			}
			set
			{
				this.m_InterpolateMovement = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000152E8 File Offset: 0x000134E8
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000152F0 File Offset: 0x000134F0
		public NetworkTransform.ClientMoveCallback3D clientMoveCallback3D
		{
			get
			{
				return this.m_ClientMoveCallback3D;
			}
			set
			{
				this.m_ClientMoveCallback3D = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000152FC File Offset: 0x000134FC
		public float lastSyncTime
		{
			get
			{
				return this.m_LastClientSyncTime;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00015304 File Offset: 0x00013504
		public Vector3 targetSyncPosition
		{
			get
			{
				return this.m_TargetSyncPosition;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001530C File Offset: 0x0001350C
		public Quaternion targetSyncRotation3D
		{
			get
			{
				return this.m_TargetSyncRotation3D;
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00015314 File Offset: 0x00013514
		private void OnValidate()
		{
			if (this.m_Target != null)
			{
				Transform parent = this.m_Target.parent;
				if (parent == null)
				{
					if (LogFilter.logError)
					{
						Debug.LogError("NetworkTransformChild target cannot be the root transform.");
					}
					this.m_Target = null;
					return;
				}
				while (parent.parent != null)
				{
					parent = parent.parent;
				}
				this.m_Root = parent.gameObject.GetComponent<NetworkTransform>();
				if (this.m_Root == null)
				{
					if (LogFilter.logError)
					{
						Debug.LogError("NetworkTransformChild root must have NetworkTransform");
					}
					this.m_Target = null;
					return;
				}
			}
			this.m_ChildIndex = uint.MaxValue;
			NetworkTransformChild[] components = this.m_Root.GetComponents<NetworkTransformChild>();
			uint num = 0U;
			while ((ulong)num < (ulong)((long)components.Length))
			{
				if (components[(int)((UIntPtr)num)] == this)
				{
					this.m_ChildIndex = num;
					break;
				}
				num += 1U;
			}
			if (this.m_ChildIndex == 4294967295U)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("NetworkTransformChild component must be a child in the same hierarchy");
				}
				this.m_Target = null;
			}
			if (this.m_SendInterval < 0f)
			{
				this.m_SendInterval = 0f;
			}
			if (this.m_SyncRotationAxis < NetworkTransform.AxisSyncMode.None || this.m_SyncRotationAxis > NetworkTransform.AxisSyncMode.AxisXYZ)
			{
				this.m_SyncRotationAxis = NetworkTransform.AxisSyncMode.None;
			}
			if (this.movementThreshold < 0f)
			{
				this.movementThreshold = 0f;
			}
			if (this.interpolateRotation < 0f)
			{
				this.interpolateRotation = 0.01f;
			}
			if (this.interpolateRotation > 1f)
			{
				this.interpolateRotation = 1f;
			}
			if (this.interpolateMovement < 0f)
			{
				this.interpolateMovement = 0.01f;
			}
			if (this.interpolateMovement > 1f)
			{
				this.interpolateMovement = 1f;
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000154F0 File Offset: 0x000136F0
		private void Awake()
		{
			this.m_PrevPosition = this.m_Target.localPosition;
			this.m_PrevRotation = this.m_Target.localRotation;
			if (base.localPlayerAuthority)
			{
				this.m_LocalTransformWriter = new NetworkWriter();
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001552C File Offset: 0x0001372C
		public override bool OnSerialize(NetworkWriter writer, bool initialState)
		{
			if (!initialState)
			{
				if (base.syncVarDirtyBits == 0U)
				{
					writer.WritePackedUInt32(0U);
					return false;
				}
				writer.WritePackedUInt32(1U);
			}
			this.SerializeModeTransform(writer);
			return true;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001555C File Offset: 0x0001375C
		private void SerializeModeTransform(NetworkWriter writer)
		{
			writer.Write(this.m_Target.localPosition);
			if (this.m_SyncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				NetworkTransform.SerializeRotation3D(writer, this.m_Target.localRotation, this.syncRotationAxis, this.rotationSyncCompression);
			}
			this.m_PrevPosition = this.m_Target.localPosition;
			this.m_PrevRotation = this.m_Target.localRotation;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000155C4 File Offset: 0x000137C4
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
			if (base.isServer && NetworkServer.localClientActive)
			{
				return;
			}
			if (!initialState && reader.ReadPackedUInt32() == 0U)
			{
				return;
			}
			this.UnserializeModeTransform(reader, initialState);
			this.m_LastClientSyncTime = Time.time;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00015604 File Offset: 0x00013804
		private void UnserializeModeTransform(NetworkReader reader, bool initialState)
		{
			if (base.hasAuthority)
			{
				reader.ReadVector3();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				return;
			}
			if (base.isServer && this.m_ClientMoveCallback3D != null)
			{
				Vector3 targetSyncPosition = reader.ReadVector3();
				Vector3 zero = Vector3.zero;
				Quaternion targetSyncRotation3D = Quaternion.identity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					targetSyncRotation3D = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				if (!this.m_ClientMoveCallback3D(ref targetSyncPosition, ref zero, ref targetSyncRotation3D))
				{
					return;
				}
				this.m_TargetSyncPosition = targetSyncPosition;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation3D = targetSyncRotation3D;
				}
			}
			else
			{
				this.m_TargetSyncPosition = reader.ReadVector3();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation3D = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000156F4 File Offset: 0x000138F4
		private void FixedUpdate()
		{
			if (base.isServer)
			{
				this.FixedUpdateServer();
			}
			if (base.isClient)
			{
				this.FixedUpdateClient();
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00015718 File Offset: 0x00013918
		private void FixedUpdateServer()
		{
			if (base.syncVarDirtyBits != 0U)
			{
				return;
			}
			if (!NetworkServer.active)
			{
				return;
			}
			if (!base.isServer)
			{
				return;
			}
			if (this.GetNetworkSendInterval() == 0f)
			{
				return;
			}
			float num = (this.m_Target.localPosition - this.m_PrevPosition).sqrMagnitude;
			if (num < this.movementThreshold)
			{
				num = Quaternion.Angle(this.m_PrevRotation, this.m_Target.localRotation);
				if (num < this.movementThreshold)
				{
					return;
				}
			}
			base.SetDirtyBit(1U);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000157B0 File Offset: 0x000139B0
		private void FixedUpdateClient()
		{
			if (this.m_LastClientSyncTime == 0f)
			{
				return;
			}
			if (!NetworkServer.active && !NetworkClient.active)
			{
				return;
			}
			if (!base.isServer && !base.isClient)
			{
				return;
			}
			if (this.GetNetworkSendInterval() == 0f)
			{
				return;
			}
			if (base.hasAuthority)
			{
				return;
			}
			if (this.m_LastClientSyncTime != 0f)
			{
				this.m_Target.localPosition = Vector3.Lerp(this.m_Target.localPosition, this.m_TargetSyncPosition, this.m_InterpolateMovement);
				this.m_Target.localRotation = Quaternion.Slerp(this.m_Target.localRotation, this.m_TargetSyncRotation3D, this.m_InterpolateRotation);
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00015878 File Offset: 0x00013A78
		private void Update()
		{
			if (!base.hasAuthority)
			{
				return;
			}
			if (!base.localPlayerAuthority)
			{
				return;
			}
			if (NetworkServer.active)
			{
				return;
			}
			if (Time.time - this.m_LastClientSendTime > this.GetNetworkSendInterval())
			{
				this.SendTransform();
				this.m_LastClientSendTime = Time.time;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000158D0 File Offset: 0x00013AD0
		private bool HasMoved()
		{
			float num = (this.m_Target.localPosition - this.m_PrevPosition).sqrMagnitude;
			if (num > 1E-05f)
			{
				return true;
			}
			num = Quaternion.Angle(this.m_Target.localRotation, this.m_PrevRotation);
			return num > 1E-05f;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00015934 File Offset: 0x00013B34
		[Client]
		private void SendTransform()
		{
			if (!this.HasMoved() || ClientScene.readyConnection == null)
			{
				return;
			}
			this.m_LocalTransformWriter.StartMessage(16);
			this.m_LocalTransformWriter.Write(base.netId);
			this.m_LocalTransformWriter.WritePackedUInt32(this.m_ChildIndex);
			this.SerializeModeTransform(this.m_LocalTransformWriter);
			this.m_PrevPosition = this.m_Target.localPosition;
			this.m_PrevRotation = this.m_Target.localRotation;
			this.m_LocalTransformWriter.FinishMessage();
			ClientScene.readyConnection.SendWriter(this.m_LocalTransformWriter, this.GetNetworkChannel());
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000159D8 File Offset: 0x00013BD8
		internal static void HandleChildTransform(NetworkMessage netMsg)
		{
			NetworkInstanceId networkInstanceId = netMsg.reader.ReadNetworkId();
			uint num = netMsg.reader.ReadPackedUInt32();
			GameObject gameObject = NetworkServer.FindLocalObject(networkInstanceId);
			if (gameObject == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleChildTransform no gameObject");
				}
				return;
			}
			NetworkTransformChild[] components = gameObject.GetComponents<NetworkTransformChild>();
			if (components == null || components.Length == 0)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleChildTransform no children");
				}
				return;
			}
			if ((ulong)num >= (ulong)((long)components.Length))
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleChildTransform childIndex invalid");
				}
				return;
			}
			NetworkTransformChild networkTransformChild = components[(int)((UIntPtr)num)];
			if (networkTransformChild == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleChildTransform null target");
				}
				return;
			}
			if (!networkTransformChild.localPlayerAuthority)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleChildTransform no localPlayerAuthority");
				}
				return;
			}
			if (!netMsg.conn.clientOwnedObjects.Contains(networkInstanceId))
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("NetworkTransformChild netId:" + networkInstanceId + " is not for a valid player");
				}
				return;
			}
			networkTransformChild.UnserializeModeTransform(netMsg.reader, false);
			networkTransformChild.m_LastClientSyncTime = Time.time;
			if (!networkTransformChild.isClient)
			{
				networkTransformChild.m_Target.localPosition = networkTransformChild.m_TargetSyncPosition;
				networkTransformChild.m_Target.localRotation = networkTransformChild.m_TargetSyncRotation3D;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00015B40 File Offset: 0x00013D40
		public override int GetNetworkChannel()
		{
			return 1;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00015B44 File Offset: 0x00013D44
		public override float GetNetworkSendInterval()
		{
			return this.m_SendInterval;
		}

		// Token: 0x040001FC RID: 508
		private const float k_LocalMovementThreshold = 1E-05f;

		// Token: 0x040001FD RID: 509
		private const float k_LocalRotationThreshold = 1E-05f;

		// Token: 0x040001FE RID: 510
		[SerializeField]
		private Transform m_Target;

		// Token: 0x040001FF RID: 511
		[SerializeField]
		private uint m_ChildIndex;

		// Token: 0x04000200 RID: 512
		private NetworkTransform m_Root;

		// Token: 0x04000201 RID: 513
		[SerializeField]
		private float m_SendInterval = 0.1f;

		// Token: 0x04000202 RID: 514
		[SerializeField]
		private NetworkTransform.AxisSyncMode m_SyncRotationAxis = NetworkTransform.AxisSyncMode.AxisXYZ;

		// Token: 0x04000203 RID: 515
		[SerializeField]
		private NetworkTransform.CompressionSyncMode m_RotationSyncCompression;

		// Token: 0x04000204 RID: 516
		[SerializeField]
		private float m_MovementThreshold = 0.001f;

		// Token: 0x04000205 RID: 517
		[SerializeField]
		private float m_InterpolateRotation = 0.5f;

		// Token: 0x04000206 RID: 518
		[SerializeField]
		private float m_InterpolateMovement = 0.5f;

		// Token: 0x04000207 RID: 519
		[SerializeField]
		private NetworkTransform.ClientMoveCallback3D m_ClientMoveCallback3D;

		// Token: 0x04000208 RID: 520
		private Vector3 m_TargetSyncPosition;

		// Token: 0x04000209 RID: 521
		private Quaternion m_TargetSyncRotation3D;

		// Token: 0x0400020A RID: 522
		private float m_LastClientSyncTime;

		// Token: 0x0400020B RID: 523
		private float m_LastClientSendTime;

		// Token: 0x0400020C RID: 524
		private Vector3 m_PrevPosition;

		// Token: 0x0400020D RID: 525
		private Quaternion m_PrevRotation;

		// Token: 0x0400020E RID: 526
		private NetworkWriter m_LocalTransformWriter;
	}
}
