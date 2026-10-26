using GameNetcodeStuff;
using UnityEngine;

public class SolvableCubeRotator : MonoBehaviour
{
    private PlayerControllerB? player;
    private PhysicsProp prop;

    void Awake()
    {
        prop = GetComponent<PhysicsProp>();
    }

    void Update()
    {
        if (player != null && !prop.isHeld)
        {
            player.disableLookInput = false;
            player = null;
        }

        if (player == null && prop.isHeld)
        {
            player = prop.playerHeldBy;
            player.disableLookInput = true;
        }
    }

}
