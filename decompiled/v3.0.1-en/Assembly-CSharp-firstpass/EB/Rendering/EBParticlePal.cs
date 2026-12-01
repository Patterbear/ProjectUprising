using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace EB.Rendering
{
	// Token: 0x0200063A RID: 1594
	[ExecuteInEditMode]
	public class EBParticlePal : MonoBehaviour
	{
		// Token: 0x06002CD1 RID: 11473 RVA: 0x000B7CA0 File Offset: 0x000B5EA0
		public static void SetConfig(EBParticlePal.Config config)
		{
			EBParticlePal._config = config;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000B7CA8 File Offset: 0x000B5EA8
		public EBParticlePal.eQUALITY GetParticleQuality()
		{
			if (EBParticlePal._config != null)
			{
				return EBParticlePal._config.GetQualityHandler();
			}
			return EBParticlePal.eQUALITY.High;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000B7CC8 File Offset: 0x000B5EC8
		private void Awake()
		{
			if (this.isEnabled == null || this.isEnabled.Count != EBParticlePal.eQUALITY_COUNT)
			{
				this.isEnabled = new List<bool>
				{
					true,
					true,
					true
				};
			}
			if (base.GetComponent<ParticleSystem>() == null)
			{
				Debug.LogWarning("Particle system is null for " + base.gameObject.name, new object[]
				{
					base.gameObject
				});
			}
			else if (Application.isPlaying)
			{
				this.quality = this.GetParticleQuality();
				EBParticlePal.DestroyIfPossible(base.gameObject);
			}
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000B7D78 File Offset: 0x000B5F78
		private void Start()
		{
			if (this.conditions == null)
			{
				this.conditions = new List<EBParticlePal.Condition>();
			}
			List<EBParticlePal.Condition> list = new List<EBParticlePal.Condition>();
			bool flag = true;
			foreach (EBParticlePal.Condition condition in this.conditions)
			{
				EBParticlePal.Condition.Tuning tuning = condition.Tunings[(int)this.quality];
				if (condition.Trigger == EBParticlePal.eTRIGGER.Constant || tuning.Type == EBParticlePal.eTUNING.Constant)
				{
					if (condition.Parameter == EBParticlePal.ePARAMETER.StartingColor)
					{
						this.SetParameter(condition.Parameter, tuning.ConstantColor);
					}
					else
					{
						this.SetParameter(condition.Parameter, tuning.Constant);
					}
				}
				else
				{
					list.Add(condition);
					flag = false;
				}
			}
			this._ConditionsArray = list.ToArray();
			if (flag && Application.isPlaying)
			{
				base.enabled = false;
			}
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000B7E84 File Offset: 0x000B6084
		private void UpdateVelocity()
		{
			Vector3 vector = base.transform.position - this.lastPosition;
			float deltaTime = Time.deltaTime;
			this.velocity = this.VelocityDamping * this.velocity + (1f - this.VelocityDamping) * vector.magnitude / deltaTime;
			this.lastPosition = base.transform.position;
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000B7EEC File Offset: 0x000B60EC
		private void Update()
		{
			ParticleSystem component = base.GetComponent<ParticleSystem>();
			if (component == null)
			{
				return;
			}
			this.UpdateVelocity();
			if (this._ConditionsArray != null)
			{
				for (int i = 0; i < this._ConditionsArray.Length; i++)
				{
					EBParticlePal.Condition condition = this._ConditionsArray[i];
					EBParticlePal.Condition.Tuning tuning = condition.Tunings[(int)this.quality];
					float num = 0f;
					EBParticlePal.eTRIGGER trigger = condition.Trigger;
					if (trigger != EBParticlePal.eTRIGGER.Height)
					{
						if (trigger == EBParticlePal.eTRIGGER.Velocity)
						{
							num = this.velocity;
						}
					}
					else
					{
						num = base.transform.position.y;
					}
					float num2 = 0f;
					EBParticlePal.eTUNING type = tuning.Type;
					if (type != EBParticlePal.eTUNING.Linear)
					{
						if (type == EBParticlePal.eTUNING.Curve)
						{
							AnimationCurve curve = tuning.Curve;
							num2 = curve.Evaluate((num - tuning.MinX) / (tuning.MaxX - tuning.MinX));
						}
					}
					else
					{
						num2 = Mathf.Clamp01((num - tuning.MinX) / (tuning.MaxX - tuning.MinX));
					}
					EBParticlePal.ePARAMETER parameter = condition.Parameter;
					if (parameter != EBParticlePal.ePARAMETER.StartingColor)
					{
						float val = num2 * (tuning.MaxY - tuning.MinY) + tuning.MinY;
						this.SetParameter(condition.Parameter, val);
					}
					else
					{
						Color val2 = Color.Lerp(tuning.MinColor, tuning.MaxColor, num2);
						this.SetParameter(condition.Parameter, val2);
					}
				}
			}
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000B8084 File Offset: 0x000B6284
		private void SetParameter(EBParticlePal.ePARAMETER parameter, float val)
		{
			ParticleSystem component = base.GetComponent<ParticleSystem>();
			switch (parameter)
			{
			case EBParticlePal.ePARAMETER.EmissionRate:
				component.emission.rate.constantMax = val;
				break;
			case EBParticlePal.ePARAMETER.GravityMultiplier:
				component.gravityModifier = val;
				break;
			case EBParticlePal.ePARAMETER.StartingLifeSpan:
				component.startLifetime = val;
				break;
			case EBParticlePal.ePARAMETER.StartingRotation:
				component.startRotation = val;
				break;
			case EBParticlePal.ePARAMETER.StartingSize:
				component.startSize = val;
				break;
			case EBParticlePal.ePARAMETER.StartingSpeed:
				component.startSpeed = val;
				break;
			}
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000B8128 File Offset: 0x000B6328
		private void SetParameter(EBParticlePal.ePARAMETER parameter, Color val)
		{
			if (parameter == EBParticlePal.ePARAMETER.StartingColor)
			{
				base.GetComponent<ParticleSystem>().startColor = val;
			}
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000B815C File Offset: 0x000B635C
		public static bool DisabledByParticlePal(GameObject gameObject)
		{
			EBParticlePal component = gameObject.GetComponent<EBParticlePal>();
			if (component == null)
			{
				return false;
			}
			if (component.isEnabled == null || component.isEnabled.Count != EBParticlePal.eQUALITY_COUNT)
			{
				component.isEnabled = new List<bool>
				{
					true,
					true,
					true
				};
			}
			EBParticlePal.eQUALITY particleQuality = component.GetParticleQuality();
			return particleQuality == EBParticlePal.eQUALITY.Off || !component.isEnabled[(int)particleQuality];
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000B81E0 File Offset: 0x000B63E0
		public static bool WillDelete(GameObject gameObject)
		{
			if (!EBParticlePal.DisabledByParticlePal(gameObject))
			{
				return false;
			}
			bool flag = true;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				flag &= EBParticlePal.WillDelete(gameObject.transform.GetChild(i).gameObject);
			}
			return flag;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000B8234 File Offset: 0x000B6434
		private static void DestroyIfPossible(GameObject gameObject)
		{
			EBParticlePal component = gameObject.GetComponent<EBParticlePal>();
			if (component == null)
			{
				return;
			}
			if (EBParticlePal.WillDelete(gameObject))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				EBParticlePal.eQUALITY particleQuality = component.GetParticleQuality();
				if (particleQuality == EBParticlePal.eQUALITY.Off || !component.isEnabled[(int)particleQuality])
				{
					gameObject.GetComponent<ParticleSystem>().Pause();
					gameObject.GetComponent<ParticleSystem>().emission.enabled = false;
					component.enabled = false;
				}
			}
		}

		// Token: 0x04001B72 RID: 7026
		private static EBParticlePal.Config _config;

		// Token: 0x04001B73 RID: 7027
		public static int ePARAMETER_COUNT = Enum.GetValues(typeof(EBParticlePal.ePARAMETER)).Length;

		// Token: 0x04001B74 RID: 7028
		public static int eTRIGGER_COUNT = Enum.GetValues(typeof(EBParticlePal.eTRIGGER)).Length;

		// Token: 0x04001B75 RID: 7029
		public static int eTUNING_COUNT = Enum.GetValues(typeof(EBParticlePal.eTUNING)).Length;

		// Token: 0x04001B76 RID: 7030
		public static int eQUALITY_COUNT = Enum.GetValues(typeof(EBParticlePal.eQUALITY)).Length - 1;

		// Token: 0x04001B77 RID: 7031
		public List<EBParticlePal.Condition> conditions = new List<EBParticlePal.Condition>();

		// Token: 0x04001B78 RID: 7032
		public float VelocityDamping = 0.5f;

		// Token: 0x04001B79 RID: 7033
		public List<bool> isEnabled = new List<bool>();

		// Token: 0x04001B7A RID: 7034
		[NonSerialized]
		private EBParticlePal.Condition[] _ConditionsArray;

		// Token: 0x04001B7B RID: 7035
		private Vector3 lastPosition = Vector3.zero;

		// Token: 0x04001B7C RID: 7036
		private float velocity;

		// Token: 0x04001B7D RID: 7037
		[NonSerialized]
		private EBParticlePal.eQUALITY quality = EBParticlePal.eQUALITY.High;

		// Token: 0x0200063B RID: 1595
		public class Config
		{
			// Token: 0x04001B7E RID: 7038
			public EBParticlePal.Config.GetQuality GetQualityHandler;

			// Token: 0x0200093C RID: 2364
			// (Invoke) Token: 0x06003CC1 RID: 15553
			public delegate EBParticlePal.eQUALITY GetQuality();
		}

		// Token: 0x0200063C RID: 1596
		public enum eQUALITY
		{
			// Token: 0x04001B80 RID: 7040
			Off = -1,
			// Token: 0x04001B81 RID: 7041
			Low,
			// Token: 0x04001B82 RID: 7042
			Med,
			// Token: 0x04001B83 RID: 7043
			High
		}

		// Token: 0x0200063D RID: 1597
		public enum ePARAMETER
		{
			// Token: 0x04001B85 RID: 7045
			None,
			// Token: 0x04001B86 RID: 7046
			EmissionRate,
			// Token: 0x04001B87 RID: 7047
			GravityMultiplier,
			// Token: 0x04001B88 RID: 7048
			StartingColor,
			// Token: 0x04001B89 RID: 7049
			StartingLifeSpan,
			// Token: 0x04001B8A RID: 7050
			StartingRotation,
			// Token: 0x04001B8B RID: 7051
			StartingSize,
			// Token: 0x04001B8C RID: 7052
			StartingSpeed
		}

		// Token: 0x0200063E RID: 1598
		public enum eTRIGGER
		{
			// Token: 0x04001B8E RID: 7054
			Constant,
			// Token: 0x04001B8F RID: 7055
			Height,
			// Token: 0x04001B90 RID: 7056
			Velocity
		}

		// Token: 0x0200063F RID: 1599
		public enum eTUNING
		{
			// Token: 0x04001B92 RID: 7058
			Constant,
			// Token: 0x04001B93 RID: 7059
			Linear,
			// Token: 0x04001B94 RID: 7060
			Curve
		}

		// Token: 0x02000640 RID: 1600
		[Serializable]
		public class Condition
		{
			// Token: 0x06002CDD RID: 11485 RVA: 0x000B82B8 File Offset: 0x000B64B8
			public Condition()
			{
				this.Expanded = true;
				this.Parameter = EBParticlePal.ePARAMETER.None;
				this.Trigger = EBParticlePal.eTRIGGER.Constant;
				this.Tunings = new EBParticlePal.Condition.Tuning[EBParticlePal.eQUALITY_COUNT];
				for (int i = 0; i < EBParticlePal.eQUALITY_COUNT; i++)
				{
					this.Tunings[i] = new EBParticlePal.Condition.Tuning();
				}
			}

			// Token: 0x04001B95 RID: 7061
			[NonSerialized]
			public bool Expanded;

			// Token: 0x04001B96 RID: 7062
			[FormerlySerializedAs("parameter")]
			public EBParticlePal.ePARAMETER Parameter;

			// Token: 0x04001B97 RID: 7063
			[FormerlySerializedAs("trigger")]
			public EBParticlePal.eTRIGGER Trigger;

			// Token: 0x04001B98 RID: 7064
			[FormerlySerializedAs("tunings")]
			public EBParticlePal.Condition.Tuning[] Tunings;

			// Token: 0x02000641 RID: 1601
			[Serializable]
			public class Tuning
			{
				// Token: 0x06002CDE RID: 11486 RVA: 0x000B8314 File Offset: 0x000B6514
				public Tuning()
				{
					this.Type = EBParticlePal.eTUNING.Linear;
					this.Constant = 0f;
					this.ConstantColor = Color.white;
					this.Curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
					this.MinX = 0f;
					this.MinY = 0f;
					this.MaxX = 10f;
					this.MaxY = 10f;
					this.MinColor = Color.white;
					this.MaxColor = Color.white;
				}

				// Token: 0x04001B99 RID: 7065
				[FormerlySerializedAs("type")]
				public EBParticlePal.eTUNING Type;

				// Token: 0x04001B9A RID: 7066
				[FormerlySerializedAs("constant")]
				public float Constant;

				// Token: 0x04001B9B RID: 7067
				[FormerlySerializedAs("constantColor")]
				public Color ConstantColor;

				// Token: 0x04001B9C RID: 7068
				[FormerlySerializedAs("curve")]
				public AnimationCurve Curve;

				// Token: 0x04001B9D RID: 7069
				[FormerlySerializedAs("minX")]
				public float MinX;

				// Token: 0x04001B9E RID: 7070
				[FormerlySerializedAs("minY")]
				public float MinY;

				// Token: 0x04001B9F RID: 7071
				[FormerlySerializedAs("maxX")]
				public float MaxX;

				// Token: 0x04001BA0 RID: 7072
				[FormerlySerializedAs("maxY")]
				public float MaxY;

				// Token: 0x04001BA1 RID: 7073
				[FormerlySerializedAs("minColor")]
				public Color MinColor;

				// Token: 0x04001BA2 RID: 7074
				[FormerlySerializedAs("maxColor")]
				public Color MaxColor;
			}
		}
	}
}
