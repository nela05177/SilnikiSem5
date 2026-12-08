using Unity.Cinemachine;
using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform player;
        player = GameSession.Instance.player.transform;

        CinemachineCamera cinemachineCamera;
        cinemachineCamera = GetComponent<CinemachineCamera>();

        cinemachineCamera.Target.TrackingTarget = player;
    }
}

