using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200004E RID: 78
	[DisallowMultipleComponent]
	[AddComponentMenu("Network/NetworkTransform")]
	public class NetworkTransform : NetworkBehaviour
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600038A RID: 906 RVA: 0x000131E8 File Offset: 0x000113E8
		// (set) Token: 0x0600038B RID: 907 RVA: 0x000131F0 File Offset: 0x000113F0
		public NetworkTransform.TransformSyncMode transformSyncMode
		{
			get
			{
				return this.m_TransformSyncMode;
			}
			set
			{
				this.m_TransformSyncMode = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600038C RID: 908 RVA: 0x000131FC File Offset: 0x000113FC
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00013204 File Offset: 0x00011404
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00013210 File Offset: 0x00011410
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00013218 File Offset: 0x00011418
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00013224 File Offset: 0x00011424
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001322C File Offset: 0x0001142C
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00013238 File Offset: 0x00011438
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00013240 File Offset: 0x00011440
		public bool syncSpin
		{
			get
			{
				return this.m_SyncSpin;
			}
			set
			{
				this.m_SyncSpin = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0001324C File Offset: 0x0001144C
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00013254 File Offset: 0x00011454
		public float movementTheshold
		{
			get
			{
				return this.m_MovementTheshold;
			}
			set
			{
				this.m_MovementTheshold = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00013260 File Offset: 0x00011460
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00013268 File Offset: 0x00011468
		public float snapThreshold
		{
			get
			{
				return this.m_SnapThreshold;
			}
			set
			{
				this.m_SnapThreshold = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00013274 File Offset: 0x00011474
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0001327C File Offset: 0x0001147C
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00013288 File Offset: 0x00011488
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00013290 File Offset: 0x00011490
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0001329C File Offset: 0x0001149C
		// (set) Token: 0x0600039D RID: 925 RVA: 0x000132A4 File Offset: 0x000114A4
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600039E RID: 926 RVA: 0x000132B0 File Offset: 0x000114B0
		// (set) Token: 0x0600039F RID: 927 RVA: 0x000132B8 File Offset: 0x000114B8
		public NetworkTransform.ClientMoveCallback2D clientMoveCallback2D
		{
			get
			{
				return this.m_ClientMoveCallback2D;
			}
			set
			{
				this.m_ClientMoveCallback2D = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x000132C4 File Offset: 0x000114C4
		public CharacterController characterContoller
		{
			get
			{
				return this.m_CharacterController;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x000132CC File Offset: 0x000114CC
		public Rigidbody rigidbody3D
		{
			get
			{
				return this.m_RigidBody3D;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000132D4 File Offset: 0x000114D4
		public Rigidbody2D rigidbody2D
		{
			get
			{
				return this.m_RigidBody2D;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x000132DC File Offset: 0x000114DC
		public float lastSyncTime
		{
			get
			{
				return this.m_LastClientSyncTime;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x000132E4 File Offset: 0x000114E4
		public Vector3 targetSyncPosition
		{
			get
			{
				return this.m_TargetSyncPosition;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x000132EC File Offset: 0x000114EC
		public Vector3 targetSyncVelocity
		{
			get
			{
				return this.m_TargetSyncVelocity;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x000132F4 File Offset: 0x000114F4
		public Quaternion targetSyncRotation3D
		{
			get
			{
				return this.m_TargetSyncRotation3D;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x000132FC File Offset: 0x000114FC
		public float targetSyncRotation2D
		{
			get
			{
				return this.m_TargetSyncRotation2D;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00013304 File Offset: 0x00011504
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0001330C File Offset: 0x0001150C
		public bool grounded
		{
			get
			{
				return this.m_Grounded;
			}
			set
			{
				this.m_Grounded = value;
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00013318 File Offset: 0x00011518
		private void OnValidate()
		{
			if (this.m_TransformSyncMode < NetworkTransform.TransformSyncMode.SyncNone || this.m_TransformSyncMode > NetworkTransform.TransformSyncMode.SyncCharacterController)
			{
				this.m_TransformSyncMode = NetworkTransform.TransformSyncMode.SyncTransform;
			}
			if (this.m_SendInterval < 0f)
			{
				this.m_SendInterval = 0f;
			}
			if (this.m_SyncRotationAxis < NetworkTransform.AxisSyncMode.None || this.m_SyncRotationAxis > NetworkTransform.AxisSyncMode.AxisXYZ)
			{
				this.m_SyncRotationAxis = NetworkTransform.AxisSyncMode.None;
			}
			if (this.m_MovementTheshold < 0f)
			{
				this.m_MovementTheshold = 0f;
			}
			if (this.m_SnapThreshold < 0f)
			{
				this.m_SnapThreshold = 0.01f;
			}
			if (this.m_InterpolateRotation < 0f)
			{
				this.m_InterpolateRotation = 0.01f;
			}
			if (this.m_InterpolateMovement < 0f)
			{
				this.m_InterpolateMovement = 0.01f;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000133EC File Offset: 0x000115EC
		private void Awake()
		{
			this.m_RigidBody3D = base.GetComponent<Rigidbody>();
			this.m_RigidBody2D = base.GetComponent<Rigidbody2D>();
			this.m_CharacterController = base.GetComponent<CharacterController>();
			this.m_PrevPosition = base.transform.position;
			this.m_PrevRotation = base.transform.rotation;
			this.m_PrevVelocity = 0f;
			if (base.localPlayerAuthority)
			{
				this.m_LocalTransformWriter = new NetworkWriter();
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00013460 File Offset: 0x00011660
		public override void OnStartServer()
		{
			this.m_LastClientSyncTime = 0f;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00013470 File Offset: 0x00011670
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
			switch (this.transformSyncMode)
			{
			case NetworkTransform.TransformSyncMode.SyncNone:
				return false;
			case NetworkTransform.TransformSyncMode.SyncTransform:
				this.SerializeModeTransform(writer);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody2D:
				this.SerializeMode2D(writer);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody3D:
				this.SerializeMode3D(writer);
				break;
			case NetworkTransform.TransformSyncMode.SyncCharacterController:
				this.SerializeModeCharacterController(writer);
				break;
			}
			return true;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000134FC File Offset: 0x000116FC
		private void SerializeModeTransform(NetworkWriter writer)
		{
			writer.Write(base.transform.position);
			if (this.m_SyncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				NetworkTransform.SerializeRotation3D(writer, base.transform.rotation, this.syncRotationAxis, this.rotationSyncCompression);
			}
			this.m_PrevPosition = base.transform.position;
			this.m_PrevRotation = base.transform.rotation;
			this.m_PrevVelocity = 0f;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00013570 File Offset: 0x00011770
		private void SerializeMode3D(NetworkWriter writer)
		{
			if (base.isServer && this.m_LastClientSyncTime != 0f)
			{
				writer.Write(this.m_TargetSyncPosition);
				NetworkTransform.SerializeVelocity3D(writer, this.m_TargetSyncVelocity, NetworkTransform.CompressionSyncMode.None);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.SerializeRotation3D(writer, this.m_TargetSyncRotation3D, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
			else
			{
				writer.Write(this.m_RigidBody3D.position);
				NetworkTransform.SerializeVelocity3D(writer, this.m_RigidBody3D.velocity, NetworkTransform.CompressionSyncMode.None);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.SerializeRotation3D(writer, this.m_RigidBody3D.rotation, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
			if (this.m_SyncSpin)
			{
				NetworkTransform.SerializeSpin3D(writer, this.m_RigidBody3D.angularVelocity, this.syncRotationAxis, this.rotationSyncCompression);
			}
			this.m_PrevPosition = this.m_RigidBody3D.position;
			this.m_PrevRotation = base.transform.rotation;
			this.m_PrevVelocity = this.m_RigidBody3D.velocity.sqrMagnitude;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00013688 File Offset: 0x00011888
		private void SerializeModeCharacterController(NetworkWriter writer)
		{
			if (base.isServer && this.m_LastClientSyncTime != 0f)
			{
				writer.Write(this.m_TargetSyncPosition);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.SerializeRotation3D(writer, this.m_TargetSyncRotation3D, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
			else
			{
				writer.Write(base.transform.position);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.SerializeRotation3D(writer, base.transform.rotation, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
			this.m_PrevPosition = base.transform.position;
			this.m_PrevRotation = base.transform.rotation;
			this.m_PrevVelocity = 0f;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001374C File Offset: 0x0001194C
		private void SerializeMode2D(NetworkWriter writer)
		{
			if (base.isServer && this.m_LastClientSyncTime != 0f)
			{
				writer.Write(this.m_TargetSyncPosition);
				NetworkTransform.SerializeVelocity2D(writer, this.m_TargetSyncVelocity, NetworkTransform.CompressionSyncMode.None);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					float num = this.m_TargetSyncRotation2D % 360f;
					if (num < 0f)
					{
						num += 360f;
					}
					NetworkTransform.SerializeRotation2D(writer, num, this.rotationSyncCompression);
				}
			}
			else
			{
				writer.Write(this.m_RigidBody2D.position);
				NetworkTransform.SerializeVelocity2D(writer, this.m_RigidBody2D.velocity, NetworkTransform.CompressionSyncMode.None);
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					float num2 = this.m_RigidBody2D.rotation % 360f;
					if (num2 < 0f)
					{
						num2 += 360f;
					}
					NetworkTransform.SerializeRotation2D(writer, num2, this.rotationSyncCompression);
				}
			}
			if (this.m_SyncSpin)
			{
				NetworkTransform.SerializeSpin2D(writer, this.m_RigidBody2D.angularVelocity, this.rotationSyncCompression);
			}
			this.m_PrevPosition = this.m_RigidBody2D.position;
			this.m_PrevRotation = base.transform.rotation;
			this.m_PrevVelocity = this.m_RigidBody2D.velocity.sqrMagnitude;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00013898 File Offset: 0x00011A98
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
			switch (this.transformSyncMode)
			{
			case NetworkTransform.TransformSyncMode.SyncNone:
				return;
			case NetworkTransform.TransformSyncMode.SyncTransform:
				this.UnserializeModeTransform(reader, initialState);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody2D:
				this.UnserializeMode2D(reader, initialState);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody3D:
				this.UnserializeMode3D(reader, initialState);
				break;
			case NetworkTransform.TransformSyncMode.SyncCharacterController:
				this.UnserializeModeCharacterController(reader, initialState);
				break;
			}
			this.m_LastClientSyncTime = Time.time;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00013934 File Offset: 0x00011B34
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
				Vector3 position = reader.ReadVector3();
				Vector3 zero = Vector3.zero;
				Quaternion rotation = Quaternion.identity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					rotation = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				if (!this.m_ClientMoveCallback3D(ref position, ref zero, ref rotation))
				{
					return;
				}
				base.transform.position = position;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					base.transform.rotation = rotation;
				}
			}
			else
			{
				base.transform.position = reader.ReadVector3();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					base.transform.rotation = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00013A38 File Offset: 0x00011C38
		private void UnserializeMode3D(NetworkReader reader, bool initialState)
		{
			if (base.hasAuthority)
			{
				reader.ReadVector3();
				reader.ReadVector3();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				if (this.syncSpin)
				{
					NetworkTransform.UnserializeSpin3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				return;
			}
			if (base.isServer && this.m_ClientMoveCallback3D != null)
			{
				Vector3 targetSyncPosition = reader.ReadVector3();
				Vector3 targetSyncVelocity = reader.ReadVector3();
				Quaternion targetSyncRotation3D = Quaternion.identity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					targetSyncRotation3D = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				if (!this.m_ClientMoveCallback3D(ref targetSyncPosition, ref targetSyncVelocity, ref targetSyncRotation3D))
				{
					return;
				}
				this.m_TargetSyncPosition = targetSyncPosition;
				this.m_TargetSyncVelocity = targetSyncVelocity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation3D = targetSyncRotation3D;
				}
			}
			else
			{
				this.m_TargetSyncPosition = reader.ReadVector3();
				this.m_TargetSyncVelocity = reader.ReadVector3();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation3D = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
			}
			if (this.syncSpin)
			{
				this.m_TargetSyncAngularVelocity3D = NetworkTransform.UnserializeSpin3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
			}
			if (this.m_RigidBody3D == null)
			{
				return;
			}
			if (base.isServer && !base.isClient)
			{
				this.m_RigidBody3D.MovePosition(this.m_TargetSyncPosition);
				this.m_RigidBody3D.MoveRotation(this.m_TargetSyncRotation3D);
				this.m_RigidBody3D.velocity = this.m_TargetSyncVelocity;
				return;
			}
			if (this.GetNetworkSendInterval() == 0f)
			{
				this.m_RigidBody3D.MovePosition(this.m_TargetSyncPosition);
				this.m_RigidBody3D.velocity = this.m_TargetSyncVelocity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_RigidBody3D.MoveRotation(this.m_TargetSyncRotation3D);
				}
				if (this.syncSpin)
				{
					this.m_RigidBody3D.angularVelocity = this.m_TargetSyncAngularVelocity3D;
				}
				return;
			}
			float magnitude = (this.m_RigidBody3D.position - this.m_TargetSyncPosition).magnitude;
			if (magnitude > this.snapThreshold)
			{
				this.m_RigidBody3D.position = this.m_TargetSyncPosition;
				this.m_RigidBody3D.velocity = this.m_TargetSyncVelocity;
			}
			if (this.interpolateRotation == 0f && this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				this.m_RigidBody3D.rotation = this.m_TargetSyncRotation3D;
				if (this.syncSpin)
				{
					this.m_RigidBody3D.angularVelocity = this.m_TargetSyncAngularVelocity3D;
				}
			}
			if (this.m_InterpolateMovement == 0f)
			{
				this.m_RigidBody3D.position = this.m_TargetSyncPosition;
			}
			if (initialState && this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				this.m_RigidBody3D.rotation = this.m_TargetSyncRotation3D;
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013D24 File Offset: 0x00011F24
		private void UnserializeMode2D(NetworkReader reader, bool initialState)
		{
			if (base.hasAuthority)
			{
				reader.ReadVector2();
				reader.ReadVector2();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					NetworkTransform.UnserializeRotation2D(reader, this.rotationSyncCompression);
				}
				if (this.syncSpin)
				{
					NetworkTransform.UnserializeSpin2D(reader, this.rotationSyncCompression);
				}
				return;
			}
			if (this.m_RigidBody2D == null)
			{
				return;
			}
			if (base.isServer && this.m_ClientMoveCallback2D != null)
			{
				Vector2 v = reader.ReadVector2();
				Vector2 v2 = reader.ReadVector2();
				float targetSyncRotation2D = 0f;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					targetSyncRotation2D = NetworkTransform.UnserializeRotation2D(reader, this.rotationSyncCompression);
				}
				if (!this.m_ClientMoveCallback2D(ref v, ref v2, ref targetSyncRotation2D))
				{
					return;
				}
				this.m_TargetSyncPosition = v;
				this.m_TargetSyncVelocity = v2;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation2D = targetSyncRotation2D;
				}
			}
			else
			{
				this.m_TargetSyncPosition = reader.ReadVector2();
				this.m_TargetSyncVelocity = reader.ReadVector2();
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_TargetSyncRotation2D = NetworkTransform.UnserializeRotation2D(reader, this.rotationSyncCompression);
				}
			}
			if (this.syncSpin)
			{
				this.m_TargetSyncAngularVelocity2D = NetworkTransform.UnserializeSpin2D(reader, this.rotationSyncCompression);
			}
			if (base.isServer && !base.isClient)
			{
				base.transform.position = this.m_TargetSyncPosition;
				this.m_RigidBody2D.MoveRotation(this.m_TargetSyncRotation2D);
				this.m_RigidBody2D.velocity = this.m_TargetSyncVelocity;
				return;
			}
			if (this.GetNetworkSendInterval() == 0f)
			{
				base.transform.position = this.m_TargetSyncPosition;
				this.m_RigidBody2D.velocity = this.m_TargetSyncVelocity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					this.m_RigidBody2D.MoveRotation(this.m_TargetSyncRotation2D);
				}
				if (this.syncSpin)
				{
					this.m_RigidBody2D.angularVelocity = this.m_TargetSyncAngularVelocity2D;
				}
				return;
			}
			float magnitude = (this.m_RigidBody2D.position - this.m_TargetSyncPosition).magnitude;
			if (magnitude > this.snapThreshold)
			{
				this.m_RigidBody2D.position = this.m_TargetSyncPosition;
				this.m_RigidBody2D.velocity = this.m_TargetSyncVelocity;
			}
			if (this.interpolateRotation == 0f && this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				this.m_RigidBody2D.rotation = this.m_TargetSyncRotation2D;
				if (this.syncSpin)
				{
					this.m_RigidBody2D.angularVelocity = this.m_TargetSyncAngularVelocity2D;
				}
			}
			if (this.m_InterpolateMovement == 0f)
			{
				this.m_RigidBody2D.position = this.m_TargetSyncPosition;
			}
			if (initialState)
			{
				this.m_RigidBody2D.rotation = this.m_TargetSyncRotation2D;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00014018 File Offset: 0x00012218
		private void UnserializeModeCharacterController(NetworkReader reader, bool initialState)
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
				Quaternion targetSyncRotation3D = Quaternion.identity;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					targetSyncRotation3D = NetworkTransform.UnserializeRotation3D(reader, this.syncRotationAxis, this.rotationSyncCompression);
				}
				if (this.m_CharacterController == null)
				{
					return;
				}
				Vector3 velocity = this.m_CharacterController.velocity;
				if (!this.m_ClientMoveCallback3D(ref targetSyncPosition, ref velocity, ref targetSyncRotation3D))
				{
					return;
				}
				this.m_TargetSyncPosition = targetSyncPosition;
				this.m_TargetSyncVelocity = velocity;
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
			if (this.m_CharacterController == null)
			{
				return;
			}
			Vector3 a = this.m_TargetSyncPosition - base.transform.position;
			Vector3 a2 = a / this.GetNetworkSendInterval();
			this.m_FixedPosDiff = a2 * Time.fixedDeltaTime;
			if (base.isServer && !base.isClient)
			{
				base.transform.position = this.m_TargetSyncPosition;
				base.transform.rotation = this.m_TargetSyncRotation3D;
				return;
			}
			if (this.GetNetworkSendInterval() == 0f)
			{
				base.transform.position = this.m_TargetSyncPosition;
				if (this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
				{
					base.transform.rotation = this.m_TargetSyncRotation3D;
				}
				return;
			}
			float magnitude = (base.transform.position - this.m_TargetSyncPosition).magnitude;
			if (magnitude > this.snapThreshold)
			{
				base.transform.position = this.m_TargetSyncPosition;
			}
			if (this.interpolateRotation == 0f && this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				base.transform.rotation = this.m_TargetSyncRotation3D;
			}
			if (this.m_InterpolateMovement == 0f)
			{
				base.transform.position = this.m_TargetSyncPosition;
			}
			if (initialState && this.syncRotationAxis != NetworkTransform.AxisSyncMode.None)
			{
				base.transform.rotation = this.m_TargetSyncRotation3D;
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00014294 File Offset: 0x00012494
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

		// Token: 0x060003B8 RID: 952 RVA: 0x000142B8 File Offset: 0x000124B8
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
			float num = (base.transform.position - this.m_PrevPosition).magnitude;
			if (num < this.movementTheshold)
			{
				num = Quaternion.Angle(this.m_PrevRotation, base.transform.rotation);
				if (num < this.movementTheshold)
				{
					return;
				}
			}
			base.SetDirtyBit(1U);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00014350 File Offset: 0x00012550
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
			switch (this.transformSyncMode)
			{
			case NetworkTransform.TransformSyncMode.SyncNone:
				return;
			case NetworkTransform.TransformSyncMode.SyncTransform:
				return;
			case NetworkTransform.TransformSyncMode.SyncRigidbody2D:
				this.InterpolateTransformMode2D();
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody3D:
				this.InterpolateTransformMode3D();
				break;
			case NetworkTransform.TransformSyncMode.SyncCharacterController:
				this.InterpolateTransformModeCharacterController();
				break;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00014400 File Offset: 0x00012600
		private void InterpolateTransformMode3D()
		{
			if (this.m_InterpolateMovement != 0f)
			{
				Vector3 velocity = (this.m_TargetSyncPosition - this.m_RigidBody3D.position) * this.m_InterpolateMovement / this.GetNetworkSendInterval();
				this.m_RigidBody3D.velocity = velocity;
			}
			if (this.interpolateRotation != 0f)
			{
				this.m_RigidBody3D.MoveRotation(Quaternion.Slerp(this.m_RigidBody3D.rotation, this.m_TargetSyncRotation3D, Time.fixedDeltaTime * this.interpolateRotation));
			}
			this.m_TargetSyncPosition += this.m_TargetSyncVelocity * Time.fixedDeltaTime * 0.1f;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000144C0 File Offset: 0x000126C0
		private void InterpolateTransformModeCharacterController()
		{
			if (this.m_FixedPosDiff == Vector3.zero && this.m_TargetSyncRotation3D == base.transform.rotation)
			{
				return;
			}
			if (this.m_InterpolateMovement != 0f)
			{
				this.m_CharacterController.Move(this.m_FixedPosDiff * this.m_InterpolateMovement);
			}
			if (this.interpolateRotation != 0f)
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, this.m_TargetSyncRotation3D, Time.fixedDeltaTime * this.interpolateRotation * 10f);
			}
			if (Time.time - this.m_LastClientSyncTime > this.GetNetworkSendInterval())
			{
				this.m_FixedPosDiff = Vector3.zero;
				Vector3 motion = this.m_TargetSyncPosition - base.transform.position;
				this.m_CharacterController.Move(motion);
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000145B4 File Offset: 0x000127B4
		private void InterpolateTransformMode2D()
		{
			if (this.m_InterpolateMovement != 0f)
			{
				Vector2 velocity = this.m_RigidBody2D.velocity;
				Vector2 velocity2 = (this.m_TargetSyncPosition - this.m_RigidBody2D.position) * this.m_InterpolateMovement / this.GetNetworkSendInterval();
				if (!this.m_Grounded && velocity2.y < 0f)
				{
					velocity2.y = velocity.y;
				}
				this.m_RigidBody2D.velocity = velocity2;
			}
			if (this.interpolateRotation != 0f)
			{
				float num = this.m_RigidBody2D.rotation % 360f;
				if (num < 0f)
				{
					num += 360f;
				}
				Quaternion quaternion = Quaternion.Slerp(base.transform.rotation, Quaternion.Euler(0f, 0f, this.m_TargetSyncRotation2D), Time.fixedDeltaTime * this.interpolateRotation / this.GetNetworkSendInterval());
				this.m_RigidBody2D.MoveRotation(quaternion.eulerAngles.z);
				this.m_TargetSyncRotation2D += this.m_TargetSyncAngularVelocity2D * Time.fixedDeltaTime * 0.1f;
			}
			this.m_TargetSyncPosition += this.m_TargetSyncVelocity * Time.fixedDeltaTime * 0.1f;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00014718 File Offset: 0x00012918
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

		// Token: 0x060003BE RID: 958 RVA: 0x00014770 File Offset: 0x00012970
		private bool HasMoved()
		{
			float num;
			if (this.m_RigidBody3D != null)
			{
				num = (this.m_RigidBody3D.position - this.m_PrevPosition).magnitude;
			}
			else if (this.m_RigidBody2D != null)
			{
				num = (this.m_RigidBody2D.position - this.m_PrevPosition).magnitude;
			}
			else
			{
				num = (base.transform.position - this.m_PrevPosition).magnitude;
			}
			if (num > 1E-05f)
			{
				return true;
			}
			if (this.m_RigidBody3D != null)
			{
				num = Quaternion.Angle(this.m_RigidBody3D.rotation, this.m_PrevRotation);
			}
			else if (this.m_RigidBody2D != null)
			{
				num = Math.Abs(this.m_RigidBody2D.rotation - this.m_PrevRotation2D);
			}
			else
			{
				num = Quaternion.Angle(base.transform.rotation, this.m_PrevRotation);
			}
			if (num > 1E-05f)
			{
				return true;
			}
			if (this.m_RigidBody3D != null)
			{
				num = Mathf.Abs(this.m_RigidBody3D.velocity.sqrMagnitude - this.m_PrevVelocity);
			}
			else if (this.m_RigidBody2D != null)
			{
				num = Mathf.Abs(this.m_RigidBody2D.velocity.sqrMagnitude - this.m_PrevVelocity);
			}
			return num > 1E-05f;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00014914 File Offset: 0x00012B14
		[Client]
		private void SendTransform()
		{
			if (!this.HasMoved() || ClientScene.readyConnection == null)
			{
				return;
			}
			this.m_LocalTransformWriter.StartMessage(6);
			this.m_LocalTransformWriter.Write(base.netId);
			switch (this.transformSyncMode)
			{
			case NetworkTransform.TransformSyncMode.SyncNone:
				return;
			case NetworkTransform.TransformSyncMode.SyncTransform:
				this.SerializeModeTransform(this.m_LocalTransformWriter);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody2D:
				this.SerializeMode2D(this.m_LocalTransformWriter);
				break;
			case NetworkTransform.TransformSyncMode.SyncRigidbody3D:
				this.SerializeMode3D(this.m_LocalTransformWriter);
				break;
			case NetworkTransform.TransformSyncMode.SyncCharacterController:
				this.SerializeModeCharacterController(this.m_LocalTransformWriter);
				break;
			}
			if (this.m_RigidBody3D != null)
			{
				this.m_PrevPosition = this.m_RigidBody3D.position;
				this.m_PrevRotation = this.m_RigidBody3D.rotation;
				this.m_PrevVelocity = this.m_RigidBody3D.velocity.sqrMagnitude;
			}
			else if (this.m_RigidBody2D != null)
			{
				this.m_PrevPosition = this.m_RigidBody2D.position;
				this.m_PrevRotation2D = this.m_RigidBody2D.rotation;
				this.m_PrevVelocity = this.m_RigidBody2D.velocity.sqrMagnitude;
			}
			else
			{
				this.m_PrevPosition = base.transform.position;
				this.m_PrevRotation = base.transform.rotation;
			}
			this.m_LocalTransformWriter.FinishMessage();
			ClientScene.readyConnection.SendWriter(this.m_LocalTransformWriter, this.GetNetworkChannel());
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00014AAC File Offset: 0x00012CAC
		public static void HandleTransform(NetworkMessage netMsg)
		{
			NetworkInstanceId networkInstanceId = netMsg.reader.ReadNetworkId();
			GameObject gameObject = NetworkServer.FindLocalObject(networkInstanceId);
			if (gameObject == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleTransform no gameObject");
				}
				return;
			}
			NetworkTransform component = gameObject.GetComponent<NetworkTransform>();
			if (component == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleTransform null target");
				}
				return;
			}
			if (!component.localPlayerAuthority)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleTransform no localPlayerAuthority");
				}
				return;
			}
			if (netMsg.conn.clientOwnedObjects == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("HandleTransform object not owned by connection");
				}
				return;
			}
			if (netMsg.conn.clientOwnedObjects.Contains(networkInstanceId))
			{
				switch (component.transformSyncMode)
				{
				case NetworkTransform.TransformSyncMode.SyncNone:
					return;
				case NetworkTransform.TransformSyncMode.SyncTransform:
					component.UnserializeModeTransform(netMsg.reader, false);
					break;
				case NetworkTransform.TransformSyncMode.SyncRigidbody2D:
					component.UnserializeMode2D(netMsg.reader, false);
					break;
				case NetworkTransform.TransformSyncMode.SyncRigidbody3D:
					component.UnserializeMode3D(netMsg.reader, false);
					break;
				case NetworkTransform.TransformSyncMode.SyncCharacterController:
					component.UnserializeModeCharacterController(netMsg.reader, false);
					break;
				}
				component.m_LastClientSyncTime = Time.time;
				return;
			}
			if (LogFilter.logWarn)
			{
				Debug.LogWarning("HandleTransform netId:" + networkInstanceId + " is not for a valid player");
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00014C10 File Offset: 0x00012E10
		private static void WriteAngle(NetworkWriter writer, float angle, NetworkTransform.CompressionSyncMode compression)
		{
			switch (compression)
			{
			case NetworkTransform.CompressionSyncMode.None:
				writer.Write(angle);
				break;
			case NetworkTransform.CompressionSyncMode.Low:
				writer.Write((short)angle);
				break;
			case NetworkTransform.CompressionSyncMode.High:
				writer.Write((short)angle);
				break;
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00014C5C File Offset: 0x00012E5C
		private static float ReadAngle(NetworkReader reader, NetworkTransform.CompressionSyncMode compression)
		{
			switch (compression)
			{
			case NetworkTransform.CompressionSyncMode.None:
				return reader.ReadSingle();
			case NetworkTransform.CompressionSyncMode.Low:
				return (float)reader.ReadInt16();
			case NetworkTransform.CompressionSyncMode.High:
				return (float)reader.ReadInt16();
			default:
				return 0f;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00014CA0 File Offset: 0x00012EA0
		public static void SerializeVelocity3D(NetworkWriter writer, Vector3 velocity, NetworkTransform.CompressionSyncMode compression)
		{
			writer.Write(velocity);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00014CAC File Offset: 0x00012EAC
		public static void SerializeVelocity2D(NetworkWriter writer, Vector2 velocity, NetworkTransform.CompressionSyncMode compression)
		{
			writer.Write(velocity);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00014CB8 File Offset: 0x00012EB8
		public static void SerializeRotation3D(NetworkWriter writer, Quaternion rot, NetworkTransform.AxisSyncMode mode, NetworkTransform.CompressionSyncMode compression)
		{
			switch (mode)
			{
			case NetworkTransform.AxisSyncMode.AxisX:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.x, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisY:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.y, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisZ:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXY:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.x, compression);
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.y, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXZ:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.x, compression);
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisYZ:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.y, compression);
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXYZ:
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.x, compression);
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.y, compression);
				NetworkTransform.WriteAngle(writer, rot.eulerAngles.z, compression);
				break;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00014E2C File Offset: 0x0001302C
		public static void SerializeRotation2D(NetworkWriter writer, float rot, NetworkTransform.CompressionSyncMode compression)
		{
			NetworkTransform.WriteAngle(writer, rot, compression);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00014E38 File Offset: 0x00013038
		public static void SerializeSpin3D(NetworkWriter writer, Vector3 angularVelocity, NetworkTransform.AxisSyncMode mode, NetworkTransform.CompressionSyncMode compression)
		{
			switch (mode)
			{
			case NetworkTransform.AxisSyncMode.AxisX:
				NetworkTransform.WriteAngle(writer, angularVelocity.x, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisY:
				NetworkTransform.WriteAngle(writer, angularVelocity.y, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisZ:
				NetworkTransform.WriteAngle(writer, angularVelocity.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXY:
				NetworkTransform.WriteAngle(writer, angularVelocity.x, compression);
				NetworkTransform.WriteAngle(writer, angularVelocity.y, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXZ:
				NetworkTransform.WriteAngle(writer, angularVelocity.x, compression);
				NetworkTransform.WriteAngle(writer, angularVelocity.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisYZ:
				NetworkTransform.WriteAngle(writer, angularVelocity.y, compression);
				NetworkTransform.WriteAngle(writer, angularVelocity.z, compression);
				break;
			case NetworkTransform.AxisSyncMode.AxisXYZ:
				NetworkTransform.WriteAngle(writer, angularVelocity.x, compression);
				NetworkTransform.WriteAngle(writer, angularVelocity.y, compression);
				NetworkTransform.WriteAngle(writer, angularVelocity.z, compression);
				break;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00014F44 File Offset: 0x00013144
		public static void SerializeSpin2D(NetworkWriter writer, float angularVelocity, NetworkTransform.CompressionSyncMode compression)
		{
			NetworkTransform.WriteAngle(writer, angularVelocity, compression);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00014F50 File Offset: 0x00013150
		public static Vector3 UnserializeVelocity3D(NetworkReader reader, NetworkTransform.CompressionSyncMode compression)
		{
			return reader.ReadVector3();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00014F58 File Offset: 0x00013158
		public static Vector3 UnserializeVelocity2D(NetworkReader reader, NetworkTransform.CompressionSyncMode compression)
		{
			return reader.ReadVector2();
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00014F68 File Offset: 0x00013168
		public static Quaternion UnserializeRotation3D(NetworkReader reader, NetworkTransform.AxisSyncMode mode, NetworkTransform.CompressionSyncMode compression)
		{
			Quaternion identity = Quaternion.identity;
			Vector3 zero = Vector3.zero;
			switch (mode)
			{
			case NetworkTransform.AxisSyncMode.AxisX:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), 0f, 0f);
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisY:
				zero.Set(0f, NetworkTransform.ReadAngle(reader, compression), 0f);
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisZ:
				zero.Set(0f, 0f, NetworkTransform.ReadAngle(reader, compression));
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisXY:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression), 0f);
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisXZ:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), 0f, NetworkTransform.ReadAngle(reader, compression));
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisYZ:
				zero.Set(0f, NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression));
				identity.eulerAngles = zero;
				break;
			case NetworkTransform.AxisSyncMode.AxisXYZ:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression));
				identity.eulerAngles = zero;
				break;
			}
			return identity;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000150C4 File Offset: 0x000132C4
		public static float UnserializeRotation2D(NetworkReader reader, NetworkTransform.CompressionSyncMode compression)
		{
			return NetworkTransform.ReadAngle(reader, compression);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000150D0 File Offset: 0x000132D0
		public static Vector3 UnserializeSpin3D(NetworkReader reader, NetworkTransform.AxisSyncMode mode, NetworkTransform.CompressionSyncMode compression)
		{
			Vector3 zero = Vector3.zero;
			switch (mode)
			{
			case NetworkTransform.AxisSyncMode.AxisX:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), 0f, 0f);
				break;
			case NetworkTransform.AxisSyncMode.AxisY:
				zero.Set(0f, NetworkTransform.ReadAngle(reader, compression), 0f);
				break;
			case NetworkTransform.AxisSyncMode.AxisZ:
				zero.Set(0f, 0f, NetworkTransform.ReadAngle(reader, compression));
				break;
			case NetworkTransform.AxisSyncMode.AxisXY:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression), 0f);
				break;
			case NetworkTransform.AxisSyncMode.AxisXZ:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), 0f, NetworkTransform.ReadAngle(reader, compression));
				break;
			case NetworkTransform.AxisSyncMode.AxisYZ:
				zero.Set(0f, NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression));
				break;
			case NetworkTransform.AxisSyncMode.AxisXYZ:
				zero.Set(NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression), NetworkTransform.ReadAngle(reader, compression));
				break;
			}
			return zero;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000151EC File Offset: 0x000133EC
		public static float UnserializeSpin2D(NetworkReader reader, NetworkTransform.CompressionSyncMode compression)
		{
			return NetworkTransform.ReadAngle(reader, compression);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000151F8 File Offset: 0x000133F8
		public override int GetNetworkChannel()
		{
			return 1;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000151FC File Offset: 0x000133FC
		public override float GetNetworkSendInterval()
		{
			return this.m_SendInterval;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00015204 File Offset: 0x00013404
		public override void OnStartAuthority()
		{
			this.m_LastClientSyncTime = 0f;
		}

		// Token: 0x040001C8 RID: 456
		private const float k_LocalMovementThreshold = 1E-05f;

		// Token: 0x040001C9 RID: 457
		private const float k_LocalRotationThreshold = 1E-05f;

		// Token: 0x040001CA RID: 458
		private const float k_LocalVelocityThreshold = 1E-05f;

		// Token: 0x040001CB RID: 459
		private const float k_MoveAheadRatio = 0.1f;

		// Token: 0x040001CC RID: 460
		[SerializeField]
		private NetworkTransform.TransformSyncMode m_TransformSyncMode;

		// Token: 0x040001CD RID: 461
		[SerializeField]
		private float m_SendInterval = 0.1f;

		// Token: 0x040001CE RID: 462
		[SerializeField]
		private NetworkTransform.AxisSyncMode m_SyncRotationAxis = NetworkTransform.AxisSyncMode.AxisXYZ;

		// Token: 0x040001CF RID: 463
		[SerializeField]
		private NetworkTransform.CompressionSyncMode m_RotationSyncCompression;

		// Token: 0x040001D0 RID: 464
		[SerializeField]
		private bool m_SyncSpin;

		// Token: 0x040001D1 RID: 465
		[SerializeField]
		private float m_MovementTheshold = 0.001f;

		// Token: 0x040001D2 RID: 466
		[SerializeField]
		private float m_SnapThreshold = 5f;

		// Token: 0x040001D3 RID: 467
		[SerializeField]
		private float m_InterpolateRotation = 1f;

		// Token: 0x040001D4 RID: 468
		[SerializeField]
		private float m_InterpolateMovement = 1f;

		// Token: 0x040001D5 RID: 469
		[SerializeField]
		private NetworkTransform.ClientMoveCallback3D m_ClientMoveCallback3D;

		// Token: 0x040001D6 RID: 470
		[SerializeField]
		private NetworkTransform.ClientMoveCallback2D m_ClientMoveCallback2D;

		// Token: 0x040001D7 RID: 471
		private Rigidbody m_RigidBody3D;

		// Token: 0x040001D8 RID: 472
		private Rigidbody2D m_RigidBody2D;

		// Token: 0x040001D9 RID: 473
		private CharacterController m_CharacterController;

		// Token: 0x040001DA RID: 474
		private bool m_Grounded = true;

		// Token: 0x040001DB RID: 475
		private Vector3 m_TargetSyncPosition;

		// Token: 0x040001DC RID: 476
		private Vector3 m_TargetSyncVelocity;

		// Token: 0x040001DD RID: 477
		private Vector3 m_FixedPosDiff;

		// Token: 0x040001DE RID: 478
		private Quaternion m_TargetSyncRotation3D;

		// Token: 0x040001DF RID: 479
		private Vector3 m_TargetSyncAngularVelocity3D;

		// Token: 0x040001E0 RID: 480
		private float m_TargetSyncRotation2D;

		// Token: 0x040001E1 RID: 481
		private float m_TargetSyncAngularVelocity2D;

		// Token: 0x040001E2 RID: 482
		private float m_LastClientSyncTime;

		// Token: 0x040001E3 RID: 483
		private float m_LastClientSendTime;

		// Token: 0x040001E4 RID: 484
		private Vector3 m_PrevPosition;

		// Token: 0x040001E5 RID: 485
		private Quaternion m_PrevRotation;

		// Token: 0x040001E6 RID: 486
		private float m_PrevRotation2D;

		// Token: 0x040001E7 RID: 487
		private float m_PrevVelocity;

		// Token: 0x040001E8 RID: 488
		private NetworkWriter m_LocalTransformWriter;

		// Token: 0x0200004F RID: 79
		public enum AxisSyncMode
		{
			// Token: 0x040001EA RID: 490
			None,
			// Token: 0x040001EB RID: 491
			AxisX,
			// Token: 0x040001EC RID: 492
			AxisY,
			// Token: 0x040001ED RID: 493
			AxisZ,
			// Token: 0x040001EE RID: 494
			AxisXY,
			// Token: 0x040001EF RID: 495
			AxisXZ,
			// Token: 0x040001F0 RID: 496
			AxisYZ,
			// Token: 0x040001F1 RID: 497
			AxisXYZ
		}

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x060003D3 RID: 979
		public delegate bool ClientMoveCallback2D(ref Vector2 position, ref Vector2 velocity, ref float rotation);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x060003D7 RID: 983
		public delegate bool ClientMoveCallback3D(ref Vector3 position, ref Vector3 velocity, ref Quaternion rotation);

		// Token: 0x02000052 RID: 82
		public enum CompressionSyncMode
		{
			// Token: 0x040001F3 RID: 499
			None,
			// Token: 0x040001F4 RID: 500
			Low,
			// Token: 0x040001F5 RID: 501
			High
		}

		// Token: 0x02000053 RID: 83
		public enum TransformSyncMode
		{
			// Token: 0x040001F7 RID: 503
			SyncNone,
			// Token: 0x040001F8 RID: 504
			SyncTransform,
			// Token: 0x040001F9 RID: 505
			SyncRigidbody2D,
			// Token: 0x040001FA RID: 506
			SyncRigidbody3D,
			// Token: 0x040001FB RID: 507
			SyncCharacterController
		}
	}
}
