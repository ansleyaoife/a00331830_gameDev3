using UnityEngine;

public class CropPlot : MonoBehaviour
{
    public enum PlotState { Empty, Growing, Ready }

    //growth states
    [SerializeField] private PlotState state = PlotState.Empty;
    [SerializeField] private float growthDuration = 30f;
    [SerializeField] private int harvestYield = 2;

    //visuals
    [SerializeField] private MeshRenderer soilRenderer;
    [SerializeField] private Transform plantVisual;
    [SerializeField] private Color dryColour = new Color(0.45f, 0.3f, 0.18f);
    [SerializeField] private Color wetColour = new Color(0.25f, 0.15f, 0.08f);

    private float growthProgress;
    private bool isWatered = false;

    void Start()
    {
        if (plantVisual != null)
        {
            plantVisual.gameObject.SetActive(state != PlotState.Empty);
        }

        UpdateSoilColour();
    }

    void Update()
    {
        if (WorldTime.Instance != null && WorldTime.Instance.IsPaused)
        {
            return;
        }

        if (state == PlotState.Growing && isWatered)
        {
            growthProgress += Time.deltaTime / Mathf.Max(0.01f, growthDuration);

            if (plantVisual != null)
            {
                float scale = Mathf.Lerp(0.1f, 1f, Mathf.Clamp01(growthProgress));

                plantVisual.localScale = Vector3.one * scale;
            }

            if (growthProgress >= 1f)
            {
                growthProgress = 1f;
                state = PlotState.Ready;
            }
        }
    }

    public void Interact()
    {
        switch (state)
        {
            case PlotState.Empty : Plant();
                break;
            case PlotState.Growing: if (!isWatered) { Water(); }
                break;
            case PlotState.Ready: Harvest();
                break;
        }
    }

    public string GetPrompt()
    {
        switch (state)
        {
            case PlotState.Empty: return "Click to plant";
            case PlotState.Growing: return isWatered ? "Growing..." : "Click to water";
            case PlotState.Ready: return "Click to harvest";
        }
        return "";
    }

    void Plant()
    {
        AudioManager.Instance?.PlayPlanting();

        state = PlotState.Growing;
        growthProgress = 0f;
        isWatered = false;

        if (plantVisual != null)
        {
            plantVisual.gameObject.SetActive(true);
            plantVisual.localScale = Vector3.one * 0.1f;
        }

        UpdateSoilColour();
    }

    void Water()
    {
        isWatered = true;
        UpdateSoilColour();
    }

    void Harvest()
    {
        AudioManager.Instance?.PlayHarvesting();

        if(PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.AddFood(harvestYield);
        }

        state = PlotState.Empty;
        growthProgress = 0f;

        if (plantVisual != null)
        {
            plantVisual.gameObject.SetActive(false);
        }

        UpdateSoilColour();
    }

    void UpdateSoilColour()
    {
        if (soilRenderer != null)
        {
            soilRenderer.material.color = isWatered ? wetColour : dryColour;
        }
    }
}
