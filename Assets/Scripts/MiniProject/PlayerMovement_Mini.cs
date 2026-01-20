using UnityEngine;

public class PlayerMovement_Mini : MonoBehaviour
{
    public float speed = 5f;
    private Vector2 moveDir;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        moveDir = new Vector2(h, v);

        // Normalize để không chạy chéo nhanh
        if (moveDir.magnitude > 1f)
            moveDir = moveDir.normalized;

        transform.Translate(moveDir * speed * Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            transform.position,
            transform.position + (Vector3)moveDir
        );
    }
}
