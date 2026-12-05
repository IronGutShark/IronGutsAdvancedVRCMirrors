using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class AnimatorSliderSetter : UdonSharpBehaviour
{
    [Header("Target Animator")]
    [SerializeField] private Animator animator;

    [Header("Animator Parameter Names")]
    [SerializeField] private string floatParam1;
    [SerializeField] private string floatParam2;
    [SerializeField] private string floatParam3;
    [SerializeField] private string floatParam4;

    [Header("Interaction Target Values")]
    [SerializeField] private float targetValue1;
    [SerializeField] private float targetValue2;
    [SerializeField] private float targetValue3;
    [SerializeField] private float targetValue4;

    [Header("UI Sliders")]
    [SerializeField] private Slider slider1;
    [SerializeField] private Slider slider2;
    [SerializeField] private Slider slider3;
    [SerializeField] private Slider slider4;

    public override void Interact()
    {
        if (animator == null) return;

        // Set Animator float parameters
        if (!string.IsNullOrEmpty(floatParam1)) animator.SetFloat(floatParam1, targetValue1);
        if (!string.IsNullOrEmpty(floatParam2)) animator.SetFloat(floatParam2, targetValue2);
        if (!string.IsNullOrEmpty(floatParam3)) animator.SetFloat(floatParam3, targetValue3);
        if (!string.IsNullOrEmpty(floatParam4)) animator.SetFloat(floatParam4, targetValue4);

        // Update UI Sliders to match the new float amounts
        if (slider1 != null) slider1.value = targetValue1;
        if (slider2 != null) slider2.value = targetValue2;
        if (slider3 != null) slider3.value = targetValue3;
        if (slider4 != null) slider4.value = targetValue4;
    }
}
