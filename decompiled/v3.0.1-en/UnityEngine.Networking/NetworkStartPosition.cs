using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000034 RID: 52
	[AddComponentMenu("Network/NetworkStartPosition")]
	[DisallowMultipleComponent]
	public class NetworkStartPosition : MonoBehaviour
	{
		// Token: 0x06000344 RID: 836 RVA: 0x00012888 File Offset: 0x00010A88
		public void Awake()
		{
			NetworkManager.RegisterStartPosition(base.transform);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00012898 File Offset: 0x00010A98
		public void OnDestroy()
		{
			NetworkManager.UnRegisterStartPosition(base.transform);
		}
	}
}
