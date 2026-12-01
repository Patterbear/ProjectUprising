using System;
using UnityEngine;

// Token: 0x02000B0B RID: 2827
public class CharacterPortraitSetupManager : MonoBehaviour
{
	// Token: 0x17000DC1 RID: 3521
	// (get) Token: 0x060056AB RID: 22187 RVA: 0x001BEA98 File Offset: 0x001BCC98
	public GameObject[] RaceSpecificCamerasMale
	{
		get
		{
			return this._raceSpecificCamerasMale;
		}
	}

	// Token: 0x17000DC2 RID: 3522
	// (get) Token: 0x060056AC RID: 22188 RVA: 0x001BEAA0 File Offset: 0x001BCCA0
	public GameObject[] RaceSpecificCamerasFemale
	{
		get
		{
			return this._raceSpecificCamerasFemale;
		}
	}

	// Token: 0x17000DC3 RID: 3523
	// (get) Token: 0x060056AD RID: 22189 RVA: 0x001BEAA8 File Offset: 0x001BCCA8
	public float RimMult
	{
		get
		{
			return this._rimMult;
		}
	}

	// Token: 0x17000DC4 RID: 3524
	// (get) Token: 0x060056AE RID: 22190 RVA: 0x001BEAB0 File Offset: 0x001BCCB0
	public float RimThreshold
	{
		get
		{
			return this._rimThreshold;
		}
	}

	// Token: 0x17000DC5 RID: 3525
	// (get) Token: 0x060056AF RID: 22191 RVA: 0x001BEAB8 File Offset: 0x001BCCB8
	public float RimPower
	{
		get
		{
			return this._rimPower;
		}
	}

	// Token: 0x17000DC6 RID: 3526
	// (get) Token: 0x060056B0 RID: 22192 RVA: 0x001BEAC0 File Offset: 0x001BCCC0
	public Color RimColor
	{
		get
		{
			return this._rimColor;
		}
	}

	// Token: 0x17000DC7 RID: 3527
	// (get) Token: 0x060056B1 RID: 22193 RVA: 0x001BEAC8 File Offset: 0x001BCCC8
	public eZoneSet LightModel
	{
		get
		{
			return this._lightModel;
		}
	}

	// Token: 0x17000DC8 RID: 3528
	// (get) Token: 0x060056B2 RID: 22194 RVA: 0x001BEAD0 File Offset: 0x001BCCD0
	// (set) Token: 0x060056B3 RID: 22195 RVA: 0x001BEAD8 File Offset: 0x001BCCD8
	public int LightProfileType
	{
		get
		{
			return this._lightProfileType;
		}
		set
		{
			this._lightProfileType = value;
		}
	}

	// Token: 0x060056B4 RID: 22196 RVA: 0x001BEAE4 File Offset: 0x001BCCE4
	public GameObject GetCamera(NPCPrefabRecipeModel.eBasePrefabType baseType, eGender gender, string race)
	{
		if (!string.IsNullOrEmpty(race))
		{
			if (gender == eGender.Male)
			{
				for (int i = 0; i < this._raceSpecificCamerasMale.Length; i++)
				{
					if (this._raceSpecificCamerasMale[i].name.Contains(race))
					{
						return this._raceSpecificCamerasMale[i];
					}
				}
			}
			else
			{
				for (int j = 0; j < this._raceSpecificCamerasFemale.Length; j++)
				{
					if (this._raceSpecificCamerasFemale[j].name.Contains(race))
					{
						return this._raceSpecificCamerasFemale[j];
					}
				}
			}
		}
		if (gender == eGender.Male)
		{
			if (baseType == NPCPrefabRecipeModel.eBasePrefabType.Base)
			{
				return this._baseMale;
			}
			if (baseType != NPCPrefabRecipeModel.eBasePrefabType.LittleBase)
			{
				return this._baseMale;
			}
			return this._littleMale;
		}
		else
		{
			if (baseType == NPCPrefabRecipeModel.eBasePrefabType.Base)
			{
				return this._baseFemale;
			}
			if (baseType != NPCPrefabRecipeModel.eBasePrefabType.LittleBase)
			{
				return this._baseFemale;
			}
			return this._littleFemale;
		}
	}

	// Token: 0x04005B58 RID: 23384
	[SerializeField]
	private GameObject _baseMale;

	// Token: 0x04005B59 RID: 23385
	[SerializeField]
	private GameObject _baseFemale;

	// Token: 0x04005B5A RID: 23386
	[SerializeField]
	private GameObject _littleMale;

	// Token: 0x04005B5B RID: 23387
	[SerializeField]
	private GameObject _littleFemale;

	// Token: 0x04005B5C RID: 23388
	[SerializeField]
	private GameObject[] _raceSpecificCamerasMale;

	// Token: 0x04005B5D RID: 23389
	[SerializeField]
	private GameObject[] _raceSpecificCamerasFemale;

	// Token: 0x04005B5E RID: 23390
	[SerializeField]
	private float _rimMult = 1.7f;

	// Token: 0x04005B5F RID: 23391
	[SerializeField]
	private float _rimThreshold = 1.35f;

	// Token: 0x04005B60 RID: 23392
	[SerializeField]
	private float _rimPower = 1.9f;

	// Token: 0x04005B61 RID: 23393
	[SerializeField]
	private Color _rimColor = new Color(0.196f, 0.294f, 0.352f);

	// Token: 0x04005B62 RID: 23394
	[SerializeField]
	private eZoneSet _lightModel;

	// Token: 0x04005B63 RID: 23395
	[SerializeField]
	private int _lightProfileType;
}
