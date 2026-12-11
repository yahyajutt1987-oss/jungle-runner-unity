using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    private const float FeetToCenterY = 0.24f;

    [SerializeField] private Sprite logSprite;
    [SerializeField] private Sprite thornsSprite;
    [SerializeField] private Sprite coinSprite;
    [SerializeField] private Sprite bottleSprite;

    private Chaser chaser;
    private PlayerController pipController;
    private List<GameObject> itemObjects = new List<GameObject>();
    private List<Item> items = new List<Item>();
    private List<bool> used = new List<bool>();

    private void Start()
    {
        GameObject pip = GameObject.Find("Pip");
        pipController = pip != null ? pip.GetComponent<PlayerController>() : null;
        chaser = FindAnyObjectByType<Chaser>();

        items = LevelLayout.Build();
        itemObjects = new List<GameObject>(items.Count);
        used = new List<bool>(items.Count);

        for (int n = 0; n < items.Count; n++)
        {
            var item = items[n];
            GameObject go = new GameObject(item.Kind.ToString());
            go.transform.SetParent(transform);
            go.transform.position = new Vector3(item.X, 0f, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ItemSprite(item.Kind);
            sr.color = Color.white;
            float scale = ItemArtHeight(item.Kind) / sr.sprite.bounds.size.y;
            go.transform.localScale = new Vector3(scale, scale, 1f);

            itemObjects.Add(go);
            used.Add(false);
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || pipController == null) return;

        float pipX = pipController.transform.position.x;
        float pipFeetY = pipController.transform.position.y - FeetToCenterY;

        for (int n = 0; n < items.Count; n++)
        {
            if (used[n]) continue;
            if (!itemObjects[n].activeSelf) continue;

            var item = items[n];
            float w = ItemWidth(item.Kind);
            float h = ItemHeight(item.Kind);

            if (!LevelLayout.Hits(pipX, pipFeetY, item.X, w, h)) continue;

            used[n] = true;

            switch (item.Kind)
            {
                case ItemKind.Log:
                    if (chaser != null) chaser.Hit();
                    pipController.State.AddStamina(-Tuning.LogStaminaCost);
                    if (pipController.State.Stamina < 0f)
                        pipController.State.Stamina = 0f;
                    break;
                case ItemKind.Thorns:
                    if (chaser != null) chaser.Fall();
                    break;
                case ItemKind.Coin:
                    pipController.State.AddCoin();
                    itemObjects[n].SetActive(false);
                    break;
                case ItemKind.Bottle:
                    pipController.State.AddStamina(Tuning.BottleStamina);
                    itemObjects[n].SetActive(false);
                    break;
            }
        }
    }

    public void Restart()
    {
        for (int n = 0; n < itemObjects.Count; n++)
        {
            if (itemObjects[n] != null)
                itemObjects[n].SetActive(true);
            used[n] = false;
        }
    }

    private static float ItemWidth(ItemKind kind)
    {
        switch (kind)
        {
            case ItemKind.Log: return Tuning.LogWidth;
            case ItemKind.Thorns: return Tuning.ThornWidth;
            default: return Tuning.PickupSize;
        }
    }

    private static float ItemHeight(ItemKind kind)
    {
        switch (kind)
        {
            case ItemKind.Log: return Tuning.LogHeight;
            case ItemKind.Thorns: return Tuning.ThornHeight;
            default: return Tuning.PickupSize;
        }
    }

    private Sprite ItemSprite(ItemKind kind)
    {
        switch (kind)
        {
            case ItemKind.Log: return logSprite;
            case ItemKind.Thorns: return thornsSprite;
            case ItemKind.Coin: return coinSprite;
            default: return bottleSprite;
        }
    }

    private float ItemArtHeight(ItemKind kind)
    {
        switch (kind)
        {
            case ItemKind.Log: return Tuning.LogArtHeight;
            case ItemKind.Thorns: return Tuning.ThornArtHeight;
            case ItemKind.Coin: return Tuning.CoinArtHeight;
            default: return Tuning.BottleArtHeight;
        }
    }
}
