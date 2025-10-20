using UnityEngine;
using System;

public class UI_GoodiePopupSpawner : MonoBehaviour
{
    [SerializeField] GameObject prefab_coinSprite;
    [SerializeField] GameObject prefab_herbSprite;
    [SerializeField] Transform popupSpawnPoint;
    [SerializeField] float floatSpeed = 1f;
    [SerializeField] float fadeDuration = 1f;

    PlayerHealthManager playerHealthManager;

    void Awake()
    {
        playerHealthManager = GetComponent<PlayerHealthManager>();   
    }

    void OnEnable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnCoinCollected += OnCoinCollected;

        if (playerHealthManager != null)
            playerHealthManager.OnHerbCollected += OnHerbCollected;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnCoinCollected -= OnCoinCollected;

        if (playerHealthManager != null)
            playerHealthManager.OnHerbCollected -= OnHerbCollected;
    }

    void OnCoinCollected()
    {
        SpawnGoodie(prefab_coinSprite);
    }

    void OnHerbCollected()
    {
        SpawnGoodie(prefab_herbSprite);
    }

    void SpawnGoodie(GameObject prefab)
    {
        if (popupSpawnPoint == null || prefab == null) return;

        GameObject popup = Instantiate(prefab, popupSpawnPoint.position, Quaternion.identity);
        popup.AddComponent<PopupFloatAndFade>().Init(floatSpeed, fadeDuration);
    }

    private class PopupFloatAndFade : MonoBehaviour
    {
        private float speed;
        private float duration;
        private float elapsedTime = 0f;
        private SpriteRenderer sr;
        private Color originalColor;

        public void Init(float floatSpeed, float fadeTime)
        {
            speed = floatSpeed;
            duration = fadeTime;
            sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                originalColor = sr.color;
        }

        void Update()
        {
            transform.position += Vector3.up * speed * Time.deltaTime;

            if (sr != null)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Lerp(originalColor.a, 0f, elapsedTime / duration);
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }

            if (elapsedTime >= duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
