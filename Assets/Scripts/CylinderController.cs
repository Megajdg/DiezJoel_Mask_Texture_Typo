using UnityEngine;
using DG.Tweening;

public class CylinderController : MonoBehaviour
{
    float rotationSpeed = 2f;

    void Start()
    {
        transform
            .DORotate(new Vector3(0, 180, 360), rotationSpeed, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }
}