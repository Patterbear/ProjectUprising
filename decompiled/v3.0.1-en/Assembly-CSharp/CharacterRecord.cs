using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EB;
using EB.Sparx;

// Token: 0x020005E9 RID: 1513
public class CharacterRecord
{
	// Token: 0x06002FD6 RID: 12246 RVA: 0x00113450 File Offset: 0x00111650
	public CharacterRecord(CharacterData data)
	{
		this._characterRecordEntries = new List<ICharacterRecordEntry>();
		this.CustomizationRecord = new CharacterRecordEntryCustomization(this);
		this._characterRecordEntries.Add(this.CustomizationRecord);
		this.StatisticsRecord = new CharacterRecordEntryStatistics();
		this._characterRecordEntries.Add(this.StatisticsRecord);
		this.QuestsRecord = new CharacterRecordEntryQuests();
		this._characterRecordEntries.Add(this.QuestsRecord);
		this.FlagsRecord = new CharacterRecordEntryFlags();
		this._characterRecordEntries.Add(this.FlagsRecord);
		this.ConversationsRecord = new CharacterRecordEntryConversations();
		this._characterRecordEntries.Add(this.ConversationsRecord);
		this.StoryQuestsRecord = new CharacterRecordEntryStoryQuests();
		this._characterRecordEntries.Add(this.StoryQuestsRecord);
		this.ProgressFlagsRecord = new CharacterRecordEntryProgressFlags();
		this._characterRecordEntries.Add(this.ProgressFlagsRecord);
		this.EquipmentRecord = new SecureCharacterRecordEntryEquipment(this);
		this.SpiritsRecord = new SecureCharacterRecordEntrySpirits(this);
		this.GeneralRecord = new SecureCharacterRecordEntryGeneral(this);
		this.AbilitiesRecord = new SecureCharacterRecordEntryAbilities(this);
		this.CurrencyRecord = new SecureCharacterRecordEntryCurrency(this);
		this.ReputationRecord = new SecureCharacterRecordEntryReputation(this);
		this.ArmoryRecord = new SecureCharacterRecordEntryArmory(this);
		foreach (ICharacterRecordEntry characterRecordEntry in this._characterRecordEntries)
		{
			characterRecordEntry.Initialize();
		}
		this.EquipmentRecord.Initialize();
		this.SpiritsRecord.Initialize();
		this.GeneralRecord.Initialize();
		this.AbilitiesRecord.Initialize();
		this.CurrencyRecord.Initialize();
		this.ReputationRecord.Initialize();
		this.ArmoryRecord.Initialize();
		if (data == null)
		{
			return;
		}
		int id = data.Id;
		if (id < 0)
		{
			this.LoadState = CharacterRecord.LoadStateType.Failed;
			return;
		}
		this.PortraitId = data.PortraitId;
		this.LoadState = CharacterRecord.LoadStateType.Loading;
		this.Load(data, true, false);
	}

	// Token: 0x14000079 RID: 121
	// (add) Token: 0x06002FD8 RID: 12248 RVA: 0x001136D8 File Offset: 0x001118D8
	// (remove) Token: 0x06002FD9 RID: 12249 RVA: 0x001136F4 File Offset: 0x001118F4
	public event System.Action LoadEvent;

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x06002FDA RID: 12250 RVA: 0x00113710 File Offset: 0x00111910
	// (set) Token: 0x06002FDB RID: 12251 RVA: 0x00113718 File Offset: 0x00111918
	public int Id { get; private set; }

	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x06002FDC RID: 12252 RVA: 0x00113724 File Offset: 0x00111924
	// (set) Token: 0x06002FDD RID: 12253 RVA: 0x0011372C File Offset: 0x0011192C
	public string PortraitId { get; set; }

	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x06002FDE RID: 12254 RVA: 0x00113738 File Offset: 0x00111938
	// (set) Token: 0x06002FDF RID: 12255 RVA: 0x00113740 File Offset: 0x00111940
	public CharacterRecord.LoadStateType LoadState { get; private set; }

	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x0011374C File Offset: 0x0011194C
	// (set) Token: 0x06002FE1 RID: 12257 RVA: 0x00113754 File Offset: 0x00111954
	public CharacterRecordEntryCustomization CustomizationRecord { get; private set; }

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x00113760 File Offset: 0x00111960
	// (set) Token: 0x06002FE3 RID: 12259 RVA: 0x00113768 File Offset: 0x00111968
	public SecureCharacterRecordEntryAbilities AbilitiesRecord { get; private set; }

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x06002FE4 RID: 12260 RVA: 0x00113774 File Offset: 0x00111974
	// (set) Token: 0x06002FE5 RID: 12261 RVA: 0x0011377C File Offset: 0x0011197C
	public CharacterRecordEntryStatistics StatisticsRecord { get; private set; }

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00113788 File Offset: 0x00111988
	// (set) Token: 0x06002FE7 RID: 12263 RVA: 0x00113790 File Offset: 0x00111990
	public CharacterRecordEntryQuests QuestsRecord { get; private set; }

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x0011379C File Offset: 0x0011199C
	// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x001137A4 File Offset: 0x001119A4
	public CharacterRecordEntryFlags FlagsRecord { get; private set; }

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06002FEA RID: 12266 RVA: 0x001137B0 File Offset: 0x001119B0
	// (set) Token: 0x06002FEB RID: 12267 RVA: 0x001137B8 File Offset: 0x001119B8
	public CharacterRecordEntryConversations ConversationsRecord { get; private set; }

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x06002FEC RID: 12268 RVA: 0x001137C4 File Offset: 0x001119C4
	// (set) Token: 0x06002FED RID: 12269 RVA: 0x001137CC File Offset: 0x001119CC
	public CharacterRecordEntryStoryQuests StoryQuestsRecord { get; private set; }

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06002FEE RID: 12270 RVA: 0x001137D8 File Offset: 0x001119D8
	// (set) Token: 0x06002FEF RID: 12271 RVA: 0x001137E0 File Offset: 0x001119E0
	public CharacterRecordEntryProgressFlags ProgressFlagsRecord { get; private set; }

	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x001137EC File Offset: 0x001119EC
	// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x001137F4 File Offset: 0x001119F4
	public SecureCharacterRecordEntryGeneral GeneralRecord { get; private set; }

	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x00113800 File Offset: 0x00111A00
	// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x00113808 File Offset: 0x00111A08
	public SecureCharacterRecordEntryEquipment EquipmentRecord { get; private set; }

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x00113814 File Offset: 0x00111A14
	// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x0011381C File Offset: 0x00111A1C
	public SecureCharacterRecordEntrySpirits SpiritsRecord { get; private set; }

	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x00113828 File Offset: 0x00111A28
	// (set) Token: 0x06002FF7 RID: 12279 RVA: 0x00113830 File Offset: 0x00111A30
	public SecureCharacterRecordEntryCurrency CurrencyRecord { get; private set; }

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x0011383C File Offset: 0x00111A3C
	// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x00113844 File Offset: 0x00111A44
	public SecureCharacterRecordEntryReputation ReputationRecord { get; private set; }

	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x06002FFA RID: 12282 RVA: 0x00113850 File Offset: 0x00111A50
	// (set) Token: 0x06002FFB RID: 12283 RVA: 0x00113858 File Offset: 0x00111A58
	public CharacterData SparxCharacterData { get; set; }

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x06002FFC RID: 12284 RVA: 0x00113864 File Offset: 0x00111A64
	// (set) Token: 0x06002FFD RID: 12285 RVA: 0x0011386C File Offset: 0x00111A6C
	public SecureCharacterRecordEntryArmory ArmoryRecord { get; set; }

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x06002FFE RID: 12286 RVA: 0x00113878 File Offset: 0x00111A78
	// (set) Token: 0x06002FFF RID: 12287 RVA: 0x00113880 File Offset: 0x00111A80
	public bool Locked { get; private set; }

	// Token: 0x06003000 RID: 12288 RVA: 0x0011388C File Offset: 0x00111A8C
	public void Destroy()
	{
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x00113890 File Offset: 0x00111A90
	public void Dump(Hashtable properties)
	{
		foreach (ICharacterRecordEntry characterRecordEntry in this._characterRecordEntries)
		{
			characterRecordEntry.PrepareData();
			properties[characterRecordEntry.GetType().ToString()] = CharacterRecord.GetRecordHashtable(characterRecordEntry);
		}
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x0011390C File Offset: 0x00111B0C
	public void Load(CharacterData data, bool sendUpdateEvent = true, bool forceLoaded = false)
	{
		this.LoadState = CharacterRecord.LoadStateType.Loading;
		if (!forceLoaded)
		{
			if (data.Id < 0)
			{
				this.LoadState = CharacterRecord.LoadStateType.Failed;
				return;
			}
			this.Id = data.Id;
			this.PortraitId = data.PortraitId;
		}
		foreach (ICharacterRecordEntry characterRecordEntry in this._characterRecordEntries)
		{
			CharacterRecord.ReadFromHashtable(characterRecordEntry, data.Properties[characterRecordEntry.GetType().ToString()] as Hashtable);
		}
		this.EquipmentRecord.Load(data.Equipment);
		this.SpiritsRecord.Load(data.Spirits);
		this.GeneralRecord.Load(data.General);
		this.AbilitiesRecord.Load(data.Abilities);
		this.CurrencyRecord.Load(data.Currency);
		this.ReputationRecord.Load(data.FactionRep);
		this.ArmoryRecord.Load(data.Armory);
		if (this.LoadState == CharacterRecord.LoadStateType.Loading)
		{
			this.SparxCharacterData = data;
			this.LoadState = CharacterRecord.LoadStateType.Loaded;
		}
		if (this.LoadEvent != null)
		{
			this.LoadEvent();
		}
		if (sendUpdateEvent)
		{
			EventManager.instance.Raise(new CharacterRecordReloadEvent());
		}
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x00113A80 File Offset: 0x00111C80
	public static Hashtable GetRecordHashtable(ICharacterRecordEntry entry)
	{
		Hashtable hashtable = new Hashtable();
		foreach (FieldInfo fieldInfo in entry.GetType().GetFields())
		{
			if (CharacterRecord._JSONTypes.Contains(fieldInfo.FieldType))
			{
				hashtable[fieldInfo.Name] = fieldInfo.GetValue(entry);
			}
		}
		entry.SaveUniqueData(hashtable);
		return hashtable;
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x00113AE8 File Offset: 0x00111CE8
	public static void ReadFromHashtable(ICharacterRecordEntry entry, Hashtable record)
	{
		foreach (FieldInfo fieldInfo in entry.GetType().GetFields())
		{
			if (CharacterRecord._JSONTypes.Contains(fieldInfo.FieldType))
			{
				if (fieldInfo.FieldType == typeof(bool))
				{
					fieldInfo.SetValue(entry, Dot.Bool(fieldInfo.Name, record, (bool)fieldInfo.GetValue(entry)));
				}
				else if (fieldInfo.FieldType == typeof(float))
				{
					fieldInfo.SetValue(entry, Dot.Single(fieldInfo.Name, record, (float)fieldInfo.GetValue(entry)));
				}
				else if (fieldInfo.FieldType == typeof(long))
				{
					fieldInfo.SetValue(entry, Dot.Long(fieldInfo.Name, record, (long)fieldInfo.GetValue(entry)));
				}
				else if (fieldInfo.FieldType == typeof(int))
				{
					fieldInfo.SetValue(entry, Dot.Integer(fieldInfo.Name, record, (int)fieldInfo.GetValue(entry)));
				}
				else if (fieldInfo.FieldType == typeof(uint))
				{
					fieldInfo.SetValue(entry, Dot.UInteger(fieldInfo.Name, record, (uint)fieldInfo.GetValue(entry)));
				}
				else if (fieldInfo.FieldType == typeof(string))
				{
					fieldInfo.SetValue(entry, Dot.String(fieldInfo.Name, record, (string)fieldInfo.GetValue(entry)));
				}
			}
		}
		entry.LoadUniqueData(record);
	}

	// Token: 0x040038B5 RID: 14517
	private List<ICharacterRecordEntry> _characterRecordEntries = new List<ICharacterRecordEntry>();

	// Token: 0x040038B6 RID: 14518
	private Hashtable _stash;

	// Token: 0x040038B7 RID: 14519
	private static Type[] _JSONTypes = new Type[]
	{
		typeof(bool),
		typeof(float),
		typeof(long),
		typeof(int),
		typeof(uint),
		typeof(string)
	};

	// Token: 0x020005EA RID: 1514
	public enum LoadStateType
	{
		// Token: 0x040038CD RID: 14541
		Loading,
		// Token: 0x040038CE RID: 14542
		Loaded,
		// Token: 0x040038CF RID: 14543
		Failed
	}
}
