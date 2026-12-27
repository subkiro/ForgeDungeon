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
    public float m_duration;



public void Initialize(Sprite startIcon)
    {
        m_renderer.sprite = startIcon;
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