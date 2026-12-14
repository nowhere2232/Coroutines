using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorAbility : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _cooldownOverlay;
    [SerializeField] private TMP_Text _cooldownText;
    [SerializeField] private float _cooldown = 3f;
    [SerializeField] private Renderer _targetRenderer;
    [SerializeField] private Color _activeColor = Color.red;

    private Color _defaultColor;
    private bool _onCooldown;

    private void Start()
    {
        if (_targetRenderer != null)
            _defaultColor = _targetRenderer.material.color;
    }

    public void Use()
    {
        if (_onCooldown) return;
        if (_targetRenderer != null)
            _targetRenderer.material.color = _activeColor;
        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        _onCooldown = true;
        _button.interactable = false;

        float remaining = _cooldown;
        while (remaining > 0f)
        {
            remaining -= Time.deltaTime;
            _cooldownText.text = Mathf.CeilToInt(remaining).ToString();
            _cooldownOverlay.fillAmount = remaining / _cooldown;
            yield return null;
        }

        _cooldownText.text = "";
        _cooldownOverlay.fillAmount = 0f;
        _button.interactable = true;
        _onCooldown = false;

        if (_targetRenderer != null)
            _targetRenderer.material.color = _defaultColor;
    }
}
