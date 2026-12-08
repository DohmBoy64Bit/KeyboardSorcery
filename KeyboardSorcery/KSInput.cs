using ThunderRoad;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KeyboardSorcery
{
    /// <summary>
    /// Minimal keyboard/mouse input for Blade & Sorcery's non-VR path.
    /// All bindings come from KeyboardSorcery/bindings.json; F5 reloads it.
    /// </summary>
    public class KSInput : InputGamepad
    {
        private const float HandMoveSensitivity = 0.0012f;
        private const float HeadLookSensitivity = 0.12f;
        private const float HandRotateSensitivity = 0.2f;
        private const float DepthSensitivity = 0.0015f;
        private const float MaxHandDistance = 0.95f;

        private readonly Vector2[] handOffset = new Vector2[2];
        private readonly float[] handDepth = new float[2];
        private readonly float[] handYaw = new float[2];
        private readonly float[] handPitch = new float[2];
        private readonly Vector3[] lastGrip = new Vector3[2];
        private readonly bool[] hasLast = new bool[2];

        private int frames;
        private int lastLogFrame = -999;
        private bool hideCursor = true;

        public KSInput()
        {
            KSLog.Info("[KeyboardSorcery] KSInput constructed");
        }

        public override void Update()
        {
            if (!Player.local || !Player.local.creature || Mouse.current == null || UnityEngine.InputSystem.Keyboard.current == null)
            {
                return;
            }
            PlayerControl.chainButtonPressed = false;
            PlayerControl.chainActionDone = false;

            if (!enabled)
            {
                return;
            }

            Transform head = Player.local.head.transform;
            Mouse mouse = Mouse.current;
            Vector2 mouseDelta = mouse.delta.ReadValue();

            if (Bindings.WasPressed(Bindings.Reload))
            {
                Bindings.Load();
                KSLog.Info("[KeyboardSorcery] Reloaded bindings from " + Bindings.ConfigPath);
                return;
            }

            // VR menu button -> configured key. While the player menu is open, let
            // the mouse act as a cursor and suspend look/hand control.
            bool menuOpen = UIPlayerMenu.instance != null && UIPlayerMenu.instance.IsShownToPlayer;

            if (Bindings.WasPressed(Bindings.ToggleCursor))
            {
                hideCursor = !hideCursor;
                KSLog.Info("[KeyboardSorcery] Cursor hidden=" + hideCursor);
            }

            ApplyCursor(menuOpen);

            if (Bindings.WasPressed(Bindings.Menu) && UIPlayerMenu.instance != null)
            {
                PlayerControl.local.ToggleMenu(!menuOpen, false);
                ApplyCursor(!menuOpen);
                Player.local.locomotion.Turn(0f, Locomotion.TurnMode.Smooth);
                return;
            }
            if (menuOpen)
            {
                Player.local.locomotion.Turn(0f, Locomotion.TurnMode.Smooth);
                return;
            }

            PlayerControl.chainButtonPressed = Bindings.IsPressed(Bindings.ChainModifier);

            bool controllingRight = Bindings.IsMousePressed(Bindings.RightHandButton);
            bool controllingLeft = Bindings.IsMousePressed(Bindings.LeftHandButton);

            // Mouse turns the head only when neither hand button is held.
            // Q/E turn independently, so you can still turn while positioning a hand.
            float keyTurn = (Bindings.IsPressed(Bindings.TurnRight) ? 1f : 0f)
                          - (Bindings.IsPressed(Bindings.TurnLeft) ? 1f : 0f);
            float mouseTurn = (controllingRight || controllingLeft)
                ? 0f
                : mouseDelta.x * HeadLookSensitivity;
            float turnInput = mouseTurn + keyTurn * KeyboardSorceryOptions.TurnSpeed * Time.unscaledDeltaTime;
            Player.local.locomotion.Turn(turnInput, Locomotion.TurnMode.Smooth);

            if (controllingRight || controllingLeft)
            {
                Side controlledSide = controllingRight ? Side.Right : Side.Left;
                int i = (int)controlledSide;
                handOffset[i] += mouseDelta * HandMoveSensitivity;

                if (Bindings.IsPressed(Bindings.HandRotateModifier))
                {
                    handYaw[i] += mouseDelta.x * HandRotateSensitivity;
                    handPitch[i] = Mathf.Clamp(handPitch[i] - mouseDelta.y * HandRotateSensitivity, -80f, 80f);
                }

                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    handDepth[i] = Mathf.Clamp(handDepth[i] + scroll * DepthSensitivity, -0.35f, 0.45f);
                }
            }
            else
            {
                float pitch = NormalizeAngle(head.eulerAngles.x);
                pitch = Mathf.Clamp(pitch - mouseDelta.y * HeadLookSensitivity, -80f, 80f);
                head.eulerAngles = new Vector3(pitch, head.eulerAngles.y, 0f);
            }

            Vector2 move = new Vector2(
                (Bindings.IsPressed(Bindings.MoveRight) ? 1f : 0f) - (Bindings.IsPressed(Bindings.MoveLeft) ? 1f : 0f),
                (Bindings.IsPressed(Bindings.MoveForward) ? 1f : 0f) - (Bindings.IsPressed(Bindings.MoveBackward) ? 1f : 0f));
            sprinting = Bindings.IsPressed(Bindings.Sprint);
            Move(move);

            if (Bindings.WasPressed(Bindings.Jump))
            {
                Player.local.locomotion.Jump(true);
            }
            if (Bindings.WasReleased(Bindings.Jump))
            {
                Player.local.locomotion.Jump(false);
            }
            if (Bindings.WasPressed(Bindings.Crouch))
            {
                Player.local.crouching = !Player.local.crouching;
            }
            if (Bindings.WasPressed(Bindings.Kick))
            {
                PlayerControl.local.Kick(true);
            }
            if (Bindings.WasReleased(Bindings.Kick))
            {
                PlayerControl.local.Kick(false);
            }

            // VR face buttons, mapped from bindings.json.
            // Primary (X/A): spell selection + alternate use + telekinesis repel, held.
            // Secondary (Y/B): UsePower.
            HandlePrimary(Side.Left, Bindings.WasPressed(Bindings.LeftPrimary), Bindings.WasReleased(Bindings.LeftPrimary));
            HandlePrimary(Side.Right, Bindings.WasPressed(Bindings.RightPrimary), Bindings.WasReleased(Bindings.RightPrimary));
            HandleSecondary(Bindings.WasPressed(Bindings.LeftSecondary), Bindings.WasReleased(Bindings.LeftSecondary));
            HandleSecondary(Bindings.WasPressed(Bindings.RightSecondary), Bindings.WasReleased(Bindings.RightSecondary));

            for (int i = 0; i < 2; i++)
            {
                Side side = (Side)i;
                PlayerHand playerHand = Player.local.GetHand(side);
                if (playerHand == null || playerHand.grip == null)
                {
                    continue;
                }

                float sign = side == Side.Right ? 1f : -1f;
                Vector3 target = head.position
                    + head.right * (sign * 0.22f + handOffset[i].x)
                    + head.up * (-0.18f + handOffset[i].y)
                    + head.forward * (0.5f + handDepth[i]);

                Vector3 fromHead = target - head.position;
                if (fromHead.magnitude > MaxHandDistance)
                {
                    target = head.position + fromHead.normalized * MaxHandDistance;
                }

                Quaternion rotation = Quaternion.LookRotation(head.forward, head.up)
                    * Quaternion.Euler(handPitch[i], handYaw[i], 0f);

                playerHand.grip.transform.SetPositionAndRotation(target, rotation);

                if (hasLast[i] && Time.deltaTime > 0f)
                {
                    velocity[i] = (target - lastGrip[i]) / Time.deltaTime;
                }
                lastGrip[i] = target;
                hasLast[i] = true;

                float trigger = Bindings.IsPressed(side == Side.Left ? Bindings.LeftTrigger : Bindings.RightTrigger) ? 1f : 0f;
                float grip = Bindings.IsPressed(side == Side.Left ? Bindings.LeftGrip : Bindings.RightGrip) ? 1f : 0f;

                PlayerControl.Hand hand = PlayerControl.GetHand(side);
                hand.thumbCurl = grip;
                hand.indexCurl = trigger;
                hand.indexCurlNoTrigger = grip;
                hand.middleCurl = grip;
                hand.ringCurl = grip;
                hand.littleCurl = grip;

                PlayerControl.local.Use(side, trigger);
                PlayerControl.local.Grip(side, grip);
                PlayerControl.local.Cast(side, trigger);
                PlayerControl.local.TelekinesisPull(side, trigger);

                if (trigger > 0.1f)
                {
                    PlayerControl.local.GrabPinch(side);
                }
                else
                {
                    PlayerControl.local.UngrabPinch(side);
                }
            }

            frames++;
            if (KeyboardSorceryOptions.DebugLogging && frames - lastLogFrame >= 120)
            {
                lastLogFrame = frames;
                KSLog.Info("[KeyboardSorcery] alive frame=" + frames
                    + " head=" + head.position
                    + " L=" + GripPosition(Side.Left)
                    + " R=" + GripPosition(Side.Right)
                    + " Lbtn=" + ButtonState(Side.Left)
                    + " Rbtn=" + ButtonState(Side.Right)
                    + " input=" + (PlayerControl.input != null ? PlayerControl.input.GetType().Name : "null"));
            }
        }

        private static string GripPosition(Side side)
        {
            PlayerHand hand = Player.local.GetHand(side);
            return hand != null && hand.grip != null
                ? hand.grip.transform.position.ToString()
                : "null";
        }

        private static string ButtonState(Side side)
        {
            PlayerControl.Hand hand = PlayerControl.GetHand(side);
            if (hand == null)
            {
                return "null";
            }
            return "u" + (hand.usePressed ? 1 : 0)
                + "g" + (hand.gripPressed ? 1 : 0)
                + "c" + (hand.castPressed ? 1 : 0)
                + "a" + (hand.alternateUsePressed ? 1 : 0)
                + "p" + (hand.pinchPressed ? 1 : 0);
        }

        private void ApplyCursor(bool menuOpen)
        {
            bool shouldHide = hideCursor && !menuOpen && !TimeManager.isPaused && Application.isFocused;
            CursorLockMode target = shouldHide ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != target)
            {
                Cursor.lockState = target;
            }
            if (Cursor.visible == shouldHide)
            {
                Cursor.visible = !shouldHide;
            }
        }

        private static void HandlePrimary(Side side, bool pressed, bool released)
        {
            if (pressed)
            {
                if (PlayerControl.chainButtonPressed)
                {
                    if (side == PlayerControl.local.locomotionController)
                    {
                        PlayerControl.local.Screenshot();
                    }
                    else
                    {
                        PlayerControl.local.ToogleExternalViewLock();
                    }
                    return;
                }

                PlayerControl.local.SpellSelection(side, true);
                PlayerControl.local.AlternateUse(side, 1f);
                PlayerControl.local.TelekinesisRepel(side, 1f);
            }
            if (released && !PlayerControl.chainButtonPressed)
            {
                PlayerControl.local.SpellSelection(side, false);
                PlayerControl.local.AlternateUse(side, 0f);
                PlayerControl.local.TelekinesisRepel(side, 0f);
            }
        }

        private static void HandleSecondary(bool pressed, bool released)
        {
            if (pressed)
            {
                if (PlayerControl.chainButtonPressed)
                {
                    PlayerControl.local.ToogleExternalView();
                }
                else
                {
                    PlayerControl.local.UsePower(true);
                }
            }
            if (released)
            {
                PlayerControl.local.UsePower(false);
            }
        }

        private static float NormalizeAngle(float angle)
        {
            angle %= 360f;
            if (angle > 180f)
            {
                angle -= 360f;
            }
            return angle;
        }
    }
}
