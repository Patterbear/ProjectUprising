using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x02000400 RID: 1024
	public class Gamepad : MonoBehaviour
	{
		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060018D5 RID: 6357 RVA: 0x00069340 File Offset: 0x00067540
		// (remove) Token: 0x060018D6 RID: 6358 RVA: 0x0006935C File Offset: 0x0006755C
		public event Gamepad.ControllerConnectionHandler OnControllerConnectionChanged;

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x00069378 File Offset: 0x00067578
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x00069380 File Offset: 0x00067580
		public static Gamepad Instance { get; private set; }

		// Token: 0x060018D9 RID: 6361 RVA: 0x00069388 File Offset: 0x00067588
		protected virtual void Awake()
		{
			Gamepad.Instance = this;
			for (int i = 0; i < 3; i++)
			{
				this.mEBGamepadData.Add(new Gamepad.SnapShotData());
			}
			this.SetupGamepad();
			if (this.mGamepadType != Gamepad.GAMEPAD_TYPE.NONE)
			{
				Screen.sleepTimeout = -1;
			}
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x000693D4 File Offset: 0x000675D4
		private void Update()
		{
			if (this.GamepadNumberChanged())
			{
				this._gamepadCount = this.DetermineGamepad();
				if (this.OnControllerConnectionChanged != null)
				{
					this.OnControllerConnectionChanged();
				}
			}
			this.mCurrentSnapshotIndex = (this.mCurrentSnapshotIndex + 1) % 3;
			this._knownPadMappings[this._readPadIdx]._readPadFn();
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x0006943C File Offset: 0x0006763C
		public Gamepad.GAMEPAD_TYPE GamepadType
		{
			get
			{
				return this.mGamepadType;
			}
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x00069444 File Offset: 0x00067644
		public void ToggleKeyboardGamepadType(bool enable)
		{
			this.mGamepadType = ((!enable) ? Gamepad.GAMEPAD_TYPE.NONE : Gamepad.GAMEPAD_TYPE.KEYBOARD);
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0006945C File Offset: 0x0006765C
		public bool ButtonDown(Gamepad.GAMEPAD_BUTTON button)
		{
			switch (this.mGamepadType)
			{
			case Gamepad.GAMEPAD_TYPE.GAMEPAD:
			case Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
				return this.GetGamepadButtonDown(button);
			case Gamepad.GAMEPAD_TYPE.KEYBOARD:
				if (button == Gamepad.GAMEPAD_BUTTON.DPAD_X)
				{
					return Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
				}
				if (button != Gamepad.GAMEPAD_BUTTON.DPAD_Y)
				{
					KeyCode keyCode = this.GamepadKeyboardMap[button];
					KeyCode keyCode2 = keyCode;
					return keyCode2 != KeyCode.None && Input.GetKey(keyCode);
				}
				return Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);
			default:
				return false;
			}
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00069504 File Offset: 0x00067704
		public bool ButtonReleased(Gamepad.GAMEPAD_BUTTON button)
		{
			switch (this.mGamepadType)
			{
			case Gamepad.GAMEPAD_TYPE.GAMEPAD:
			case Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
				return this.GetGamepadButtonValue(button, 1) != 0f && this.GetGamepadButtonValue(button, 0) == 0f;
			case Gamepad.GAMEPAD_TYPE.KEYBOARD:
				if (button == Gamepad.GAMEPAD_BUTTON.DPAD_X)
				{
					return Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow);
				}
				if (button != Gamepad.GAMEPAD_BUTTON.DPAD_Y)
				{
					KeyCode keyCode = this.GamepadKeyboardMap[button];
					KeyCode keyCode2 = keyCode;
					return keyCode2 != KeyCode.None && Input.GetKeyUp(keyCode);
				}
				return Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow);
			default:
				return false;
			}
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x000695C8 File Offset: 0x000677C8
		public bool ButtonPressed(Gamepad.GAMEPAD_BUTTON button)
		{
			switch (this.mGamepadType)
			{
			case Gamepad.GAMEPAD_TYPE.GAMEPAD:
			case Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
				return this.GetGamepadButtonValue(button, 2) == 0f && this.GetGamepadButtonValue(button, 1) == 0f && Mathf.Abs(this.GetGamepadButtonValue(button, 0)) != 0f;
			case Gamepad.GAMEPAD_TYPE.KEYBOARD:
				if (button == Gamepad.GAMEPAD_BUTTON.DPAD_X)
				{
					return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow);
				}
				if (button != Gamepad.GAMEPAD_BUTTON.DPAD_Y)
				{
					KeyCode keyCode = this.GamepadKeyboardMap[button];
					KeyCode keyCode2 = keyCode;
					return keyCode2 != KeyCode.None && Input.GetKeyDown(keyCode);
				}
				return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow);
			default:
				return false;
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000696A8 File Offset: 0x000678A8
		public float ButtonValue(Gamepad.GAMEPAD_BUTTON button)
		{
			switch (this.mGamepadType)
			{
			case Gamepad.GAMEPAD_TYPE.GAMEPAD:
			case Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
				return this.GetGamepadButtonValue(button, 0);
			case Gamepad.GAMEPAD_TYPE.KEYBOARD:
				if (button == Gamepad.GAMEPAD_BUTTON.DPAD_X)
				{
					return ((!Input.GetKey(KeyCode.LeftArrow)) ? 0f : -1f) + ((!Input.GetKey(KeyCode.RightArrow)) ? 0f : 1f);
				}
				if (button != Gamepad.GAMEPAD_BUTTON.DPAD_Y)
				{
					return (!this.ButtonDown(button)) ? 0f : 1f;
				}
				return ((!Input.GetKey(KeyCode.DownArrow)) ? 0f : -1f) + ((!Input.GetKey(KeyCode.UpArrow)) ? 0f : 1f);
			default:
				return 0f;
			}
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00069790 File Offset: 0x00067990
		public Vector2 LeftStick()
		{
			Gamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
			if (gamepadType != Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
			{
				return Vector2.zero;
			}
			return new Vector2(this.ButtonValue(Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_X), this.ButtonValue(Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y));
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x000697CC File Offset: 0x000679CC
		public Vector2 RightStick()
		{
			Gamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
			if (gamepadType != Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
			{
				return Vector2.zero;
			}
			return new Vector2(this.ButtonValue(Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X), this.ButtonValue(Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y));
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00069808 File Offset: 0x00067A08
		public Vector2 DPad()
		{
			Gamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
			if (gamepadType != Gamepad.GAMEPAD_TYPE.GAMEPAD && gamepadType != Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
			{
				return Vector2.zero;
			}
			return new Vector2(this.ButtonValue(Gamepad.GAMEPAD_BUTTON.DPAD_X), this.ButtonValue(Gamepad.GAMEPAD_BUTTON.DPAD_Y));
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00069848 File Offset: 0x00067A48
		public float GetGamepadButtonValue(Gamepad.GAMEPAD_BUTTON button, int framePast = 0)
		{
			int index = (3 + this.mCurrentSnapshotIndex - framePast) % 3;
			switch (button)
			{
			case Gamepad.GAMEPAD_BUTTON.DPAD_X:
				return this.mEBGamepadData[index].dpadX;
			case Gamepad.GAMEPAD_BUTTON.DPAD_Y:
				return this.mEBGamepadData[index].dpadY;
			case Gamepad.GAMEPAD_BUTTON.BUTTON_A:
				return this.mEBGamepadData[index].buttonA;
			case Gamepad.GAMEPAD_BUTTON.BUTTON_B:
				return this.mEBGamepadData[index].buttonB;
			case Gamepad.GAMEPAD_BUTTON.BUTTON_X:
				return this.mEBGamepadData[index].buttonX;
			case Gamepad.GAMEPAD_BUTTON.BUTTON_Y:
				return this.mEBGamepadData[index].buttonY;
			case Gamepad.GAMEPAD_BUTTON.LEFT_SHOULDER:
				return this.mEBGamepadData[index].leftShoulder;
			case Gamepad.GAMEPAD_BUTTON.RIGHT_SHOULDER:
				return this.mEBGamepadData[index].rightShoulder;
			case Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_X:
				return this.mEBGamepadData[index].leftThumbstickX;
			case Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y:
				return this.mEBGamepadData[index].leftThumbstickY;
			case Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X:
				return this.mEBGamepadData[index].rightThumbstickX;
			case Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y:
				return this.mEBGamepadData[index].rightThumbstickY;
			case Gamepad.GAMEPAD_BUTTON.LEFT_TRIGGER:
				return this.mEBGamepadData[index].leftTrigger;
			case Gamepad.GAMEPAD_BUTTON.RIGHT_TRIGGER:
				return this.mEBGamepadData[index].rightTrigger;
			case Gamepad.GAMEPAD_BUTTON.BUTTON_PAUSE:
				return this.mEBGamepadData[index].pause;
			default:
				return 0f;
			}
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x000699C0 File Offset: 0x00067BC0
		public bool GetGamepadButtonDown(Gamepad.GAMEPAD_BUTTON button)
		{
			return Mathf.Abs(this.GetGamepadButtonValue(button, 0)) > 0f;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x000699D8 File Offset: 0x00067BD8
		private void ReadNullPad()
		{
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000699DC File Offset: 0x00067BDC
		private void ReadAndroid()
		{
			Gamepad.SnapShotData snapShotData = this.mEBGamepadData[this.mCurrentSnapshotIndex];
			snapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
			snapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
			snapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
			snapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
			snapShotData.leftThumbstickX = Input.GetAxis("X axis");
			snapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			snapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
			snapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
			snapShotData.dpadX = Input.GetAxis("5th axis");
			snapShotData.dpadY = -Input.GetAxis("6th axis");
			snapShotData.leftTrigger = Input.GetAxis("7th axis");
			snapShotData.rightTrigger = Input.GetAxis("8th axis");
			snapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
			snapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00069B58 File Offset: 0x00067D58
		private void Read360()
		{
			Gamepad.SnapShotData snapShotData = this.mEBGamepadData[this.mCurrentSnapshotIndex];
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				snapShotData.buttonX = ((!Input.GetButton("joystick button 18")) ? 0f : 1f);
				snapShotData.buttonY = ((!Input.GetButton("joystick button 19")) ? 0f : 1f);
				snapShotData.buttonA = ((!Input.GetButton("joystick button 16")) ? 0f : 1f);
				snapShotData.buttonB = ((!Input.GetButton("joystick button 17")) ? 0f : 1f);
				snapShotData.leftThumbstickX = Input.GetAxis("X axis");
				snapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
				snapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
				snapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
				snapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 8")) ? 0f : 1f) : -1f);
				snapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : -1f);
				snapShotData.leftTrigger = Input.GetAxis("5th axis");
				snapShotData.rightTrigger = Input.GetAxis("6th axis");
				snapShotData.leftShoulder = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
				snapShotData.rightShoulder = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
				snapShotData.pause = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
			}
			else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
			{
				snapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
				snapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
				snapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
				snapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
				snapShotData.leftThumbstickX = Input.GetAxis("X axis");
				snapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
				snapShotData.rightThumbstickX = Input.GetAxis("4th axis");
				snapShotData.rightThumbstickY = -Input.GetAxis("5th axis");
				snapShotData.dpadX = Input.GetAxis("6th axis");
				snapShotData.dpadY = Input.GetAxis("7th axis");
				snapShotData.leftTrigger = Input.GetAxis("9th axis");
				snapShotData.rightTrigger = Input.GetAxis("10th axis");
				snapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
				snapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
				snapShotData.pause = ((!Input.GetButton("joystick button 7")) ? 0f : 1f);
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00069F00 File Offset: 0x00068100
		private void ReadiOSExtendedGamepad()
		{
			Gamepad.SnapShotData snapShotData = this.mEBGamepadData[this.mCurrentSnapshotIndex];
			snapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
			snapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
			snapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
			snapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
			snapShotData.leftThumbstickX = Input.GetAxis("X axis");
			snapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			snapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
			snapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
			snapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : -1f);
			snapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 4")) ? 0f : 1f) : -1f);
			snapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
			snapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
			snapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
			snapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
			snapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x0006A120 File Offset: 0x00068320
		private void ReadiOSBasicGamepad()
		{
			Gamepad.SnapShotData snapShotData = this.mEBGamepadData[this.mCurrentSnapshotIndex];
			snapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
			snapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
			snapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
			snapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
			snapShotData.dpadX = Input.GetAxis("X axis");
			snapShotData.dpadY = -Input.GetAxis("Y axis");
			snapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
			snapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
			snapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
			snapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
			snapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x0006A2A4 File Offset: 0x000684A4
		private int KnownPad(string padName)
		{
			return this._knownPadMappings.FindIndex((Gamepad.PadMapping p) => padName.Contains(p._identification));
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x0006A2D8 File Offset: 0x000684D8
		private void SetupGamepad()
		{
			this._readPadIdx = 0;
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "null",
				_readPadFn = new Gamepad.ReadControllerFn(this.ReadNullPad),
				_eType = Gamepad.GAMEPAD_TYPE.NONE
			});
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "NVIDIA Corporation NVIDIA Controller v01",
				_readPadFn = new Gamepad.ReadControllerFn(this.ReadAndroid),
				_eType = Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
			});
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "360",
				_readPadFn = new Gamepad.ReadControllerFn(this.Read360),
				_eType = Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
			});
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "extended",
				_readPadFn = new Gamepad.ReadControllerFn(this.ReadiOSExtendedGamepad),
				_eType = Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
			});
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "basic",
				_readPadFn = new Gamepad.ReadControllerFn(this.ReadiOSBasicGamepad),
				_eType = Gamepad.GAMEPAD_TYPE.GAMEPAD
			});
			this._knownPadMappings.Add(new Gamepad.PadMapping
			{
				_identification = "Broadcom Bluetooth HID",
				_readPadFn = new Gamepad.ReadControllerFn(this.ReadAndroid),
				_eType = Gamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
			});
			this._gamepadCount = this.DetermineGamepad();
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0006A45C File Offset: 0x0006865C
		private bool GamepadNumberChanged()
		{
			string[] joystickNames = Input.GetJoystickNames();
			return joystickNames.Length != this._gamepadCount;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x0006A480 File Offset: 0x00068680
		private int DetermineGamepad()
		{
			this.mGamepadType = Gamepad.GAMEPAD_TYPE.NONE;
			string[] joystickNames = Input.GetJoystickNames();
			if (joystickNames.Length > 0)
			{
				int num = this.KnownPad(joystickNames[0]);
				if (num != -1)
				{
					this._readPadIdx = num;
					Debug.Log(string.Format("Detected controller : {0} ({1})  ", num, this._knownPadMappings[num]._identification), new object[0]);
					this.mGamepadType = this._knownPadMappings[this._readPadIdx]._eType;
				}
			}
			return joystickNames.Length;
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x0006A50C File Offset: 0x0006870C
		public static Gamepad.GAMEPAD_TYPE TheGamepadType()
		{
			if (Gamepad.Instance)
			{
				return Gamepad.Instance.GamepadType;
			}
			return Gamepad.GAMEPAD_TYPE.NONE;
		}

		// Token: 0x04001084 RID: 4228
		private const float XBOX_CONTROLLER_DEAD_ZONE = 0.2f;

		// Token: 0x04001085 RID: 4229
		private const int SNAPSHOT_BUFFER_SIZE = 3;

		// Token: 0x04001086 RID: 4230
		public readonly Dictionary<Gamepad.GAMEPAD_BUTTON, KeyCode> GamepadKeyboardMap = new Dictionary<Gamepad.GAMEPAD_BUTTON, KeyCode>
		{
			{
				Gamepad.GAMEPAD_BUTTON.DPAD_X,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.DPAD_Y,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.BUTTON_A,
				KeyCode.S
			},
			{
				Gamepad.GAMEPAD_BUTTON.BUTTON_B,
				KeyCode.D
			},
			{
				Gamepad.GAMEPAD_BUTTON.BUTTON_X,
				KeyCode.A
			},
			{
				Gamepad.GAMEPAD_BUTTON.BUTTON_Y,
				KeyCode.W
			},
			{
				Gamepad.GAMEPAD_BUTTON.LEFT_SHOULDER,
				KeyCode.K
			},
			{
				Gamepad.GAMEPAD_BUTTON.RIGHT_SHOULDER,
				KeyCode.L
			},
			{
				Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_X,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y,
				KeyCode.None
			},
			{
				Gamepad.GAMEPAD_BUTTON.LEFT_TRIGGER,
				KeyCode.I
			},
			{
				Gamepad.GAMEPAD_BUTTON.RIGHT_TRIGGER,
				KeyCode.O
			},
			{
				Gamepad.GAMEPAD_BUTTON.BUTTON_PAUSE,
				KeyCode.P
			}
		};

		// Token: 0x04001087 RID: 4231
		protected List<Gamepad.SnapShotData> mEBGamepadData = new List<Gamepad.SnapShotData>(3);

		// Token: 0x04001088 RID: 4232
		protected int mCurrentSnapshotIndex;

		// Token: 0x04001089 RID: 4233
		protected Gamepad.GAMEPAD_TYPE mGamepadType;

		// Token: 0x0400108A RID: 4234
		public bool ShowDebugInfo;

		// Token: 0x0400108B RID: 4235
		public bool ShowKeyboardMapping;

		// Token: 0x0400108C RID: 4236
		private int _readPadIdx;

		// Token: 0x0400108D RID: 4237
		private List<Gamepad.PadMapping> _knownPadMappings = new List<Gamepad.PadMapping>();

		// Token: 0x0400108E RID: 4238
		private int _gamepadCount;

		// Token: 0x02000401 RID: 1025
		public enum GAMEPAD_TYPE
		{
			// Token: 0x04001092 RID: 4242
			NONE,
			// Token: 0x04001093 RID: 4243
			GAMEPAD,
			// Token: 0x04001094 RID: 4244
			EXTENDED_GAMEPAD,
			// Token: 0x04001095 RID: 4245
			KEYBOARD
		}

		// Token: 0x02000402 RID: 1026
		public enum GAMEPAD_BUTTON
		{
			// Token: 0x04001097 RID: 4247
			DPAD_X,
			// Token: 0x04001098 RID: 4248
			DPAD_Y,
			// Token: 0x04001099 RID: 4249
			BUTTON_A,
			// Token: 0x0400109A RID: 4250
			BUTTON_B,
			// Token: 0x0400109B RID: 4251
			BUTTON_X,
			// Token: 0x0400109C RID: 4252
			BUTTON_Y,
			// Token: 0x0400109D RID: 4253
			LEFT_SHOULDER,
			// Token: 0x0400109E RID: 4254
			RIGHT_SHOULDER,
			// Token: 0x0400109F RID: 4255
			LEFT_THUMBSTICK_X,
			// Token: 0x040010A0 RID: 4256
			LEFT_THUMBSTICK_Y,
			// Token: 0x040010A1 RID: 4257
			RIGHT_THUMBSTICK_X,
			// Token: 0x040010A2 RID: 4258
			RIGHT_THUMBSTICK_Y,
			// Token: 0x040010A3 RID: 4259
			LEFT_TRIGGER,
			// Token: 0x040010A4 RID: 4260
			RIGHT_TRIGGER,
			// Token: 0x040010A5 RID: 4261
			BUTTON_PAUSE
		}

		// Token: 0x02000403 RID: 1027
		public class SnapShotData
		{
			// Token: 0x040010A6 RID: 4262
			public float dpadX;

			// Token: 0x040010A7 RID: 4263
			public float dpadY;

			// Token: 0x040010A8 RID: 4264
			public float buttonA;

			// Token: 0x040010A9 RID: 4265
			public float buttonB;

			// Token: 0x040010AA RID: 4266
			public float buttonX;

			// Token: 0x040010AB RID: 4267
			public float buttonY;

			// Token: 0x040010AC RID: 4268
			public float leftShoulder;

			// Token: 0x040010AD RID: 4269
			public float rightShoulder;

			// Token: 0x040010AE RID: 4270
			public float pause;

			// Token: 0x040010AF RID: 4271
			public float gamepadType;

			// Token: 0x040010B0 RID: 4272
			public float leftThumbstickX;

			// Token: 0x040010B1 RID: 4273
			public float leftThumbstickY;

			// Token: 0x040010B2 RID: 4274
			public float rightThumbstickX;

			// Token: 0x040010B3 RID: 4275
			public float rightThumbstickY;

			// Token: 0x040010B4 RID: 4276
			public float leftTrigger;

			// Token: 0x040010B5 RID: 4277
			public float rightTrigger;
		}

		// Token: 0x02000404 RID: 1028
		private struct PadMapping
		{
			// Token: 0x040010B6 RID: 4278
			public string _identification;

			// Token: 0x040010B7 RID: 4279
			public Gamepad.ReadControllerFn _readPadFn;

			// Token: 0x040010B8 RID: 4280
			public Gamepad.GAMEPAD_TYPE _eType;
		}

		// Token: 0x0200091E RID: 2334
		// (Invoke) Token: 0x06003C49 RID: 15433
		public delegate void ControllerConnectionHandler();

		// Token: 0x0200091F RID: 2335
		// (Invoke) Token: 0x06003C4D RID: 15437
		private delegate void ReadControllerFn();
	}
}
