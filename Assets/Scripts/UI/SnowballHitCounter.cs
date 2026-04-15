using PurrNet;
using TMPro;
using UnityEngine;

public class SnowballHitCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text _countText;

    public int Count
    {
        get => _count;
        set
        {
            if (_count == value) return;
            _count = value;

            if (_countText != null) _countText.text = _count.ToString();
        }
    }

    private int _count;

    private void Start()
    {
        // hide on the server
        if (NetworkManager.main.isServer)
        {
            gameObject.SetActive(false);
            return;
        }

        if (EventManager.Instance == null) return;

        EventManager.PlayerEvents.SnowballHit += HandleSnowballHit;
    }

    private void OnDestroy()
    {
        if (EventManager.Instance == null) return;

        EventManager.PlayerEvents.SnowballHit -= HandleSnowballHit;
    }

    private void HandleSnowballHit()
    {
        Count++;
    }
}
