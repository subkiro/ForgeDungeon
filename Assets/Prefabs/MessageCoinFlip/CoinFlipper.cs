using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CoinFlipper : MonoBehaviour
{

    public Action<FlipState> OnFlipFinished;

    [SerializeField] Image m_Deck;
    private FlipState m_flipState = FlipState.AA;

    [ShowInInspector, ReadOnly]
    public FlipState CoinFlipState => m_flipState;

    [Title("Timeline References")]
    [SerializeField] private PlayableDirector director;
    [SerializeField] private PlayableAsset m_AA;
    [SerializeField] private PlayableAsset m_AB;
    [SerializeField] private PlayableAsset m_BB;
    [SerializeField] private PlayableAsset m_BA;



    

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

    
    public void Flip()
    {
        if (!Application.isPlaying || director == null)
            return;

        if (director.state == PlayState.Playing &&
            director.time < director.duration)
            return;

        bool startsFromA = m_flipState == FlipState.AA
                        || m_flipState == FlipState.BA;

        bool endsOnA = RollSideA();

        FlipState nextState = startsFromA
            ? (endsOnA ? FlipState.AA : FlipState.AB)
            : (endsOnA ? FlipState.BA : FlipState.BB);

        Debug.Log($"A: {m_weightA} | B: {m_weightB} | " +
          $"Result: {(endsOnA ? "Dollar" : "Eagle")} | " +
          $"Timeline: {nextState}");

        PlayFlip(nextState);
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

    private void PlayFlip(FlipState state)
    {
        PlayableAsset asset = state switch
        {
            FlipState.AA => m_AA,
            FlipState.AB => m_AB,
            FlipState.BA => m_BA,
            FlipState.BB => m_BB,
            _ => m_AA
        };

        if (asset == null)
        {
            Debug.LogWarning($"Missing Timeline for {state}", this);
            return;
        }

        director.Stop();
        director.playableAsset = asset;
        director.extrapolationMode = DirectorWrapMode.Hold;
        director.time = 0;

        m_flipState = state;

        director.Play();
        GameManager.Instance.SoundManager.PlayGivenSound("Swoosh", volume: 0.1f);

    }





public void FinishFlip()
    {
                    GameManager.Instance.SoundManager.PlayGivenSound("CardSelect", volume: 0.1f);
                    Debug.LogWarning("CoinFlip Finished");
                    director.transform.DOPunchScale(director.transform.localScale.magnitude*Vector3.one* 0.1f,0.1f);
                    director.transform.DOShakeRotation(0.1f,Vector3.forward*10f,10);
                    m_Deck.rectTransform.DOShakePosition(0.1f,Vector3.down*10);
                    OnFlipFinished?.Invoke( m_flipState);

    }

}