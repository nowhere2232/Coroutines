using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoveAbility : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _cooldownOverlay;
    [SerializeField] private TMP_Text _cooldownText;
    [SerializeField] private float _cooldown = 8f;
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _moveOffset = new Vector3(2f, 0f, 0f);

    private Vector3 _defaultPosition;
    private bool _onCooldown;

    private void Start()
    {
        if (_target != null)
            _defaultPosition = _target.position;
    }

    public void Use()
    {
        if (_onCooldown) return;
        if (_target != null)
            _target.position = _defaultPosition + _moveOffset;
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
            _target.position = _defaultPosition;
    }
}
