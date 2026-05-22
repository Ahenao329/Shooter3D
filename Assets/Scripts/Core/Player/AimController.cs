using System.Globalization;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

public class AimController : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineCamera thirdPersonCamera;
    [SerializeField] private CinemachineCamera aimCamera;


    public override void OnNetworkSpawn()
    {
        if (!IsOwner) { return; }

        inputReader.OnAimEvent += HandleAim;
    }
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) { return; }

        inputReader.OnAimEvent -= HandleAim;
    }

    public void HandleAim(bool isAiming)
    {
        if (isAiming) 
        {
            thirdPersonCamera.gameObject.SetActive(false);
            aimCamera.gameObject.SetActive(true);
        }
        else
        {
            thirdPersonCamera.gameObject.SetActive(true);
            aimCamera.gameObject.SetActive(false);
        }
    }
}
