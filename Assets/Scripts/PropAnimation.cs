using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PropAnimation : MonoBehaviour
{
    public bool IsAlwaysActive;
    public bool IsManualActive;

    public float AnimationRate;
    public List<Sprite> Sprites;

    private Image img;
    private float rate;
    private int spriteIndex;

    public float Interval;
    private float intervalRate;

    [NonSerialized] public UnityEvent OnAnimationIsOver = new();

    [SerializeField] private AudioClipName activateClipName;
    void Start()
    {
        img = GetComponent<Image>();
        spriteIndex = Sprites.Count;
    }
    public void TriggerAnimator()
    {
        SoundManager.Instance.PlaySfx(activateClipName);
        IsManualActive = true;
        rate = 0;
        intervalRate = 0;
        spriteIndex = 0;
        img.sprite = Sprites[spriteIndex];
    }
    void Update()
    {
        AlwaysOnTick();
        ManuelOnTick();
    }
    public void ManuelOnTick()
    {
        if (!IsManualActive) return;

        rate += Time.deltaTime;
        if (rate > AnimationRate)
        {
            rate = 0;
            spriteIndex++;
            if (spriteIndex >= Sprites.Count) 
            {
                intervalRate = 0;
                spriteIndex = 0;
                IsManualActive = false;
                OnAnimationIsOver?.Invoke();
                return;
            }
            img.sprite = Sprites[spriteIndex];
        }

    }
    public void AlwaysOnTick()
    {
        if (!IsAlwaysActive) return;
        if (IsManualActive) return;

        if (intervalRate < Interval)
        {
            intervalRate += Time.deltaTime;
            return;
        }

        rate += Time.deltaTime;
        if (rate > AnimationRate)
        {
            rate = 0;
            spriteIndex++;
            if (spriteIndex >= Sprites.Count)
            {
                intervalRate = 0;
                spriteIndex = 0;
            }
            img.sprite = Sprites[spriteIndex];
        }
    }
}
