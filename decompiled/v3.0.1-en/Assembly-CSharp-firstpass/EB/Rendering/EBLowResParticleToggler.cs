using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000649 RID: 1609
	[ExecuteInEditMode]
	public class EBLowResParticleToggler : MonoBehaviour
	{
		// Token: 0x06002CF5 RID: 11509 RVA: 0x000B91D0 File Offset: 0x000B73D0
		public static void SetConfig(EBLowResParticleToggler.Config config)
		{
			EBLowResParticleToggler._config = config;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000B91D8 File Offset: 0x000B73D8
		public static bool LowResParticlesEnabled()
		{
			return EBLowResParticleToggler._config != null && EBLowResParticleToggler._config.LowResParticlesHandler();
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000B91F8 File Offset: 0x000B73F8
		private static bool DisabledByLowResParticleToggler(GameObject gameObject)
		{
			EBLowResParticleToggler component = gameObject.GetComponent<EBLowResParticleToggler>();
			if (component == null)
			{
				return false;
			}
			bool flag = EBLowResParticleToggler.LowResParticlesEnabled();
			return (flag && component.State == EBLowResParticleToggler.eState.KillWhenLowResBufferIsOn) || (!flag && component.State == EBLowResParticleToggler.eState.RenderIntoLowResBuffer);
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000B9248 File Offset: 0x000B7448
		private static bool WillDelete(GameObject gameObject)
		{
			if (!EBLowResParticleToggler.DisabledByLowResParticleToggler(gameObject))
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				flag &= EBLowResParticleToggler.WillDelete(gameObject.transform.GetChild(i).gameObject);
			}
			return flag;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000B929C File Offset: 0x000B749C
		private static void DestroyIfPossible(GameObject gameObject)
		{
			EBLowResParticleToggler component = gameObject.GetComponent<EBLowResParticleToggler>();
			if (component == null)
			{
				return;
			}
			if (EBLowResParticleToggler.WillDelete(gameObject))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				bool flag = EBLowResParticleToggler.LowResParticlesEnabled();
				ParticleSystem.EmissionModule emission = gameObject.GetComponent<ParticleSystem>().emission;
				if ((flag && component.State == EBLowResParticleToggler.eState.KillWhenLowResBufferIsOn) || (!flag && component.State == EBLowResParticleToggler.eState.RenderIntoLowResBuffer))
				{
					emission.enabled = false;
					gameObject.GetComponent<Renderer>().enabled = false;
				}
				else
				{
					emission.enabled = true;
					gameObject.GetComponent<Renderer>().enabled = true;
				}
			}
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000B9338 File Offset: 0x000B7538
		private void UpdateParticleEmission()
		{
			if (this._particleSystem == null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				EBLowResParticleToggler.DestroyIfPossible(base.gameObject);
			}
			else
			{
				bool flag = EBLowResParticleToggler.LowResParticlesEnabled();
				if ((flag && this.State == EBLowResParticleToggler.eState.KillWhenLowResBufferIsOn) || (!flag && this.State == EBLowResParticleToggler.eState.RenderIntoLowResBuffer))
				{
					base.GetComponent<Renderer>().enabled = false;
				}
				else
				{
					base.GetComponent<Renderer>().enabled = true;
				}
			}
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000B93B8 File Offset: 0x000B75B8
		public void Awake()
		{
			this._particleSystem = base.GetComponent<ParticleSystem>();
			this.UpdateParticleEmission();
		}

		// Token: 0x04001BD1 RID: 7121
		public EBLowResParticleToggler.eState State;

		// Token: 0x04001BD2 RID: 7122
		private ParticleSystem _particleSystem;

		// Token: 0x04001BD3 RID: 7123
		private static EBLowResParticleToggler.Config _config;

		// Token: 0x0200064A RID: 1610
		public enum eState
		{
			// Token: 0x04001BD5 RID: 7125
			KillWhenLowResBufferIsOn,
			// Token: 0x04001BD6 RID: 7126
			RenderIntoLowResBuffer
		}

		// Token: 0x0200064B RID: 1611
		public class Config
		{
			// Token: 0x04001BD7 RID: 7127
			public EBLowResParticleToggler.Config.LowResParticlesEnabled LowResParticlesHandler;

			// Token: 0x02000940 RID: 2368
			// (Invoke) Token: 0x06003CD1 RID: 15569
			public delegate bool LowResParticlesEnabled();
		}
	}
}
