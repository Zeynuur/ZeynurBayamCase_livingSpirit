using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using TMPro;

public class SpineButtonController : MonoBehaviour
{
    [Header("Spine References")]
    public SkeletonAnimation skeletonAnimation; // veya SkeletonGraphic
    public string skinPrefix = "Lvl_"; // eğer skin isimleri belli bir prefix ile başlıyorsa
    public string[] skins; // Skin isimleri
    public string[] animations; // Animasyon isimleri

    [Header("UI Buttons")]
    public Button nextSkinButton;
    public Button nextAnimationButton;
    public TMP_Text infoText; // Bilgi metni için TextMeshPro bileşeni

    private int currentSkinIndex = 0;
    private int currentAnimationIndex = 0;

    void Start()
    {
        // Başlangıçta ilk skin ve animasyonu uygula
        ApplySkin(currentSkinIndex);
        PlayAnimation(currentAnimationIndex);
        UpdateUI();

        // Butonlara listener ekle
        nextSkinButton.onClick.AddListener(NextSkin);
        nextAnimationButton.onClick.AddListener(NextAnimation);
    }

    void NextSkin()
    {
        currentSkinIndex = (currentSkinIndex + 1) % skins.Length;
        ApplySkin(currentSkinIndex);
        UpdateUI();
    }

    void NextAnimation()
    {
        currentAnimationIndex = (currentAnimationIndex + 1) % animations.Length;
        PlayAnimation(currentAnimationIndex);
        UpdateUI();
    }

    void ApplySkin(int index)
    {
        if (skeletonAnimation == null) return;
        skeletonAnimation.Skeleton.SetSkin(skinPrefix + skins[index]);
        skeletonAnimation.Skeleton.SetSlotsToSetupPose();
        skeletonAnimation.AnimationState.Apply(skeletonAnimation.Skeleton);
    }

    void PlayAnimation(int index)
    {
        if (skeletonAnimation == null) return;
        skeletonAnimation.AnimationState.SetAnimation(0, animations[index], true);
    }

    void UpdateUI()
    {
        if (infoText != null)
        {
            infoText.text = $"Skin: {skins[currentSkinIndex]}\nAnimation: {animations[currentAnimationIndex]}";
        }
    }
}