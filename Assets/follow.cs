using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyFollowCamera : MonoBehaviour
{
    [SerializeField] private GameObject _NRCameraRig;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _distance = 1f;

    private void Update()
    {
        if (_NRCameraRig == null)
        {
            Debug.LogError("Nreal Camera Rig is not assigned.");
            return;
        }

        // Nrealデバイスの座標系に基づいて位置を取得
        Vector3 targetPosition = _NRCameraRig.transform.position + _NRCameraRig.transform.forward * _distance;

        // Nrealデバイスの回転を考慮
        Quaternion targetRotation = _NRCameraRig.transform.rotation;

        // カメラ位置と回転を徐々に移動・回転
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * _speed);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * _speed);
    }
}