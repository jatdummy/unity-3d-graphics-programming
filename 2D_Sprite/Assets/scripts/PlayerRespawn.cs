using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private const string TAG_HAZARD = "Hazard";

    private Rigidbody2D _body;
    private Vector2 _startPosition;

    private void Awake()
    {
        CacheComponents();
        SaveStartPosition();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckHazard(other);
    }

    private void CacheComponents()
    {
        _body = GetComponent<Rigidbody2D>();
    }

    private void SaveStartPosition()
    {
        _startPosition = _body.position;
    }

    private void CheckHazard(Collider2D other)
    {
        if (other.CompareTag(TAG_HAZARD))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        _body.position = _startPosition;
        _body.linearVelocity = Vector2.zero;
    }
}
