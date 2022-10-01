using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PanelMenu : MonoBehaviour
{
    public TMP_Text TextCoins;

    [Header("Боковые кнопки переключения панелей")]
    public float TimeEffectButton = .5f;
    //public RectTransform RtButtonSkin;
    //public RectTransform RtButtonUpgrade;
    public AspectRatioFitter RatioButtonSkin;
    public AspectRatioFitter RatioButtonUpgrade;

    [Header("Панели")]
    public GameObject PanelDefault;
    public GameObject PanelSkin;
    public GameObject PanelUpgrade;

    [Header("Кнопки прокачки основнйо панели")]
    public BuyButton BuyButtonSizeSaw;
    public BuyButton BuyButtonCountSaw;
    public BuyButton BuyButtonDMGSaw;

    private Coroutine _coroutineButtonSkin;
    private Coroutine _coroutineButtonUpgrade;

    private bool _isActiveButtonSkin;
    private bool _isActiveButtonUpgrade;

    private bool _isActiveEffectButtom;
    //private Vector2 _sizeButtonSkin;
    //private Vector2 _sizeButtonUpgrade;
    private float _defaultratioButtons;

    public void Init()
    {
        //_sizeButtonSkin = RtButtonSkin.sizeDelta;
        //_sizeButtonUpgrade = RtButtonUpgrade.sizeDelta;
        _defaultratioButtons = RatioButtonSkin.aspectRatio;
    }

    private void FixedUpdate()
    {
        TextCoins.text = GameData.Balance.ToString();
    }

    public void Show()
    {
        gameObject.SetActive(true);

        ClearPanel();
        ClearBotton();
        ShowDefaultPanel();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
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
            ShowDefaultPanel();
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
            ShowDefaultPanel();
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
        ShowDefaultPanel();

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
            targetX = _defaultratioButtons;
            startX = targetX + 1;
        }
        else
        {
            startX = _defaultratioButtons;
            targetX = startX + 1;
        }
        _isActiveButtonSkin = !_isActiveButtonSkin;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            SetSizeButton(RatioButtonSkin, Mathf.Lerp(startX, targetX, t / TimeEffectButton));

            yield return null;
        }

        SetSizeButton(RatioButtonSkin, targetX);

        _isActiveEffectButtom = false;
        _coroutineButtonSkin = null;
    }

    private IEnumerator EffectButtonUpgrade()
    {
        float startX, targetX;

        if (_isActiveButtonUpgrade)
        {
            targetX = _defaultratioButtons;
            startX = targetX + 1;
        }
        else
        {
            startX = _defaultratioButtons;
            targetX = startX + 1;
        }
        _isActiveButtonUpgrade = !_isActiveButtonUpgrade;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            SetSizeButton(RatioButtonUpgrade, Mathf.Lerp(startX, targetX, t / TimeEffectButton));

            yield return null;
        }

        SetSizeButton(RatioButtonUpgrade, targetX);

        _isActiveEffectButtom = false;
        _coroutineButtonUpgrade = null;
    }

    private void SetSizeButton(AspectRatioFitter target, float aspect)
    {
        target.aspectRatio = aspect;
    }

    private void ShowDefaultPanel()
    {
        PanelDefault.SetActive(true);
        BuyButtonSizeSaw.UpdateButtonState(GameData.IndexCountSaw, DataController.ListCountSaw, BuySizeSaw);
        //BuyButtonCountSaw;
        //BuyButtonDMGSaw;
    }

    private void ShowSkinPanel()
    {

    }

    private void ShowUpgradePanel()
    {

    }

    private void BuySizeSaw()
    {
        if (!GameData.ReduceCoins(DataController.ListCountSaw[GameData.IndexCountSaw + 1].Price))
            return;

        GameData.IncreaseIndexCountSaw();
        BuyButtonSizeSaw.UpdateButtonState(GameData.IndexCountSaw, DataController.ListCountSaw, BuySizeSaw);
    }

    private void BuyCountSaw()
    {

    }

    private void BuyDMGSaw()
    {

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

        SetSizeButton(RatioButtonSkin, _defaultratioButtons);
        SetSizeButton(RatioButtonUpgrade, _defaultratioButtons);
    }
}
