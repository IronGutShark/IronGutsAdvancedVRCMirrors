using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;
using VRC.Udon;
using VRC.SDK3.StringLoading;
using VRC.Udon.Common.Interfaces;
using TMPro;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class EyeHeightMatcher : UdonSharpBehaviour
{

    [Header("Eye Height Tracking\n--------------------")]
    [Tooltip("Enable or Disable Eye Height Matching.")]
    [SerializeField] private bool eyeHeightMatchingEnabled = true;
    [Tooltip("Offset in meters. Positive numbers move it up, negative move it down.")]
    [SerializeField] public float heightOffset = 0f;
    [Tooltip("The lowest absolute world Y coordinate this object is allowed to reach.")]
    [SerializeField] public float minHeight = 0f;

    private VRCPlayerApi localPlayer;

    void Start()
    {
        localPlayer = Networking.LocalPlayer;
    }

    void OnEnable()
    {
    }

    void Update()
    {
        if (eyeHeightMatchingEnabled)
        {
            Vector3 headPos = localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;
            Vector3 currentPos = transform.position;
            float targetY = headPos.y + heightOffset;

            if (targetY < minHeight)
            {
                targetY = minHeight;
            }

            currentPos.y = targetY;
            transform.position = currentPos;
        }
    }
}