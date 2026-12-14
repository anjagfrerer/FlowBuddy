using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
public class DragonRenderer : MonoBehaviour
{
    [Header("Scriptable Objects for Mood")]
    [SerializeField] private DragonMoodSprites happy;
    [SerializeField] private DragonMoodSprites okay;
    [SerializeField] private DragonMoodSprites sad;

    [Header ("Scriptable Objects for Animations")]
    [SerializeField] private DragonAnimation feed;
    [SerializeField] private DragonAnimation clap;

    [Header("DragonBodyParts")]
    [SerializeField] Image dragonEyes;
    [SerializeField] Image dragonSnout;
    [SerializeField] Image dragonWings;
    [SerializeField] Image dragonArms;

    public static Action<Mood> OnChangeMood;
    public static Action OnPackageComplete;

    private Mood currentMood = Mood.Happy;
    private Coroutine currentAnimation;

    void OnEnable()
    {
        OnChangeMood += SetMood;
    }

    void OnDisable()
    {
        OnChangeMood -= SetMood;
    }

    public void Feed()
    {
        currentAnimation = StartCoroutine(PlayAnimation(feed));
    }

    public void Applaud()
    {
        currentAnimation = StartCoroutine(PlayAnimation(clap));
    }

    public IEnumerator PlayAnimation(DragonAnimation animation)
    {
        double time;
        foreach(var frame in animation.frames)
        {
            SetFrame(frame.dragonAnimationFrames);
            time = 0f;      
            do
            {
                time += Time.deltaTime;
                yield return null;
            } while (time < frame.duration);
        }

        SetMood(currentMood);
    }
    void SetMood(Mood mood)
    {
        DragonMoodSprites set = mood switch
        {
            Mood.Happy => happy,
            Mood.Okay => okay,
            Mood.Sad => sad,
            _ => okay
        };

        dragonEyes.sprite = set.eyes;
        dragonSnout.sprite = set.snout;
        dragonWings.sprite = set.wings;

        currentMood = mood;
    }

    void SetFrame(DragonAnimationFrames dragonAnimationFrames)
    {
        dragonEyes.sprite = dragonAnimationFrames.eyes;
        dragonWings.sprite = dragonAnimationFrames.wings;
        dragonSnout.sprite = dragonAnimationFrames.snout;
        dragonArms.sprite = dragonAnimationFrames.arms;
    }

}

