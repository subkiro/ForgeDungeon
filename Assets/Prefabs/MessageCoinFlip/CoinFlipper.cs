using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CoinFlipper : MonoBehaviour
{

    [SerializeField] Image m_Deck;
    private FlipState m_flipState = FlipState.AA;

    [ShowInInspector, ReadOnly]
    public FlipState CoinFlipState => m_flipState;

    [Title("Timeline References")]
    [SerializeField] private FlipDataSO flipData;
    private FlipCoinData m_ActiveFlipCoin;
    public FlipCoinData ActiveFlipData=>m_ActiveFlipCoin;
    [SerializeField] private Sprite[] m_frames;
    private CoinSpriteAnimator m_coinAnimatorScript;
    private Animator m_coinFliperAnimator;


    

    [Title("Outcome Weights")]
    [SerializeField, Min(0f)] private float m_weightA = 50f;
    [SerializeField, Min(0f)] private float m_weightB = 50f;

    [ShowInInspector, ReadOnly, SuffixLabel("%")]
    public float DollarChance =>
        m_weightA + m_weightB > 0f
            ? 100f * m_weightA / (m_weightA + m_weightB)
            : 50f;

    [ShowInInspector, ReadOnly, SuffixLabel("%")]
    public float EagleChance => 100f - DollarChance;

    public enum FlipState
    {
        AA,
        AB,
        BA,
        BB
    }

    public void Initialize()
    {
        m_ActiveFlipCoin = flipData.FlipCoinDatas.First();
        m_coinAnimatorScript = this.GetComponentInChildren<CoinSpriteAnimator>();
        m_coinAnimatorScript.Initialize(m_ActiveFlipCoin.AA.First());
        m_coinFliperAnimator = this.GetComponent<Animator>();
    }
    public async UniTask<FlipState> Flip()
    {
        if (!Application.isPlaying)
            return m_flipState;

        

        bool startsFromA = m_flipState == FlipState.AA
                        || m_flipState == FlipState.BA;

        bool endsOnA = RollSideA();

        FlipState nextState = startsFromA
            ? (endsOnA ? FlipState.AA : FlipState.AB)
            : (endsOnA ? FlipState.BA : FlipState.BB);

        

       await PlayFlip(nextState);

       return nextState;
    }

    private bool RollSideA()
    {
        float totalWeight = m_weightA + m_weightB;

        if (totalWeight <= 0f)
            return Random.value < 0.5f;

        if (m_weightA <= 0f) return false;
        if (m_weightB <= 0f) return true;

        return Random.value < m_weightA / totalWeight;
    }

    private async UniTask PlayFlip(FlipState state)
    {
        m_frames = state switch
        {
            FlipState.AA => m_ActiveFlipCoin.AA,
            FlipState.AB => m_ActiveFlipCoin.AB,
            FlipState.BA => m_ActiveFlipCoin.BA,
            FlipState.BB => m_ActiveFlipCoin.BB,
            _ => m_ActiveFlipCoin.AA
        };

        if (m_frames==null ||m_frames.Length == 0)
        {
            Debug.LogWarning($"Missing Timeline for {state}", this);
            return;
        }

        

        m_flipState = state;

        
        GameManager.Instance.SoundManager.PlayGivenSound("Swoosh", volume: 0.1f);
        m_coinFliperAnimator.Play("Flip");
        await m_coinAnimatorScript.PlayAnimationAsync(m_frames, 0.5f, this.GetCancellationTokenOnDestroy());

        FinishFlip();
    }





public void FinishFlip()
    {
                    GameManager.Instance.SoundManager.PlayGivenSound("CardSelect", volume: 0.1f);
                    Debug.LogWarning("CoinFlip Finished");
                    this.transform.DOPunchScale(this.transform.localScale.magnitude*Vector3.one* 0.1f,0.1f);
                    this.transform.DOShakeRotation(0.1f,Vector3.forward*10f,10);
                    m_Deck.rectTransform.DOShakePosition(0.1f,Vector3.down*10);

    }

}