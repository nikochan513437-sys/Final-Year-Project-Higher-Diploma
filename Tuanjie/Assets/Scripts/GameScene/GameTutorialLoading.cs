using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.SceneManagement;

public class GameTutorialLoading : MonoBehaviour
{
    bool modeCorrect=false;
    bool stageFinish=false;
    bool doOnce = false;
    public int gameStage = 0;
    public ContourData contour;
    public Text hintText;
    public WorldCanvasObjectControl worldCanvasControl;
    public GameObject Player;
    public GameObject PlayerMovement;
    public TiggerDetect DetactLine;
    public ButtonCheck ButtonCheck;
    public AnimationToggle AnimationToggle;
    public CargoHandling cargoHandling;
    public PMCNumberConfirm pmcConfirm;


    void Start()
    {
        contour = FindAnyObjectByType<ContourData>();
        Debug.Log("aaa");
        //
        if (contour != null)
        {
            contour.setContourData("A1", "PMC18267R9", "HKG/C", "T/735");
            contour.updateData();
        }
        stageFinish = false;
        //
        if (GameManager.GameMode== "Tutorial" && GameManager.GameLevel == "Loading")
        {
            modeCorrect = true;
            //contour = FindAnyObjectByType<ContourData>();
            //contour.setContourData("A1", "PMC18267R9", "HKG/C", "T/735");
        }
    }



    void Update()
    { 
        if (gameStage == 0 && modeCorrect && MoveAnim.animDone) {
            stageFinish = true;
        }
        if (gameStage == 1 && modeCorrect)
        {
            Stage1();
        }
        if (gameStage == 2 && modeCorrect) {
            Stage2();
        }
        if (gameStage == 3 && modeCorrect)
        {
            Stage3();
        }
        if (gameStage == 4 && modeCorrect)
        {
            Stage4();
        }
        if (gameStage == 5 && modeCorrect)
        {
            Stage5();
        }
        if (gameStage == 6 && modeCorrect)
        {
            Stage6();
        }
        if (gameStage == 7 && modeCorrect)
        {
            Stage7();
        }
        if (gameStage == 8 && modeCorrect)
        {
            Stage8();
        }

        CheckStageFinish();
    }
    public void CheckStageFinish()
    {
        if (stageFinish)
        {
            stageFinish = false;
            gameStage++;
            doOnce = false;
        }
    }

    public void ChangeHintText(string txt)
    {
        hintText.text = txt;
    }
    public void Stage1()
    {
        if (!doOnce)
        {
            PlayerMovement.SetActive(true);
            ChangeHintText("Check the PMC number at the lower-left of the contour");
            worldCanvasControl.ControlWorldObj("On", 1);
            pmcConfirm.StartCheck();
            doOnce = true;
            
        }
        if (pmcConfirm.confirmed)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 1);
        }
    }

    public void Stage2()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the SYSTEM POWER button to turn on the operating system");
            worldCanvasControl.ControlWorldObj("On", 2);
            doOnce = true;
        }
        if (ButtonCheck.systemPowerButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 2);
        }
    }

    public void Stage3()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the ZONE SELECT button to next step");
            worldCanvasControl.ControlWorldObj("On", 3);
            doOnce = true;
        }
        if (ButtonCheck.zoneSelectButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 3);
        }
    }

    public void Stage4()
    {
        if (!doOnce)
        {
            ChangeHintText("Now is loading session, so press the LOAD button the select loading mode");
            worldCanvasControl.ControlWorldObj("On", 4);
            doOnce = true;
        }
        if (ButtonCheck.load_upButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 4);
        }
    }

    public void Stage5()
    {
        if (!doOnce)
        {
            ChangeHintText("Press the LOAD button to select loading mode");
            worldCanvasControl.ControlWorldObj("On", 5);
            doOnce = true;
        }
        if (ButtonCheck.load_downButton)
        {
            stageFinish = true;
            worldCanvasControl.ControlWorldObj("Off", 5);
        }
    }

    public void Stage6()
    {

        InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        if (!doOnce)
        {
            ChangeHintText("Now look at your partner to get the confirmation");
            doOnce = true;
            AnimationToggle.AnimationPlayLoop(true);
        }
        if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
        {
            Vector3 ang = rotation.eulerAngles;
            float yaw = ang.y;
            float pitch = ang.x;
            if (pitch > -20 && pitch < 20 && yaw > 70 && yaw < 160)
            {
                stageFinish = true;
            }
        }
    }

    public void Stage7()
    {
        if (!doOnce)
        {
            ChangeHintText("Now drag the joystick to IN");
            doOnce = true;
        }
        if (cargoHandling.stage1Done) {
            stageFinish = true;
            ChangeHintText("test1");
        }
    }
    public void Stage8()
    {
        if (!doOnce)
        {
            ChangeHintText("Now drag the joystick to FWD");
            doOnce = true;
        }
        if (cargoHandling.stage2Done)
        {
            stageFinish = true;
            ChangeHintText("Congratulation! You complted this tutorial");
            StartCoroutine(ReturnToMainMenu(3f));
        }
    }

    private IEnumerator ReturnToMainMenu(float delay) { 
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Start Scene");
    }
}
