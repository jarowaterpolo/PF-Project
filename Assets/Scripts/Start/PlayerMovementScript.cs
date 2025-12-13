using TMPro;
using UnityEngine;

public class PlayerMovementScript : MonoBehaviour 
{
    //Camera
    public TMP_Text CameraControls;

    public static EnumRegistry.CameraMovementType currentCameraMovement = EnumRegistry.CameraMovementType.Immediate;

    //Movement
    public TMP_Text PlayerMovementControls;

    public static EnumRegistry.PlayerMovementType currentPlayerMovement = EnumRegistry.PlayerMovementType.LinearVelocity;

    private void Start()
    {
        UpdateText();
    }
    public void CameraOptionSwitch()
    {
        switch (currentCameraMovement)
        {
            case EnumRegistry.CameraMovementType.Immediate:
                currentCameraMovement = EnumRegistry.CameraMovementType.Slow;
                break;
            case EnumRegistry.CameraMovementType.Slow:
                currentCameraMovement = EnumRegistry.CameraMovementType.Immediate;
                break;
        }
        UpdateText();
    }

    public void MovementOptionSwitch()
    {
        switch (currentPlayerMovement)
        {
            case EnumRegistry.PlayerMovementType.Force:
                currentPlayerMovement = EnumRegistry.PlayerMovementType.LinearVelocity;
                break;
            case EnumRegistry.PlayerMovementType.LinearVelocity:
                currentPlayerMovement = EnumRegistry.PlayerMovementType.Force;
                break;
        }
        UpdateText();
    }

    void UpdateText()
    {
        //Camera
        switch (currentCameraMovement)
        {
            case EnumRegistry.CameraMovementType.Immediate:
                CameraControls.text = "A = turn 90 degrees left\r\n" +
                                  "D = turn 90 degrees right";
                break;
            case EnumRegistry.CameraMovementType.Slow:
                CameraControls.text = "A = slowly turn left\r\n" +
                                  "D = slowly turn right";
                break;
        }

        //Movement
        switch (currentPlayerMovement)
        {
            case EnumRegistry.PlayerMovementType.Force:
                PlayerMovementControls.text = "W = Forward Force \r\n" +
                                              "S = Backward Force";

                break;
            case EnumRegistry.PlayerMovementType.LinearVelocity:
                PlayerMovementControls.text = "W = Forward Velocity \r\n" +
                                              "S = Backward Velocity";
                break;
        }
    }
}
