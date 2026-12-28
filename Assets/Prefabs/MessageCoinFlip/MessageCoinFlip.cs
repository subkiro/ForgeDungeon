using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using DamageNumbersPro;
public class MessageCoinFlip : PopUp
{
    public UIReference ReferenceData;
    [SerializeField] List<Stats> m_Rewards;

    [SerializeField] Button m_CloseButton;
    [SerializeField] CanvasGroup m_ContentGroup;
    [SerializeField] CanvasGroup m_CenterGroup;
    [SerializeField] TMP_Text m_ResultText;
    private CoinFlipper m_coinFlipper;
    [SerializeField] Button m_FlipButton;

    private int m_streak = 0;
    private bool m_flipIsAnimating = false;
    public void SetData()
    {
         StatManager.Instance.Show(true,instant: true,front: true);



        ShowAnimation();
      
        m_CloseButton.onClick.AddListener(() => _ = OnClose());
        m_coinFlipper = this.GetComponentInChildren<CoinFlipper>();
        m_coinFlipper.Initialize();
        m_FlipButton.onClick.AddListener(OnTapPressed);
        LoadData();

      
    }

    private void LoadData()
    {
        ReferenceData.DailyCoin.sprite = m_coinFlipper.ActiveFlipData.CoinUI;
        var renderer = ReferenceData.CoinEffectParticle.GetComponent<ParticleSystemRenderer>();
        renderer.material.mainTexture = m_coinFlipper.ActiveFlipData.Sheet;
    }
    private void OnFlipFinished(CoinFlipper.FlipState state)
    {
        bool win = state == CoinFlipper.FlipState.AA
                        || state == CoinFlipper.FlipState.BA;

        
        m_streak = win?++m_streak:0;
        
        string streak = m_streak>1?$"<color=orange>\nstreak x{m_streak}":"";
        string message = win? "win"+streak:"missed"; 
        ShowMessage(message,1);
        if(win) {
            GiveRewards(m_streak);
            ReferenceData.CoinEffectParticle.Emit(m_streak);
            var number= ReferenceData.numberPrefab_1.SpawnGUI(m_ResultText.rectTransform, Vector2.zero, m_streak );

            }

    }

    void OnTapPressed()
    {
        if(m_flipIsAnimating) return;
        Flip().Forget();
    }
    private async UniTaskVoid Flip()
    {
       m_flipIsAnimating = true;
       var stateFinished = await m_coinFlipper.Flip();
       OnFlipFinished(stateFinished);
       m_flipIsAnimating = false;
    }




 UniTask ShowMessage(string message, float waitTime)
    {

        m_ResultText.text = message;
        m_ResultText.rectTransform.localScale = Vector2.one;
        m_ResultText.alpha = 0;

        var s = DOTween.Sequence()
        .Append(m_ResultText.DOFade(1, .3f))
        .Append(m_ResultText.rectTransform.DOPunchScale(Vector2.one * .1f, .2f))
        .AppendInterval(1)
        .Append(m_ResultText.DOFade(0, .3f))
        .ToUniTask();
        return s;
    }



    void GiveRewards(int streak)
    {

        float pitch = 0;
        if(streak>0) pitch = (1/(float)streak);
        GameManager.Instance.SoundManager.PlayGivenSound("CardSelect", volume: 0.1f);
        GameManager.Instance.SoundManager.PlayGivenSound("PositivePop", volume: 1,pitch: 1+pitch*0.5f);

        Reward.Instance.AnimateSpread(RewardType.COIN, Vector2.zero, ReferenceData.DailyCoin.transform, Mathf.Clamp(streak,1,10), () =>
                {

                    GameManager.Instance.Player.Coins.Value += (int) m_Rewards.FirstOrDefault(x=>x.Stat_Type== StatType.Coin).Stat_Value*streak;
                },icon: m_coinFlipper.ActiveFlipData.CoinUI);
    }

    #region  Show/Hide Animations





    private void ShowAnimation()
    {

        //Show Animation
        Sequence s = DOTween.Sequence();
        s.SetId(this);
        s.SetLink(this.gameObject);
        s.OnStart(() =>
        {
            GameManager.Instance.SoundManager.PlayGivenSound("Pop", volume: 0.2f);
        });
        ;
        s.Append(m_ContentGroup.DOFade(1, 0.2f).From(0));
        s.Join(m_CenterGroup.transform.RectTransform().DOPunchScale(new Vector3(0.1f, 0.1f, 0), 0.2f, vibrato: 8).SetEase(Ease.OutElastic));


    }
    private async Awaitable OnClose()
    {
        m_ContentGroup.interactable = false;
        await HideAnimation().ToAwaitable();
         _=StatManager.Instance.Show(show: false,instant: true,front: true);

        OnCompleteBase?.Invoke();

    }

    private Tween HideAnimation()
    {

        //Show Animation
        Sequence s = DOTween.Sequence();
        s.SetId(this);
        s.SetLink(this.gameObject);
        s.OnStart(() =>
        {
            GameManager.Instance.SoundManager.PlayGivenSound("Sweesh", volume: 0.1f);
        });
        ;
        s.Append(m_ContentGroup.DOFade(0, 0.1f));
        s.Join(m_ContentGroup.transform.RectTransform().DOScale(0.8f, 0.1f).SetEase(Ease.InBack));

        return s;
    }
    #endregion

    [Serializable]
    public struct UIReference
    {
        [BoxGroup("UI Reference")]
        public Image DailyCoin;
        [BoxGroup("UI Reference")]
        public TMP_Text DailyCoinText;
        [BoxGroup("UI Reference")]
        public Slider DailySlider;
        [BoxGroup("UI Reference")]
        public TMP_Text DailySliderText;

        public ParticleSystem CoinEffectParticle;
        public DamageNumberGUI numberPrefab_1;

    }
}





