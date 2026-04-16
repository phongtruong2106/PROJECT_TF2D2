using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Enemy_HealthBar : NewMonoBehaviour
{
    [SerializeField] private RectTransform _topBar;
    [SerializeField] private RectTransform _bottomBar;
    [SerializeField] private float _animationSpeed = 10f;

    private float _maxBarWidth;
    private int MaxValue;
    private int value;

    private Coroutine _adjustWidthCoroutine;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(DelayInit()); // 🔥 fix timing
    }

    private IEnumerator DelayInit()
    {
        yield return null; // đợi layout

        _maxBarWidth = _topBar.rect.width;

        // fallback nếu vẫn = 0
        if (_maxBarWidth <= 0f)
            _maxBarWidth = _topBar.sizeDelta.x;

        // đảm bảo hiển thị full ngay từ đầu
        _topBar.SetWidth(_maxBarWidth);
        _bottomBar.SetWidth(_maxBarWidth);
    }

    public void Init(int maxValue)
    {
        MaxValue = Mathf.Max(1, maxValue); // tránh chia 0
        value = MaxValue;

        // nếu Start chưa chạy xong thì vẫn set được
        float width = _maxBarWidth > 0 ? _maxBarWidth : _topBar.sizeDelta.x;

        _topBar.SetWidth(width);
        _bottomBar.SetWidth(width);
    }

    public void Change(int amount)
    {
        value = Mathf.Clamp(value + amount, 0, MaxValue);

        if (_adjustWidthCoroutine != null)
            StopCoroutine(_adjustWidthCoroutine);

        _adjustWidthCoroutine = StartCoroutine(AdjustBarWidth(amount));
    }

    private IEnumerator AdjustBarWidth(int amount)
    {
        float targetWidth = _maxBarWidth * value / MaxValue;

        // 🔥 giữ nguyên logic cũ của ông
        RectTransform instantBar = amount < 0 ? _topBar : _bottomBar;
        RectTransform smoothBar  = amount < 0 ? _bottomBar : _topBar;

        instantBar.SetWidth(targetWidth);

        while (Mathf.Abs(smoothBar.rect.width - targetWidth) > 0.5f)
        {
            float newWidth = Mathf.Lerp(
                smoothBar.rect.width,
                targetWidth,
                Time.deltaTime * _animationSpeed
            );

            smoothBar.SetWidth(newWidth);
            yield return null;
        }

        smoothBar.SetWidth(targetWidth);
    }
}