using UnityEngine;
using UnityEngine.InputSystem;

public class TwoPlayerSetup : MonoBehaviour
{
    public PlayerInput mahesh;
    public PlayerInput pawan;

    void Start()
    {
        // Give the first player a gamepad if one is connected; otherwise use the keyboard.
        InputDevice device1 = Keyboard.current;
        if (Gamepad.all.Count > 0)
        {
            device1 = Gamepad.all[0];
        }

        // Give the second player the second gamepad, or the keyboard if there is one gamepad.
        InputDevice device2 = null;
        if (Gamepad.all.Count > 1)
        {
            device2 = Gamepad.all[1];
        }
        else if (Gamepad.all.Count == 1)
        {
            device2 = Keyboard.current;
        }

        // Unpair existing devices from both players first to avoid any device collisions
        if (mahesh != null && mahesh.user.valid)
        {
            mahesh.user.UnpairDevices();
        }
        if (pawan != null && pawan.user.valid)
        {
            pawan.user.UnpairDevices();
        }

        // Connect each player to their chosen device.
        if (mahesh != null && device1 != null)
        {
            AssignDevice(mahesh, device1);
        }

        if (pawan != null && device2 != null)
        {
            AssignDevice(pawan, device2);
        }
    }

    private void AssignDevice(PlayerInput player, InputDevice device)
    {
        // Choose the control scheme for this device and turn on input.
        if (device is Keyboard && Mouse.current != null)
        {
            player.SwitchCurrentControlScheme("KeyboardMouse", device, Mouse.current);
        }
        else
        {
            player.SwitchCurrentControlScheme(device);
        }
        player.ActivateInput();
    }
}