using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PanelMenu : MonoBehaviour
{
    public TMP_Text TextCoins;

    [Header("Боковые кнопки переключения панелей")]
    public float TimeEffectButton = .5f;
    public RectTransform RtButtonSkin;
    public RectTransform RtButtonUpgrade;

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
    private Vector2 _sizeButtonSkin;
    private Vector2 _sizeButtonUpgrade;

    public void Init()
    {
        _sizeButtonSkin = RtButtonSkin.sizeDelta;
        _sizeButtonUpgrade = RtButtonUpgrade.sizeDelta;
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
        ShowDefaultPanel();// PanelDefault.SetActive(true);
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
            ShowDefaultPanel();// PanelDefault.SetActive(true);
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
            ShowDefaultPanel();//PanelDefault.SetActive(true);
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
        ShowDefaultPanel();//PanelDefault.SetActive(true);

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
            startX = _sizeButtonSkin.x * 2;
            targetX = _sizeButtonSkin.x;
        }
        else
        {
            startX = _sizeButtonSkin.x;
            targetX = _sizeButtonSkin.x * 2;
        }
        _isActiveButtonSkin = !_isActiveButtonSkin;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            SetSizeRectTransform(RtButtonSkin, Mathf.Lerp(startX, targetX, t / TimeEffectButton), _sizeButtonUpgrade.y);

            yield return null;
        }

        SetSizeRectTransform(RtButtonSkin, targetX, _sizeButtonUpgrade.y);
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
            startX = _sizeButtonUpgrade.x;
            targetX = _sizeButtonUpgrade.x * 2;
        }
        _isActiveButtonUpgrade = !_isActiveButtonUpgrade;

        float t = 0;

        while (t < TimeEffectButton)
        {
            t += Time.deltaTime;
            SetSizeRectTransform(RtButtonUpgrade, Mathf.Lerp(startX, targetX, t / TimeEffectButton), _sizeButtonUpgrade.y);

            yield return null;
        }

        SetSizeRectTransform(RtButtonUpgrade, targetX, _sizeButtonUpgrade.y);
        _isActiveEffectButtom = false;
        _coroutineButtonUpgrade = null;
    }

    private void SetSizeRectTransform(RectTransform target, float x, float y)
    {
        target.sizeDelta = new Vector2(x, y);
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

        SetSizeRectTransform(RtButtonSkin, _sizeButtonSkin.x, _sizeButtonSkin.y);
        SetSizeRectTransform(RtButtonUpgrade, _sizeButtonUpgrade.x, _sizeButtonUpgrade.y);
    }
}
