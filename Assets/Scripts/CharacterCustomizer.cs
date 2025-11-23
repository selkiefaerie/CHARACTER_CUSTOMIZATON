using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("Layer Images")]
    public Image baseLayer;
    public Image eyewearLayer;
    public Image headwearLayer;
    public Image clothesLayer;
    public Image accessoriesLayer;
    public Image backgroundLayer;

    [Header("Arrow Buttons")]
    public Button leftArrow;
    public Button rightArrow;

    [Header("Category Buttons")]
    public Button modelButton;
    public Button eyewearButton;
    public Button headwearButton;
    public Button clothesButton;
    public Button accessoriesButton;
    public Button backgroundButton;

    [Header("Sprite Lists")]
    public Sprite[] baseSprites;
    public Sprite[] eyewearSprites;
    public Sprite[] headwearSprites;
    public Sprite[] clothesSprites;
    public Sprite[] accessoriesSprites;
    public Sprite[] backgroundSprites;

    private int modelIndex = 0;
    private int eyewearIndex = 0;
    private int headwearIndex = 0;
    private int clothesIndex = 0;
    private int accessoriesIndex = 0;
    private int backgroundIndex = 0;

    private string currentCategory = "Model";

    void Awake()
    {
        leftArrow.onClick.AddListener(PreviousOption);
        rightArrow.onClick.AddListener(NextOption);

        modelButton.onClick.AddListener(() => SetCategory("Model"));
        eyewearButton.onClick.AddListener(() => SetCategory("Eyewear"));
        headwearButton.onClick.AddListener(() => SetCategory("Headwear"));
        clothesButton.onClick.AddListener(() => SetCategory("Clothes"));
        accessoriesButton.onClick.AddListener(() => SetCategory("Accessories"));

        backgroundButton.onClick.AddListener(() => SetCategory("Background"));
    }

    IEnumerator Start()
    {
        yield return null;
        InitializeAllLayers();
    }

    void InitializeAllLayers()
    {
        modelIndex = 0;
        eyewearIndex = 0;
        headwearIndex = 0;
        clothesIndex = 0;
        accessoriesIndex = 0;
        backgroundIndex = 0;

        if (baseSprites.Length > 0)
            baseLayer.sprite = baseSprites[modelIndex];

        if (clothesSprites.Length > 0)
            clothesLayer.sprite = clothesSprites[clothesIndex];
        else clothesLayer.sprite = null;

        if (headwearSprites.Length > 0)
            headwearLayer.sprite = headwearSprites[headwearIndex];
        else headwearLayer.sprite = null;

        if (eyewearSprites.Length > 0)
            eyewearLayer.sprite = eyewearSprites[eyewearIndex];
        else eyewearLayer.sprite = null;

        if (accessoriesSprites.Length > 0)
            accessoriesLayer.sprite = accessoriesSprites[accessoriesIndex];
        else accessoriesLayer.sprite = null;

        if (backgroundSprites.Length > 0)
            backgroundLayer.sprite = backgroundSprites[backgroundIndex];
        else backgroundLayer.sprite = null;

        currentCategory = "Model";
        Debug.Log("Character base layers initialized successfully.");
    }

    int GetCurrentIndex()
    {
        switch (currentCategory)
        {
            case "Model": return modelIndex;
            case "Eyewear": return eyewearIndex;
            case "Headwear": return headwearIndex;
            case "Clothes": return clothesIndex;
            case "Accessories": return accessoriesIndex;
            case "Background": return backgroundIndex;
            default: return modelIndex;
        }
    }

    void SetCurrentIndex(int newIndex)
    {
        switch (currentCategory)
        {
            case "Model": modelIndex = newIndex; break;
            case "Eyewear": eyewearIndex = newIndex; break;
            case "Headwear": headwearIndex = newIndex; break;
            case "Clothes": clothesIndex = newIndex; break;
            case "Accessories": accessoriesIndex = newIndex; break;
            case "Background": backgroundIndex = newIndex; break;
        }
    }

    void SetCategory(string category)
    {
        currentCategory = category;
        UpdateCharacter();
    }

    void NextOption()
    {
        Sprite[] list = GetCurrentList();
        if (list.Length == 0) return;

        int currentIndex = GetCurrentIndex();
        int newIndex = (currentIndex + 1) % list.Length;

        SetCurrentIndex(newIndex);
        UpdateCharacter();
    }

    void PreviousOption()
    {
        Sprite[] list = GetCurrentList();
        if (list.Length == 0) return;

        int currentIndex = GetCurrentIndex();
        int newIndex = (currentIndex - 1 + list.Length) % list.Length;

        SetCurrentIndex(newIndex);
        UpdateCharacter();
    }

    void UpdateCharacter()
    {
        int index = GetCurrentIndex();

        switch (currentCategory)
        {
            case "Model":
                if (baseSprites.Length > 0) baseLayer.sprite = baseSprites[index];
                break;

            case "Eyewear":
                eyewearLayer.sprite = eyewearSprites.Length > 0 ? eyewearSprites[index] : null;
                break;

            case "Headwear":
                headwearLayer.sprite = headwearSprites.Length > 0 ? headwearSprites[index] : null;
                break;

            case "Clothes":
                clothesLayer.sprite = clothesSprites.Length > 0 ? clothesSprites[index] : null;
                break;

            case "Accessories":
                accessoriesLayer.sprite = accessoriesSprites.Length > 0 ? accessoriesSprites[index] : null;
                break;

            case "Background":
                backgroundLayer.sprite = backgroundSprites.Length > 0 ? backgroundSprites[index] : null;
                break;
        }
    }

    Sprite[] GetCurrentList()
    {
        switch (currentCategory)
        {
            case "Model": return baseSprites;
            case "Eyewear": return eyewearSprites;
            case "Headwear": return headwearSprites;
            case "Clothes": return clothesSprites;
            case "Accessories": return accessoriesSprites;
            case "Background": return backgroundSprites;
            default: return baseSprites;
        }
    }
}