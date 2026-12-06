using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class PlayerInteractor : MonoBehaviour
{
    //interaction
    [SerializeField] private float interactRange = 5f;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] private Camera playerCamera;

    // interaction ui
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TMP_Text promptText;

    private GameObject hovered;

    void Update()
    {

        if (ChillaUI.Instance != null && ChillaUI.Instance.panel.activeSelf)
        {
            hovered = null;
            interactionPanel.SetActive(false);
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            hovered = null;
            interactionPanel.SetActive(false);
            return;
        }

        hovered = null;

        if (playerCamera != null)
        {
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayers))
                hovered = hit.collider.gameObject;
        }

        //click to inspect
        if (hovered != null && Input.GetMouseButtonDown(0))
        {
            Interact(hovered);
        }

        //escape to close menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ChillaUI.Instance?.Close();
        }

        UpdatePrompt();
    }

    void Interact(GameObject obj)
    {
        //is it Food?
        FoodPickup food = obj.GetComponentInParent<FoodPickup>();

        if (food != null)
        {
            food.Pickup();
            return;
        }

        //is it a crop plot?
        CropPlot plot = obj.GetComponentInParent<CropPlot>();

        if (plot != null)
        {
            plot.Interact();
            return;
        }

        //is it a Chilla?
        ChillaStats chilla = obj.GetComponentInParent<ChillaStats>();

        if (chilla != null)
        {
            ChillaUI.Instance.Open(chilla);
            return;
        }

        // is it the bedroom?
        Door door = obj.GetComponentInParent<Door>();

        if (door != null) 
        {
            door.Interact();
            return;
        }

        // tidewater chilla puzzle
        StreamObstacle obstacle = obj.GetComponentInParent<StreamObstacle>();
        if (obstacle != null)
        {
            obstacle.Interact();
            return;
        }

        // mossback chilla puzzle
        ValvePickup valve = obj.GetComponentInParent<ValvePickup>();
        if (valve != null)
        {
            valve.Interact();
            return;
        }
        MossbackPuzzle mister = obj.GetComponentInParent<MossbackPuzzle>();
        if (mister != null)
        {
            mister.Interact();
            return;
        }
    }

    void UpdatePrompt()
    {
        if (hovered == null || !hovered.activeInHierarchy || Time.timeScale == 0f || (ChillaUI.Instance != null && ChillaUI.Instance.panel.activeSelf))
        {
            interactionPanel.SetActive(false);
            return;
        }

        string prompt = null;

        FoodPickup food = hovered.GetComponentInParent<FoodPickup>();
        if (food != null)
        {
            prompt = "Click to pick up food";
        }

        CropPlot plot = hovered.GetComponentInParent<CropPlot>();
        if (plot != null)
        {
            prompt = plot.GetPrompt();
        }

        ChillaStats chilla = hovered.GetComponentInParent<ChillaStats>();
        if (chilla != null)
        {
            prompt = "Click to check on Chilla";
        }

        Door door = hovered.GetComponentInParent<Door>();
        if (door != null)
        {
            prompt = door.GetPrompt();
        }

        StreamObstacle obstacle =
            hovered.GetComponentInParent<StreamObstacle>();

        if (obstacle != null)
        {
            prompt = obstacle.GetPrompt();
        }

        ValvePickup valve = hovered.GetComponentInParent<ValvePickup>();
        if (valve != null)
        {
            prompt = valve.GetPrompt();
        }

        MossbackPuzzle mister =
            hovered.GetComponentInParent<MossbackPuzzle>();

        if (mister != null)
        {
            prompt = mister.GetPrompt();
        }

        // display prompt only when needed
        interactionPanel.SetActive(!string.IsNullOrEmpty(prompt));

        if (!string.IsNullOrEmpty(prompt))
        {
            promptText.text = prompt;
        }
    }

    void OnDisable()
    {
        hovered = null;

        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
    }
}