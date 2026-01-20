using UnityEngine;

public class TurretRotation_Mini : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 180f;

    void Update()
    {
        if (target == null) return;

        Vector2 dir = target.position - transform.position;

        float angle = Vector2.SignedAngle(Vector2.up, dir);

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }
}
