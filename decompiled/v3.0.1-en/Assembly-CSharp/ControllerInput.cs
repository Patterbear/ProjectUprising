using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200038C RID: 908
public class ControllerInput : MonoBehaviour
{
	// Token: 0x06002011 RID: 8209 RVA: 0x000CE2D0 File Offset: 0x000CC4D0
	public static ControllerInput Create()
	{
		GameObject gameObject = GameObject.Find("ControllerListener");
		if (null == gameObject)
		{
			gameObject = new GameObject();
		}
		return gameObject.GetComponent<ControllerInput>() ?? gameObject.AddComponent<ControllerInput>();
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x000CE310 File Offset: 0x000CC510
	public void Awake()
	{
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x000CE314 File Offset: 0x000CC514
	public void Update()
	{
		if (Input.GetButtonDown("Auto_Button"))
		{
			EventManager.instance.Raise(new AutoAttackButtonEvent(AbilityButtonEvent.eType.Press));
		}
		if (Input.GetButtonUp("Auto_Button"))
		{
			EventManager.instance.Raise(new AutoAttackButtonEvent(AbilityButtonEvent.eType.Release));
		}
		foreach (KeyValuePair<string, int> keyValuePair in ControllerInput.abilityButtonMap)
		{
			if (Input.GetButtonDown(keyValuePair.Key))
			{
				EventManager.instance.Raise(new AbilityButtonEvent(keyValuePair.Value, AbilityButtonEvent.eType.Press));
			}
			if (Input.GetButtonUp(keyValuePair.Key))
			{
				EventManager.instance.Raise(new AbilityButtonEvent(keyValuePair.Value, AbilityButtonEvent.eType.Release));
			}
		}
		if (Input.GetButtonUp("Start_Button"))
		{
			GameObject gameObject = GameObject.Find("HeroSlidingTab");
			if (gameObject != null)
			{
				gameObject.GetComponent<UISlidingTab>().Toggle();
			}
		}
		EventManager.instance.Raise(new JoystickAxisEvent(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")));
	}

	// Token: 0x0400187F RID: 6271
	private static Dictionary<string, int> abilityButtonMap = new Dictionary<string, int>
	{
		{
			"Charge_Button",
			0
		},
		{
			"AOE_Button",
			1
		},
		{
			"Ultimate_Button",
			3
		},
		{
			"Mobility_Button",
			4
		}
	};
}
