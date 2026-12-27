using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class CoinSpriteAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_renderer;
    [SerializeField] private Sprite[] m_frames;
    public float m_duration;


    private Coroutine m_animation;

    public event Action OnAnimationFinished;

   [Button]
   public void Play()
    {
       _=  PlayAnimationAsync(
    m_frames,
    1.5f,
    this.GetCancellationTokenOnDestroy());

Debug.Log("Coin flip finished!");
    }
public async UniTask PlayAnimationAsync(
    Sprite[] frames,
    float duration,
    CancellationToken token = default)
{
    if (frames == null || frames.Length == 0 || duration <= 0f)
        return;

    float elapsed = 0f;

    while (elapsed < duration)
    {
        token.ThrowIfCancellationRequested();

        float progress = elapsed / duration;

        int id = Mathf.Min(
            Mathf.FloorToInt(progress * frames.Length),
            frames.Length - 1);

        m_renderer.sprite = frames[id];

        await UniTask.NextFrame(cancellationToken: token);

        elapsed += Time.deltaTime;
    }

    m_renderer.sprite = frames[frames.Length - 1];
}
}