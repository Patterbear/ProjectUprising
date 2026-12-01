using System;
using System.Collections.Generic;
using UnityEngine.Networking.NetworkSystem;

namespace UnityEngine.Networking
{
	// Token: 0x0200001A RID: 26
	public class NetworkCRC
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000079A4 File Offset: 0x00005BA4
		internal static NetworkCRC singleton
		{
			get
			{
				if (NetworkCRC.s_Singleton == null)
				{
					NetworkCRC.s_Singleton = new NetworkCRC();
				}
				return NetworkCRC.s_Singleton;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000079C0 File Offset: 0x00005BC0
		public Dictionary<string, int> scripts
		{
			get
			{
				return this.m_Scripts;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000079C8 File Offset: 0x00005BC8
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000079D4 File Offset: 0x00005BD4
		public static bool scriptCRCCheck
		{
			get
			{
				return NetworkCRC.singleton.m_ScriptCRCCheck;
			}
			set
			{
				NetworkCRC.singleton.m_ScriptCRCCheck = value;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000079E4 File Offset: 0x00005BE4
		internal static bool Validate(CRCMessageEntry[] scripts, int numChannels)
		{
			return NetworkCRC.singleton.ValidateInternal(scripts, numChannels);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000079F4 File Offset: 0x00005BF4
		private bool ValidateInternal(CRCMessageEntry[] remoteScripts, int numChannels)
		{
			if (this.m_Scripts.Count != remoteScripts.Length)
			{
				if (LogFilter.logWarn)
				{
					Debug.LogWarning("Network configuration mismatch detected. The number of networked scripts on the client does not match the number of networked scripts on the server. This could be caused by lazy loading of scripts on the client. This warning can be disabled by the checkbox in NetworkManager Script CRC Check.");
				}
				this.Dump(remoteScripts);
				return false;
			}
			foreach (CRCMessageEntry crcmessageEntry in remoteScripts)
			{
				if (LogFilter.logDebug)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Script: ",
						crcmessageEntry.name,
						" Channel: ",
						crcmessageEntry.channel
					}));
				}
				if (this.m_Scripts.ContainsKey(crcmessageEntry.name))
				{
					int num = this.m_Scripts[crcmessageEntry.name];
					if (num != (int)crcmessageEntry.channel)
					{
						if (LogFilter.logError)
						{
							Debug.LogError(string.Concat(new object[]
							{
								"HLAPI CRC Channel Mismatch. Script: ",
								crcmessageEntry.name,
								" LocalChannel: ",
								num,
								" RemoteChannel: ",
								crcmessageEntry.channel
							}));
						}
						this.Dump(remoteScripts);
						return false;
					}
				}
				if ((int)crcmessageEntry.channel >= numChannels)
				{
					if (LogFilter.logError)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"HLAPI CRC channel out of range! Script: ",
							crcmessageEntry.name,
							" Channel: ",
							crcmessageEntry.channel
						}));
					}
					this.Dump(remoteScripts);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007B88 File Offset: 0x00005D88
		private void Dump(CRCMessageEntry[] remoteScripts)
		{
			foreach (string text in this.m_Scripts.Keys)
			{
				Debug.Log(string.Concat(new object[]
				{
					"CRC Local Dump ",
					text,
					" : ",
					this.m_Scripts[text]
				}));
			}
			foreach (CRCMessageEntry crcmessageEntry in remoteScripts)
			{
				Debug.Log(string.Concat(new object[]
				{
					"CRC Remote Dump ",
					crcmessageEntry.name,
					" : ",
					crcmessageEntry.channel
				}));
			}
		}

		// Token: 0x040000C7 RID: 199
		internal static NetworkCRC s_Singleton;

		// Token: 0x040000C8 RID: 200
		private Dictionary<string, int> m_Scripts = new Dictionary<string, int>();

		// Token: 0x040000C9 RID: 201
		private bool m_ScriptCRCCheck;
	}
}
