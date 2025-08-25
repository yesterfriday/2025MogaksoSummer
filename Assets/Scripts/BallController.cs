using UnityEngine;

public class BallController : MonoBehaviour
{
    public Rigidbody ballRb;       // 공의 Rigidbody
    public Transform ballSpawn;    // 공이 생성될 위치
    public float shootPower = 10f; // 힘 크기

    void Start()
    {
        if (ballRb == null)
        {
            Debug.LogError("❌ Rigidbody가 Inspector에 연결되지 않았습니다!");
            return;
        }

        // Rigidbody 기본값 확인
        ballRb.isKinematic = false;
        ballRb.useGravity = true;
        ballRb.mass = 1f;
        ballRb.drag = 0f;
        ballRb.angularDrag = 0.05f;

        // 시작할 때 공 위치 리셋
        ResetBall();
    }

    void Update()
    {
        // 스페이스바 눌러서 공 발사 테스트
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootBall();
        }
    }

    public void ResetBall()
    {
        ballRb.velocity = Vector3.zero;
        ballRb.angularVelocity = Vector3.zero;

        // 바닥과 겹치지 않게 살짝 위로
        ballRb.position = ballSpawn.position + Vector3.up * 0.5f;

        Debug.Log("✅ Ball Reset 완료, 위치: " + ballRb.position);
    }

    public void ShootBall()
    {
        // 테스트용 힘 (앞으로 + 위로)
        Vector3 force = new Vector3(0, 1, 1) * shootPower;

        ballRb.AddForce(force, ForceMode.VelocityChange);

        Debug.Log("💨 Force Applied: " + force);
        Debug.Log("📌 Ball Velocity (after force): " + ballRb.velocity);
    }
}
