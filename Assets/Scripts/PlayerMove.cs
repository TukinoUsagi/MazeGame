using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public CharacterController controller;

    public float moveSpeed = 5f;
    public float turnSpeed = 180f;

    // FloatingJoystick (Inspectorでセット)
    public FloatingJoystick joystick;

    float move;
    float turn;

    void Update()
    {
        // ===== キーボード入力 =====
        float keyMove = 0f;
        float keyTurn = 0f;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            keyMove = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            keyMove = -1f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            keyTurn = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            keyTurn = 1f;

        // ===== ジョイスティック入力 =====
        float joyMove = 0f;
        float joyTurn = 0f;

        if (joystick != null)
        {
            joyMove = joystick.Vertical;
            joyTurn = joystick.Horizontal;
        }

        // ===== 入力合成 =====
        move = keyMove + joyMove;
        turn = keyTurn + joyTurn;

        move = Mathf.Clamp(move, -1f, 1f);
        turn = Mathf.Clamp(turn, -1f, 1f);

        // ===== 移動 =====
        Vector3 moveDir = transform.forward * move * moveSpeed;

        controller.Move(moveDir * Time.deltaTime);

        // ===== 回転 =====
        transform.Rotate(0, turn * turnSpeed * Time.deltaTime, 0);

        // ===== Debug =====
        Debug.Log($"move:{move} turn:{turn}");
    }
}