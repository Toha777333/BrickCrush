using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PanelMenu : MonoBehaviour
{
    public TMP_Text TestCoins;

    public float TimeEffectButton = .5f;
    public RectTransform RtButtonSkin;
    public RectTransform RtButtonUpgrade;

    public GameObject PanelDefault;
    public GameObject PanelSkin;
    public GameObject PanelUpgrade;

    private Coroutine _coroutineButtonSkin;
    private Coroutine _coroutineButtonUpgrade;

    private bool _isActiveButtonSkin;
    private bool _isActiveButtonUpgrade;

    private bool _isActiveEffectButtom;
    private Vector2 _sizeButtonSkin;
    private Vector2 _sizeButtonUpgrade;
    private float _sizeButtonSkinY;
    private float _sizeButtonUpgradeY;
    private float _sizeButtonSkinX;
    private float _sizeButtonUpgradeX;


    public void Init()
    {
        _sizeButtonSkin = RtButtonSkin.sizeDelta;
        _sizeButtonUpgrade = RtButtonUpgrade.sizeDelta;

        _sizeButtonSkinY = RtButtonSkin.sizeDelta.y;
        _sizeButtonSkinX = RtButtonSkin.sizeDelta.x;

        _sizeButtonUpgradeY = RtButtonUpgrade.sizeDelta.y;
        _sizeButtonUpgradeX = RtButtonUpgrade.sizeDelta.x;
    }

    private void FixedUpdate()
    {
        TestCoins.text = GameData.Balance.ToString();
    }

    public void Show()
    {
        SetActive(true);

        ClearPanel();
        ClearBotton();
        PanelDefault.SetActive(true);
    }

    public void Hide()
    {
        SetActive(false);
    }

    private void SetActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }

    public void OnClickTapToStart()
    {
        GameController.Controller.StartGame();
    }

    public void OnClickButtonSkin()
    {
        if (_isActiveEffectButtom)
            return;

        ClearPanel();

        if (_isActiveButtonSkin)
            PanelDefault.SetActive(true);
        else
            PanelSkin.SetActive(true);

        _isActiveEffectButtom = true;

        if (_coroutineButtonSkin != null)
            StopCoroutine(_coroutineButtonSkin);

        _coroutineButtonSkin = StartCoroutine(EffectButtonSkin());

        if (_isActiveButtonUpgrade)
        {
            if (_coroutineButtonUpgrade != null)
                StopCoroutine(_coroutineButtonUpgrade);

            _coroutineButtonUpgrade = StartCoroutine(EffectButtonUpgrade());
        }
    }

    public void OnClickButtonUpgrade()
    {
        if (_isActiveEffectButtom)
            return;

        ClearPanel();

        if (_isActiveButtonUpgrade)
            PanelDefault.SetActive(true);
        else
            PanelUpgrade.SetActive(true);

        _isActiveEffectButtom = true;

        if (_coroutineButtonUpgrade != null)
            StopCoroutine(_coroutineButtonUpgrade);

        _coroutineButtonUpgrade = StartCoroutine(EffectButtonUpgrade());

        if (_isActiveButtonSkin)
        {
            if (_coroutineButtonSkin != null)
                StopCoroutine(_coroutineButtonSkin);

            _coroutineButtonSkin = StartCoroutine(EffectButtonSkin());
        }
    }

    public void OnClickButtonClosePanel()
    {
        if (_isActiveEffectButtom)
            return;

        ClearPanel();
        PanelDefault.SetActive(true);

        if (_isActiveButtonSkin)
        {
            if (_coroutineButtonSkin != null)
                StopCoroutine(_coroutineButtonSkin);

            _coroutineButtonSkin = StartCoroutine(EffectButtonSkin());
        }
        if (_isActiveButtonUpgrade)
        {
            if (_coroutineButtonUpgrade != null)
                StopCoroutine(_coroutineButtonUpgrade);

            _coroutineButtonUpgrade = StartCoroutine(EffectButtonUpgrade());
        }
    }

    private IEnumerator EffectButtonSkin()
    {
        float startX, targetX;

        if (_isActiveButtonSkin)
        {
            startX = _sizeButtonSkinX * 2;
            targetX = _sizeButtonSkinX;
        }
        else
        {
            startX = _sizeButtonSkinX;
            targetX = _sizeButtonSkinX * 2;
        }
        _isActiveButtonSkin = !_isActiveButtonSkin;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            RtButtonSkin.sizeDelta = new Vector2(Mathf.Lerp(startX, targetX, t / TimeEffectButton), _sizeButtonSkinY);

            yield return null;
        }

        RtButtonSkin.sizeDelta.Set(targetX, _sizeButtonSkinY);
        _isActiveEffectButtom = false;
        _coroutineButtonSkin = null;
    }

    private IEnumerator EffectButtonUpgrade()
    {
        float startX, targetX;

        if (_isActiveButtonUpgrade)
        {
            startX = _sizeButtonUpgrade.x * 2;
            targetX = _sizeButtonUpgrade.x;
        }
        else
        {
            startX = _sizeButtonSkinX;
            targetX = _sizeButtonSkinX * 2;
        }
        _isActiveButtonUpgrade = !_isActiveButtonUpgrade;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            RtButtonUpgrade.sizeDelta = new Vector2(Mathf.Lerp(startX, targetX, t / TimeEffectButton), _sizeButtonUpgrade.y);

            yield return null;
        }

        RtButtonUpgrade.sizeDelta.Set(targetX, _sizeButtonUpgrade.y);
        _isActiveEffectButtom = false;
        _coroutineButtonUpgrade = null;
    }

    private void ClearPanel()
    {
        PanelDefault.SetActive(false);
        PanelSkin.SetActive(false);
        PanelUpgrade.SetActive(false);
    }

    private void ClearBotton()
    {
        _isActiveButtonSkin = false;
        _isActiveButtonUpgrade = false;
        _isActiveEffectButtom = false;
    }
}
