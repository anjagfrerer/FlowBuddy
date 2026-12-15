using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using Unity.XR.OpenVR;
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
    [SerializeField] Image dragonHat;

    public static Action<Mood> OnChangeMood;
    public static Action<string> ChangeHat;
    public static Action Eat;

    private Mood currentMood = Mood.Happy;
    private static Coroutine currentAnimation;

    void OnEnable()
    {
        OnChangeMood += SetMood;
        Eat += Feed;
        ChangeHat += SetHat;
        LearningPackageMainScreen.OnPackageComplete += Applaud;
    }
    void OnDisable()
    {
        OnChangeMood -= SetMood;
        Eat -= Feed;
        ChangeHat -= SetHat;
        LearningPackageMainScreen.OnPackageComplete -= Applaud;
    }

    void Start()
    {
        var currentHat = DataManager.Instance.appData.currentEquippedItem;
        if (!string.IsNullOrEmpty(currentHat))
        {
            SetHat(currentHat);
        }
        else
        {
            dragonHat.gameObject.SetActive(false);
        }
    }
    public static bool Busy() => currentAnimation != null;

    public void Feed()
    {
        if(currentAnimation != null) return;
        currentAnimation = StartCoroutine(PlayAnimation(feed));
    }
    public void Applaud()
    {
        if(currentAnimation != null) return;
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
        currentAnimation = null;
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
        dragonArms.sprite = set.arms;

        currentMood = mood;
    }
    void SetFrame(DragonAnimationFrames dragonAnimationFrames)
    {
        dragonEyes.sprite = dragonAnimationFrames.eyes;
        dragonWings.sprite = dragonAnimationFrames.wings;
        dragonSnout.sprite = dragonAnimationFrames.snout;
        dragonArms.sprite = dragonAnimationFrames.arms;
    }

    void SetHat(string hatName = null)
    {
        if(!dragonHat.IsActive()) dragonHat.gameObject.SetActive(true);

        var item = Resources.Load<ItemDatabase>("ItemDatabase").getItems().First(item => item.GetName() == hatName);
        if (item != null)
        {
            dragonHat.sprite = item.GetClothesItemSprite();
        }
        else
        {
            Debug.LogError($"{name}: Hat '{hatName}' was not found.");
        }
        
    }
}

