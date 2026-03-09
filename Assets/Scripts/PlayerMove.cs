using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 150f;

    public FloatingJoystick joystick;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // キーボード
        float keyMove = Input.GetAxis("Vertical");
        float keyTurn = Input.GetAxis("Horizontal");

        // ジョイスティック
        float joyMove = 0;
        float joyTurn = 0;
        
        if (joystick != null) {
        	joyMove += joystick.Vertical;
        	joyTurn += joystick.Horizontal;
            Debug.Log(joystick.Horizontal);
            Debug.Log(joystick.Vertical);
        }

        // スマホ入力
        if(Application.isMobilePlatform)
        {
            keyMove += MobileInput.horizontal;
            keyTurn +=  MobileInput.vertical;
        }

        // 合成
        float move = keyMove + joyMove;
        float turn = keyTurn + joyTurn;

        // 回転
        transform.Rotate(0, turn * rotateSpeed * Time.deltaTime, 0);

        // 前進
        Vector3 forward = transform.forward * move;
        controller.Move(forward * moveSpeed * Time.deltaTime);

        Debug.Log(move);
        Debug.Log(turn);
    }
}
