using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PanelMenu : MonoBehaviour
{
    public TMP_Text TextCoins;
    public GameObject GoButtonOnSound;
    public GameObject GoButtonOffSound;

    [Header("Боковые кнопки переключения панелей")]
    public float TimeEffectButton = .5f;
    public AspectRatioFitter RatioButtonSkin;
    public AspectRatioFitter RatioButtonUpgrade;

    [Header("Панели")]
    public ShopDefault ShopDefault;
    public ShopUpgrade ShopUpgrade;
    public ShopSkin ShopSkin;
    //public GameObject PanelUpgrade;

    private Coroutine _coroutineButtonSkin;
    private Coroutine _coroutineButtonUpgrade;

    private bool _isActiveButtonSkin;
    private bool _isActiveButtonUpgrade;

    private bool _isActiveEffectButtom;
    private float _defaultratioButtons;

    private float _balance = 0;

    public void Init()
    {
        _defaultratioButtons = RatioButtonSkin.aspectRatio;
        _balance = -1;
    }

    private void FixedUpdate()
    {
        if (_balance == GameData.Balance)
            return;

        UpdateTextBalance();
        //_balance = GameData.Balance;
        //TextCoins.text = Mathf.Floor(_balance).ToString();
    }

    private void UpdateTextBalance()
    {
        _balance = GameData.Balance;
        TextCoins.text = Mathf.Floor(_balance).ToString();
    }

    public void Show()
    {
        gameObject.SetActive(true);

        ClearPanel();
        ClearBotton();

        GoButtonOnSound.SetActive(GameData.IsSoundEnabled);
        GoButtonOffSound.SetActive(!GameData.IsSoundEnabled);

        ShopDefault.Show();
        UpdateTextBalance();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnSound()
    {
        GoButtonOffSound.SetActive(true);
        GoButtonOnSound.SetActive(false);

        GameController.Controller.OffSound();
    }

    public void OffSound()
    {
        GoButtonOnSound.SetActive(true);
        GoButtonOffSound.SetActive(false);

        GameController.Controller.OnSound();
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
            ShopDefault.Show();
        else
            ShopSkin.Show();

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
            ShopDefault.Show();
        else
            ShopUpgrade.Show();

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
        ShopDefault.Show();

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

    private void ClearPanel()
    {
        ShopDefault.Hide();
        ShopSkin.Hide();
        ShopUpgrade.Hide();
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
