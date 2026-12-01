using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000600 RID: 1536
public class SecureCharacterRecordEntryGeneral : SecureCharacterRecordEntry
{
	// Token: 0x06003119 RID: 12569 RVA: 0x001195CC File Offset: 0x001177CC
	public SecureCharacterRecordEntryGeneral(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x1700070F RID: 1807
	// (get) Token: 0x0600311A RID: 12570 RVA: 0x001195E8 File Offset: 0x001177E8
	// (set) Token: 0x0600311B RID: 12571 RVA: 0x001195F0 File Offset: 0x001177F0
	public int xp
	{
		get
		{
			return this._xp;
		}
		set
		{
			if (this._xp != value || this._previousXP == -1)
			{
				this._previousXP = this._xp;
				this._xp = value;
			}
		}
	}

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x0600311C RID: 12572 RVA: 0x00119620 File Offset: 0x00117820
	public int PreviousXP
	{
		get
		{
			return this._previousXP;
		}
	}

	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x0600311D RID: 12573 RVA: 0x00119628 File Offset: 0x00117828
	// (set) Token: 0x0600311E RID: 12574 RVA: 0x00119630 File Offset: 0x00117830
	public eClass Class
	{
		get
		{
			return this.characterClass;
		}
		set
		{
			this.characterClass = value;
		}
	}

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x0600311F RID: 12575 RVA: 0x0011963C File Offset: 0x0011783C
	// (set) Token: 0x06003120 RID: 12576 RVA: 0x0011966C File Offset: 0x0011786C
	public RaceModel race
	{
		get
		{
			if (this.cachedRaceModel == null)
			{
				this.cachedRaceModel = RaceCatalog.Instance.GetModel(this.characterRace);
			}
			return this.cachedRaceModel;
		}
		set
		{
			if (this.cachedRaceModel != value)
			{
				this.cachedRaceModel = value;
				this.characterRace = ((!(value == null)) ? value.GetId() : 0);
			}
		}
	}

	// Token: 0x17000713 RID: 1811
	// (get) Token: 0x06003121 RID: 12577 RVA: 0x001196B0 File Offset: 0x001178B0
	public int CharacterRace
	{
		get
		{
			return this.characterRace;
		}
	}

	// Token: 0x17000714 RID: 1812
	// (get) Token: 0x06003122 RID: 12578 RVA: 0x001196B8 File Offset: 0x001178B8
	public string name
	{
		get
		{
			return this._fullname;
		}
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x06003123 RID: 12579 RVA: 0x001196C0 File Offset: 0x001178C0
	public CharacterModel CharacterModel
	{
		get
		{
			if (this._characterModel != null)
			{
				return this._characterModel;
			}
			this._characterModel = CharacterCatalog.Instance.GetPlayerModel(this.Class.ToString(), this.gender);
			return this._characterModel;
		}
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x00119714 File Offset: 0x00117914
	public override void Initialize()
	{
		this.firstname = CharacterConstants.CharacterDefaultFirstname;
		this.lastname = CharacterConstants.CharacterDefaultLastname;
		this._fullname = this.firstname + " " + this.lastname;
		this.availableTitleIds = new List<string>();
		this.currentTitleId = string.Empty;
		this.xp = 0;
		this.level = 1;
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00119778 File Offset: 0x00117978
	public override void PrepareData()
	{
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x0011977C File Offset: 0x0011797C
	public override void SaveUniqueData(Hashtable record)
	{
		Hashtable hashtable = new Hashtable();
		foreach (int num in this.completedDungeons)
		{
			hashtable.Add(num, 1);
		}
		record["xp"] = this.xp;
		record["completedDungeons"] = hashtable;
		record["class"] = (int)this.characterClass;
		record["gender"] = (int)this.gender;
		record["act"] = this.act;
		record["hasRedeemedFTESpirit"] = this.hasRedeemedFTESpirit;
		record["name"] = (this._fullname = this.firstname + " " + this.lastname);
		record["race"] = this.characterRace;
		record["currentTitleId"] = this.currentTitleId;
		record["availableTitleIds"] = this.availableTitleIds;
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x001198D0 File Offset: 0x00117AD0
	public override void LoadUniqueData(Hashtable record)
	{
		this.completedDungeons.Clear();
		Hashtable hashtable = Dot.Object("completedDungeons", record, new Hashtable());
		foreach (object value in hashtable.Keys)
		{
			this.completedDungeons.Add(Convert.ToInt32(value));
		}
		this.characterClass = (eClass)Dot.Integer("class", record, 2);
		this.gender = (eGender)Dot.Integer("gender", record, 0);
		this.act = Dot.Integer("act", record, 1);
		this.xp = Dot.Integer("xp", record, 0);
		this.hasRedeemedFTESpirit = Dot.Bool("hasRedeemedFTESpirit", record, false);
		if (this.hasRedeemedFTESpirit)
		{
			StoryTaskMonitor.TryCompleteQuestType(QuestObjective.eType.SpinGacha);
		}
		string name = Dot.String("race", record, "Human");
		this.characterRace = Dot.Integer("race", record, 0);
		if (this.characterRace == 0)
		{
			this.characterRace = RaceCatalog.Instance.GetModel(name).GetId();
		}
		this._fullname = Dot.String("name", record, string.Empty);
		string[] array = this._fullname.Split(new char[]
		{
			' '
		});
		if (array.Length > 0)
		{
			this.firstname = array[0];
		}
		if (array.Length > 1)
		{
			this.lastname = array[1];
		}
		this.currentTitleId = Dot.String("currentTitleId", record, string.Empty);
		this.availableTitleIds.Clear();
		ArrayList arrayList = Dot.Array("availableTitleIds", record, null);
		if (arrayList != null)
		{
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.availableTitleIds.Add(arrayList[i].ToString());
			}
		}
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x00119AD8 File Offset: 0x00117CD8
	public override void Update(System.Action<eResponseCode> callback = null, bool alwaysUpdate = false)
	{
		base.Update(callback, false);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x00119AE4 File Offset: 0x00117CE4
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
		if (GlobalUIData.Instance.IsFirstLevelFinished())
		{
			Leaderboards.ReportStoryProgress(this.act);
		}
	}

	// Token: 0x04003972 RID: 14706
	private string _fullname;

	// Token: 0x04003973 RID: 14707
	public string lastname;

	// Token: 0x04003974 RID: 14708
	public string firstname;

	// Token: 0x04003975 RID: 14709
	public eClass characterClass;

	// Token: 0x04003976 RID: 14710
	public eGender gender;

	// Token: 0x04003977 RID: 14711
	public int act;

	// Token: 0x04003978 RID: 14712
	private int _xp;

	// Token: 0x04003979 RID: 14713
	private int _previousXP = -1;

	// Token: 0x0400397A RID: 14714
	public int level;

	// Token: 0x0400397B RID: 14715
	private int characterRace;

	// Token: 0x0400397C RID: 14716
	private RaceModel cachedRaceModel;

	// Token: 0x0400397D RID: 14717
	public string currentTitleId;

	// Token: 0x0400397E RID: 14718
	public List<string> availableTitleIds;

	// Token: 0x0400397F RID: 14719
	public HashSet<int> completedDungeons = new HashSet<int>();

	// Token: 0x04003980 RID: 14720
	public bool hasRedeemedFTESpirit;

	// Token: 0x04003981 RID: 14721
	private CharacterModel _characterModel;
}
