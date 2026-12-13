/*ReadMe:

13/12/2026: Aim: move the cargo towards the NPC instead of backwards(before version)

            Before version: the cargo's moving based on the World transform information, which is hard
                            to understand the corresponding transform info to the new wanted position
                            e.g. public float targetZ = 8f; where is 8f ??? Whatif I want a little bit 
                            backwards? 7f or 7.5f? (who knows?)

            Update: the cargo now moving based on the "waypoint..." empty object position in game scene, so
                    if in the future, you want to change the finish point of the moving cargo, just move the
                    empty object "waypoint..." to where you want, then the moving routine will be changed automatically
            
            Added: 2 empty objects "waypoint1" and "waypoint2" in the world ;

*/
using UnityEngine;

public class CargoHandling : MonoBehaviour
{
    public JoyStick JoyStick;
    public GameObject Cargo;
    public GameTutorialLoading gameTutorialLoading;
    public float moveSpeed = 1.5f;

    [Header("FirstStage (Stage 7)")]
    public Transform waypoint1;       // The finish point of moving in the first stage of the cargo
    public JoyStick.JoystickDir stage7Dir = JoyStick.JoystickDir.Right; // the joystick dragged direction to move the cargo

    [Header("SecondStage (Stage 8)")]
    public Transform waypoint2;       // The finish point of moving in the second stage of the cargo
    public JoyStick.JoystickDir stage8Dir = JoyStick.JoystickDir.Forward;


    public bool stage1Done = false;   // the first stage of moving finished
    public bool stage2Done = false;   // the second stage of moving finished

    public AudioSource moveAudioSource;

    private void Update()
    {
        if (Cargo == null || JoyStick == null || gameTutorialLoading == null) return;

        bool isMoving = false;
        int stage = gameTutorialLoading.gameStage;

        if (stage == 7 && !stage1Done && waypoint1 != null &&
            JoyStick.currentDir == stage7Dir)
        {
            isMoving = MoveTowardsTarget(waypoint1.position, ref stage1Done);
        }
        else if (stage == 8 && !stage2Done && waypoint2 != null &&
                 JoyStick.currentDir == stage8Dir)
        {
            isMoving = MoveTowardsTarget(waypoint2.position, ref stage2Done);
        }

        // Audio
        if (moveAudioSource != null)
        {
            if (isMoving && !moveAudioSource.isPlaying) moveAudioSource.Play();
            else if (!isMoving && moveAudioSource.isPlaying) moveAudioSource.Stop();
        }
    }

    // return true = still moving;finish moving set reachedFlag and return false
    private bool MoveTowardsTarget(Vector3 target, ref bool reachedFlag)
    {
        Vector3 pos = Cargo.transform.position; // I set the waypoint height = cargo's height
        target.y = pos.y; // so only move horizontally

        //MoveTowards(start point,finish point,move distance)
        Vector3 newPos = Vector3.MoveTowards(pos, target, moveSpeed * Time.deltaTime);
        Cargo.transform.position = newPos;

        if ((newPos - target).sqrMagnitude < 0.0001f)
        {
            Cargo.transform.position = target;
            reachedFlag = true;
            return false;
        }
        return true;
    }
}