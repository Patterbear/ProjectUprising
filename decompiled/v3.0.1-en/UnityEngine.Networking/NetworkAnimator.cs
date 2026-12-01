using System;
using UnityEngine.Networking.NetworkSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000010 RID: 16
	[RequireComponent(typeof(NetworkIdentity))]
	[RequireComponent(typeof(Animator))]
	[DisallowMultipleComponent]
	[AddComponentMenu("Network/NetworkAnimator")]
	public class NetworkAnimator : NetworkBehaviour
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000047BC File Offset: 0x000029BC
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000047C4 File Offset: 0x000029C4
		public Animator animator
		{
			get
			{
				return this.m_Animator;
			}
			set
			{
				this.m_Animator = value;
				this.ResetParameterOptions();
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000047D4 File Offset: 0x000029D4
		public void SetParameterAutoSend(int index, bool value)
		{
			if (value)
			{
				this.m_ParameterSendBits |= 1U << index;
			}
			else
			{
				this.m_ParameterSendBits &= ~(1U << index);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004808 File Offset: 0x00002A08
		public bool GetParameterAutoSend(int index)
		{
			return (this.m_ParameterSendBits & 1U << index) != 0U;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004820 File Offset: 0x00002A20
		internal void ResetParameterOptions()
		{
			Debug.Log("ResetParameterOptions");
			this.m_ParameterSendBits = 0U;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004834 File Offset: 0x00002A34
		public override void OnStartAuthority()
		{
			this.m_ParameterWriter = new NetworkWriter();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004844 File Offset: 0x00002A44
		private void FixedUpdate()
		{
			if (this.m_ParameterWriter == null)
			{
				return;
			}
			this.CheckSendRate();
			int stateHash;
			float normalizedTime;
			if (!this.CheckAnimStateChanged(out stateHash, out normalizedTime))
			{
				return;
			}
			AnimationMessage animationMessage = new AnimationMessage();
			animationMessage.netId = base.netId;
			animationMessage.stateHash = stateHash;
			animationMessage.normalizedTime = normalizedTime;
			this.m_ParameterWriter.SeekZero();
			this.WriteParameters(this.m_ParameterWriter, false);
			animationMessage.parameters = this.m_ParameterWriter.ToArray();
			if (base.hasAuthority || ClientScene.readyConnection != null)
			{
				ClientScene.readyConnection.Send(40, animationMessage);
				return;
			}
			if (base.isServer && !base.localPlayerAuthority)
			{
				NetworkServer.SendToReady(base.gameObject, 40, animationMessage);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004908 File Offset: 0x00002B08
		private bool CheckAnimStateChanged(out int stateHash, out float normalizedTime)
		{
			stateHash = 0;
			normalizedTime = 0f;
			if (this.m_Animator.IsInTransition(0))
			{
				AnimatorTransitionInfo animatorTransitionInfo = this.m_Animator.GetAnimatorTransitionInfo(0);
				if (animatorTransitionInfo.fullPathHash != this.m_TransitionHash)
				{
					this.m_TransitionHash = animatorTransitionInfo.fullPathHash;
					this.m_AnimationHash = 0;
					return true;
				}
				return false;
			}
			else
			{
				AnimatorStateInfo currentAnimatorStateInfo = this.m_Animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.fullPathHash != this.m_AnimationHash)
				{
					if (this.m_AnimationHash != 0)
					{
						stateHash = currentAnimatorStateInfo.fullPathHash;
						normalizedTime = currentAnimatorStateInfo.normalizedTime;
					}
					this.m_TransitionHash = 0;
					this.m_AnimationHash = currentAnimatorStateInfo.fullPathHash;
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000049BC File Offset: 0x00002BBC
		private void CheckSendRate()
		{
			if (this.GetNetworkSendInterval() != 0f && this.m_SendTimer < Time.time)
			{
				this.m_SendTimer = Time.time + this.GetNetworkSendInterval();
				AnimationParametersMessage animationParametersMessage = new AnimationParametersMessage();
				animationParametersMessage.netId = base.netId;
				this.m_ParameterWriter.SeekZero();
				this.WriteParameters(this.m_ParameterWriter, true);
				animationParametersMessage.parameters = this.m_ParameterWriter.ToArray();
				if (base.hasAuthority && ClientScene.readyConnection != null)
				{
					ClientScene.readyConnection.Send(41, animationParametersMessage);
					return;
				}
				if (base.isServer && !base.localPlayerAuthority)
				{
					NetworkServer.SendToReady(base.gameObject, 41, animationParametersMessage);
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004A80 File Offset: 0x00002C80
		private void SetSendTrackingParam(string p, int i)
		{
			p = "Sent Param: " + p;
			if (i == 0)
			{
				this.param0 = p;
			}
			if (i == 1)
			{
				this.param1 = p;
			}
			if (i == 2)
			{
				this.param2 = p;
			}
			if (i == 3)
			{
				this.param3 = p;
			}
			if (i == 4)
			{
				this.param4 = p;
			}
			if (i == 5)
			{
				this.param5 = p;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004AF0 File Offset: 0x00002CF0
		private void SetRecvTrackingParam(string p, int i)
		{
			p = "Recv Param: " + p;
			if (i == 0)
			{
				this.param0 = p;
			}
			if (i == 1)
			{
				this.param1 = p;
			}
			if (i == 2)
			{
				this.param2 = p;
			}
			if (i == 3)
			{
				this.param3 = p;
			}
			if (i == 4)
			{
				this.param4 = p;
			}
			if (i == 5)
			{
				this.param5 = p;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004B60 File Offset: 0x00002D60
		internal void HandleAnimMsg(AnimationMessage msg, NetworkReader reader)
		{
			if (base.hasAuthority)
			{
				return;
			}
			if (msg.stateHash != 0)
			{
				this.m_Animator.Play(msg.stateHash, 0, msg.normalizedTime);
			}
			this.ReadParameters(reader, false);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004B9C File Offset: 0x00002D9C
		internal void HandleAnimParamsMsg(AnimationParametersMessage msg, NetworkReader reader)
		{
			if (base.hasAuthority)
			{
				return;
			}
			this.ReadParameters(reader, true);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004BB4 File Offset: 0x00002DB4
		internal void HandleAnimTriggerMsg(int hash)
		{
			this.m_Animator.SetTrigger(hash);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004BC4 File Offset: 0x00002DC4
		private void WriteParameters(NetworkWriter writer, bool autoSend)
		{
			for (int i = 0; i < this.m_Animator.parameters.Length; i++)
			{
				if (!autoSend || this.GetParameterAutoSend(i))
				{
					AnimatorControllerParameter animatorControllerParameter = this.m_Animator.parameters[i];
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
					{
						writer.WritePackedUInt32((uint)this.m_Animator.GetInteger(animatorControllerParameter.nameHash));
						this.SetSendTrackingParam(animatorControllerParameter.name + ":" + this.m_Animator.GetInteger(animatorControllerParameter.nameHash), i);
					}
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
					{
						writer.Write(this.m_Animator.GetFloat(animatorControllerParameter.nameHash));
						this.SetSendTrackingParam(animatorControllerParameter.name + ":" + this.m_Animator.GetFloat(animatorControllerParameter.nameHash), i);
					}
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
					{
						writer.Write(this.m_Animator.GetBool(animatorControllerParameter.nameHash));
						this.SetSendTrackingParam(animatorControllerParameter.name + ":" + this.m_Animator.GetBool(animatorControllerParameter.nameHash), i);
					}
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004D04 File Offset: 0x00002F04
		private void ReadParameters(NetworkReader reader, bool autoSend)
		{
			for (int i = 0; i < this.m_Animator.parameters.Length; i++)
			{
				if (!autoSend || this.GetParameterAutoSend(i))
				{
					AnimatorControllerParameter animatorControllerParameter = this.m_Animator.parameters[i];
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Int)
					{
						int num = (int)reader.ReadPackedUInt32();
						this.m_Animator.SetInteger(animatorControllerParameter.nameHash, num);
						this.SetRecvTrackingParam(animatorControllerParameter.name + ":" + num, i);
					}
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Float)
					{
						float num2 = reader.ReadSingle();
						this.m_Animator.SetFloat(animatorControllerParameter.nameHash, num2);
						this.SetRecvTrackingParam(animatorControllerParameter.name + ":" + num2, i);
					}
					if (animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
					{
						bool flag = reader.ReadBoolean();
						this.m_Animator.SetBool(animatorControllerParameter.nameHash, flag);
						this.SetRecvTrackingParam(animatorControllerParameter.name + ":" + flag, i);
					}
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004E20 File Offset: 0x00003020
		public override bool OnSerialize(NetworkWriter writer, bool forceAll)
		{
			if (forceAll)
			{
				if (this.m_Animator.IsInTransition(0))
				{
					AnimatorStateInfo nextAnimatorStateInfo = this.m_Animator.GetNextAnimatorStateInfo(0);
					writer.Write(nextAnimatorStateInfo.fullPathHash);
					writer.Write(nextAnimatorStateInfo.normalizedTime);
				}
				else
				{
					AnimatorStateInfo currentAnimatorStateInfo = this.m_Animator.GetCurrentAnimatorStateInfo(0);
					writer.Write(currentAnimatorStateInfo.fullPathHash);
					writer.Write(currentAnimatorStateInfo.normalizedTime);
				}
				this.WriteParameters(writer, false);
				return true;
			}
			return false;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004EA4 File Offset: 0x000030A4
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
			if (initialState)
			{
				int stateNameHash = reader.ReadInt32();
				float normalizedTime = reader.ReadSingle();
				this.ReadParameters(reader, false);
				this.m_Animator.Play(stateNameHash, 0, normalizedTime);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004EDC File Offset: 0x000030DC
		public void SetTrigger(string triggerName)
		{
			this.SetTrigger(Animator.StringToHash(triggerName));
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004EEC File Offset: 0x000030EC
		public void SetTrigger(int hash)
		{
			AnimationTriggerMessage animationTriggerMessage = new AnimationTriggerMessage();
			animationTriggerMessage.netId = base.netId;
			animationTriggerMessage.hash = hash;
			if (base.hasAuthority && base.localPlayerAuthority)
			{
				if (NetworkClient.allClients.Count > 0)
				{
					NetworkConnection readyConnection = ClientScene.readyConnection;
					if (readyConnection != null)
					{
						readyConnection.Send(42, animationTriggerMessage);
					}
				}
				return;
			}
			if (base.isServer && !base.localPlayerAuthority)
			{
				NetworkServer.SendToReady(base.gameObject, 42, animationTriggerMessage);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004F74 File Offset: 0x00003174
		internal static void OnAnimationServerMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationMessage>(NetworkAnimator.s_AnimationMessage);
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnAnimationMessage for netId=",
					NetworkAnimator.s_AnimationMessage.netId,
					" conn=",
					netMsg.conn
				}));
			}
			GameObject gameObject = NetworkServer.FindLocalObject(NetworkAnimator.s_AnimationMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				NetworkReader reader = new NetworkReader(NetworkAnimator.s_AnimationMessage.parameters);
				component.HandleAnimMsg(NetworkAnimator.s_AnimationMessage, reader);
				NetworkServer.SendToReady(gameObject, 40, NetworkAnimator.s_AnimationMessage);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000502C File Offset: 0x0000322C
		internal static void OnAnimationParametersServerMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationParametersMessage>(NetworkAnimator.s_AnimationParametersMessage);
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnAnimationParametersMessage for netId=",
					NetworkAnimator.s_AnimationParametersMessage.netId,
					" conn=",
					netMsg.conn
				}));
			}
			GameObject gameObject = NetworkServer.FindLocalObject(NetworkAnimator.s_AnimationParametersMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				NetworkReader reader = new NetworkReader(NetworkAnimator.s_AnimationParametersMessage.parameters);
				component.HandleAnimParamsMsg(NetworkAnimator.s_AnimationParametersMessage, reader);
				NetworkServer.SendToReady(gameObject, 41, NetworkAnimator.s_AnimationParametersMessage);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000050E4 File Offset: 0x000032E4
		internal static void OnAnimationTriggerServerMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationTriggerMessage>(NetworkAnimator.s_AnimationTriggerMessage);
			if (LogFilter.logDev)
			{
				Debug.Log(string.Concat(new object[]
				{
					"OnAnimationTriggerMessage for netId=",
					NetworkAnimator.s_AnimationTriggerMessage.netId,
					" conn=",
					netMsg.conn
				}));
			}
			GameObject gameObject = NetworkServer.FindLocalObject(NetworkAnimator.s_AnimationTriggerMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				component.HandleAnimTriggerMsg(NetworkAnimator.s_AnimationTriggerMessage.hash);
				NetworkServer.SendToReady(gameObject, 42, NetworkAnimator.s_AnimationTriggerMessage);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005190 File Offset: 0x00003390
		internal static void OnAnimationClientMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationMessage>(NetworkAnimator.s_AnimationMessage);
			GameObject gameObject = ClientScene.FindLocalObject(NetworkAnimator.s_AnimationMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				NetworkReader reader = new NetworkReader(NetworkAnimator.s_AnimationMessage.parameters);
				component.HandleAnimMsg(NetworkAnimator.s_AnimationMessage, reader);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000051F4 File Offset: 0x000033F4
		internal static void OnAnimationParametersClientMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationParametersMessage>(NetworkAnimator.s_AnimationParametersMessage);
			GameObject gameObject = ClientScene.FindLocalObject(NetworkAnimator.s_AnimationParametersMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				NetworkReader reader = new NetworkReader(NetworkAnimator.s_AnimationParametersMessage.parameters);
				component.HandleAnimParamsMsg(NetworkAnimator.s_AnimationParametersMessage, reader);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005258 File Offset: 0x00003458
		internal static void OnAnimationTriggerClientMessage(NetworkMessage netMsg)
		{
			netMsg.ReadMessage<AnimationTriggerMessage>(NetworkAnimator.s_AnimationTriggerMessage);
			GameObject gameObject = ClientScene.FindLocalObject(NetworkAnimator.s_AnimationTriggerMessage.netId);
			if (gameObject == null)
			{
				return;
			}
			NetworkAnimator component = gameObject.GetComponent<NetworkAnimator>();
			if (component != null)
			{
				component.HandleAnimTriggerMsg(NetworkAnimator.s_AnimationTriggerMessage.hash);
			}
		}

		// Token: 0x04000076 RID: 118
		[SerializeField]
		private Animator m_Animator;

		// Token: 0x04000077 RID: 119
		[SerializeField]
		private uint m_ParameterSendBits;

		// Token: 0x04000078 RID: 120
		private static AnimationMessage s_AnimationMessage = new AnimationMessage();

		// Token: 0x04000079 RID: 121
		private static AnimationParametersMessage s_AnimationParametersMessage = new AnimationParametersMessage();

		// Token: 0x0400007A RID: 122
		private static AnimationTriggerMessage s_AnimationTriggerMessage = new AnimationTriggerMessage();

		// Token: 0x0400007B RID: 123
		private int m_AnimationHash;

		// Token: 0x0400007C RID: 124
		private int m_TransitionHash;

		// Token: 0x0400007D RID: 125
		private NetworkWriter m_ParameterWriter;

		// Token: 0x0400007E RID: 126
		private float m_SendTimer;

		// Token: 0x0400007F RID: 127
		public string param0;

		// Token: 0x04000080 RID: 128
		public string param1;

		// Token: 0x04000081 RID: 129
		public string param2;

		// Token: 0x04000082 RID: 130
		public string param3;

		// Token: 0x04000083 RID: 131
		public string param4;

		// Token: 0x04000084 RID: 132
		public string param5;
	}
}
