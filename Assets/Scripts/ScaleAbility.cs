using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScaleAbility : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _cooldownOverlay;
    [SerializeField] private TMP_Text _cooldownText;
    [SerializeField] private float _cooldown = 5f;
    [SerializeField] private Transform _target;
    [SerializeField] private float _scaleMultiplier = 2f;

    private Vector3 _defaultScale;
    private bool _onCooldown;

    private void Start()
    {
        if (_target != null)
            _defaultScale = _target.localScale;
    }

    public void Use()
    {
        if (_onCooldown) return;
        if (_target != null)
            _target.localScale = _defaultScale * _scaleMultiplier;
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

        if (_target != null)
            _target.localScale = _defaultScale;
    }
}
