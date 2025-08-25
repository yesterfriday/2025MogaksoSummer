using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class BasketballAgent : Agent
{
    public BallController ballController;
    public HoopSpawner hoopSpawner;
    public Transform hoopTransform;

    public override void OnEpisodeBegin()
    {
        // 공 리셋
        ballController.ResetBall();
        // 골대 랜덤 위치
        hoopSpawner.RandomizeHoop();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // 공 위치
        sensor.AddObservation(ballController.ballRb.position);
        // 공 속도
        sensor.AddObservation(ballController.ballRb.velocity);
        // 골대 위치
        sensor.AddObservation(hoopTransform.position);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // 연속형 액션: x, y, z 방향 힘
        float forceX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float forceY = Mathf.Clamp(actions.ContinuousActions[1], 0f, 1f); // 위쪽 힘만
        float forceZ = Mathf.Clamp(actions.ContinuousActions[2], -1f, 1f);

        Vector3 force = new Vector3(forceX, forceY, forceZ) * ballController.shootPower;

        ballController.ballRb.AddForce(force, ForceMode.VelocityChange);

        // 페널티 (무분별한 슛 방지)
        AddReward(-0.001f);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxis("Horizontal"); // x
        continuousActions[1] = Input.GetKey(KeyCode.Space) ? 1f : 0f; // y
        continuousActions[2] = Input.GetAxis("Vertical");   // z
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hoop"))
        {
            AddReward(+1f);  // 골대에 들어가면 보상
            EndEpisode();
        }
        else if (other.CompareTag("Out"))
        {
            AddReward(-1f);  // 바닥에 떨어지면 패널티
            EndEpisode();
        }
    }
}
