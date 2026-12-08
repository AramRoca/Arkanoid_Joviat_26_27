using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public GameManager gm;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.GetComponent<Ball>();
        if (ball != null) gm.OnBallLost(ball);
    }
}
