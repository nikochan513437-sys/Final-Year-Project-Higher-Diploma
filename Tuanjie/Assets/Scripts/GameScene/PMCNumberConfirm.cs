/* ReadMe:
   
    14/12/2026: this script Created

                Aims: to let the player can confirm the PMC number even standing inside

                Before Version: player had to step out to check PMC number

                How this script done: In Stage1: Watching the PMC number for a second ->
                                      Ask the player to confirm whether the PMC number is 
                                      correct -> press A to continue, press B no return
                                      
*/
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PMCNumberConfirm : MonoBehaviour
{
    public GameTutorialLoading gameTutorialLoading;

    [Header("Look at PMC label")]
    public Transform pmcLabel;          // PMC Number which is ContourCanvas object in game scene
    public float lookAngle = 12f;       // Determine the sight of vision in what range of angels count "Watching"
    public float lookTime = 1f;         // How long you have to watch
    public float maxDistance = 20f;     // if the player stands too far away then not count

    [Header("UI")]
    public Text promptText;             // the press button hint

    [Header("Text")]
    public string askText = "Are you sure this is the right PMC number?";
    public string promptMsg = "Press A to confirm, Press B to not confirm";

    [Header("Debug")]
    public bool isLooking;
    public bool isAsking;
    public bool confirmed;

    private bool isChecking;
    private float lookTimer;
    private InputAction confirmAction;
    private InputAction cancelAction;

    private void OnEnable()
    {
        confirmAction = new InputAction("Confirm", InputActionType.Button);
        confirmAction.AddBinding("<XRController>{RightHand}/primaryButton");   // XR button A
        confirmAction.AddBinding("<Keyboard>/enter");                          // For testing
        confirmAction.Enable();

        cancelAction = new InputAction("Cancel", InputActionType.Button);
        cancelAction.AddBinding("<XRController>{RightHand}/secondaryButton");  // XR button B
        cancelAction.AddBinding("<Keyboard>/backspace");                       // For testing
        cancelAction.Enable();
    }

    private void OnDisable()
    {
        confirmAction.Disable(); confirmAction.Dispose();
        cancelAction.Disable(); cancelAction.Dispose();
    }

    private void Start()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    // call from GameTutorialLoading.Stage1()
    public void StartCheck()
    {
        isChecking = true;
        isAsking = false;
        confirmed = false;
        lookTimer = 0f;
    }

    private void Update()
    {
        if (!isChecking || confirmed || pmcLabel == null) return;

        if (!isAsking)
        {
            // check whether the player is watching the label
            Transform cam = Camera.main.transform;
            Vector3 toLabel = pmcLabel.position - cam.position;
            isLooking = toLabel.magnitude <= maxDistance &&
                        Vector3.Angle(cam.forward, toLabel) <= lookAngle;

            lookTimer = isLooking ? lookTimer + Time.deltaTime : 0f;

            if (lookTimer >= lookTime)
            {
                isAsking = true;
                gameTutorialLoading.ChangeHintText(askText);
                if (promptText != null)
                {
                    promptText.text = promptMsg;
                    promptText.gameObject.SetActive(true);
                }
            }
        }
        else
        {
            if (confirmAction.WasPressedThisFrame())
            {
                confirmed = true;
                isChecking = false;
                if (promptText != null) promptText.gameObject.SetActive(false);
            }
            else if (cancelAction.WasPressedThisFrame())
            {
                // As it is tutorial level so it will not return anything if press button B
                Debug.Log("PMC not confirmed");
            }
        }
    }
}
