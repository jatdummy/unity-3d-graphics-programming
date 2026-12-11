using UnityEngine;

public class LandingLogger : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        LogLanding(collision.gameObject);
    }

    private void LogLanding(GameObject other)
    {
        Debug.Log($"LandingLogger: {other.name}에 닿았습니다.");
    }
}