using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000B03 RID: 2819
public class UISpiritsIcon : MonoBehaviour
{
	// Token: 0x0600566D RID: 22125 RVA: 0x001BD924 File Offset: 0x001BBB24
	private void OnEnable()
	{
		CharacterNotificationManager manager = Hub.Instance.GetManager<CharacterNotificationManager>();
		CharacterNotificationManager characterNotificationManager = manager;
		characterNotificationManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Combine(characterNotificationManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		EventManager.instance.AddListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded), 0);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		this.GetComponents();
		if (this._characterRecord != null)
		{
			this._characterRecord.SpiritsRecord.onNewSpiritsChange += this.OnNewSpiritsChange;
		}
		this.CheckSpirits();
	}

	// Token: 0x0600566E RID: 22126 RVA: 0x001BD9C0 File Offset: 0x001BBBC0
	private void OnDisable()
	{
		CharacterNotificationManager manager = Hub.Instance.GetManager<CharacterNotificationManager>();
		CharacterNotificationManager characterNotificationManager = manager;
		characterNotificationManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(characterNotificationManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		EventManager.instance.RemoveListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded));
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		if (this._characterRecord != null)
		{
			this._characterRecord.SpiritsRecord.onNewSpiritsChange -= this.OnNewSpiritsChange;
		}
	}

	// Token: 0x0600566F RID: 22127 RVA: 0x001BDA50 File Offset: 0x001BBC50
	private void OnLevelStart(LevelStartEvent e)
	{
		this.GetComponents();
		this.CheckSpirits();
	}

	// Token: 0x06005670 RID: 22128 RVA: 0x001BDA60 File Offset: 0x001BBC60
	private void OnSpiritsChanged(SpiritsChangedData changeData)
	{
		this.CheckSpirits();
	}

	// Token: 0x06005671 RID: 22129 RVA: 0x001BDA68 File Offset: 0x001BBC68
	private void OnCharacterLoaded(OnCharacterLoadedEvent evt)
	{
		this.CheckSpirits();
	}

	// Token: 0x06005672 RID: 22130 RVA: 0x001BDA70 File Offset: 0x001BBC70
	private void OnNewSpiritsChange(SecureCharacterRecordEntrySpirits record)
	{
		this.CheckSpirits();
	}

	// Token: 0x06005673 RID: 22131 RVA: 0x001BDA78 File Offset: 0x001BBC78
	private void GetComponents()
	{
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			this._spiritInventoryComponent = gameObject.GetComponent<SpiritInventoryComponent>();
		}
		this._characterRecord = CharacterManager.Instance.CurrentCharacter;
	}

	// Token: 0x06005674 RID: 22132 RVA: 0x001BDAB4 File Offset: 0x001BBCB4
	private void CheckSpirits()
	{
		if (this._spiritInventoryComponent == null)
		{
			return;
		}
		this.fullSpiritsIcon.SetActive(this._spiritInventoryComponent.AreSpiritsOverflowing);
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		int num = (currentCharacter == null) ? 0 : currentCharacter.SpiritsRecord.newSpiritUIDs.Count;
		if (num > 0)
		{
			this.newSpiritsLabel.LiteralText = num.ToString();
		}
		this.newSpiritsIcon.SetActive(num > 0);
		bool active = false;
		if (currentCharacter != null)
		{
			for (int i = 0; i < 5; i++)
			{
				if (currentCharacter.SpiritsRecord.IsSlotUnlocked(i) && !currentCharacter.ProgressFlagsRecord.abilitySlotsFilledFlags[i])
				{
					active = true;
					break;
				}
			}
		}
		this.newBanner.SetActive(active);
	}

	// Token: 0x04005B26 RID: 23334
	public GameObject newSpiritsIcon;

	// Token: 0x04005B27 RID: 23335
	public GameObject fullSpiritsIcon;

	// Token: 0x04005B28 RID: 23336
	public UILabel newSpiritsLabel;

	// Token: 0x04005B29 RID: 23337
	public GameObject newBanner;

	// Token: 0x04005B2A RID: 23338
	public GameObject vfx;

	// Token: 0x04005B2B RID: 23339
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x04005B2C RID: 23340
	private CharacterRecord _characterRecord;
}
