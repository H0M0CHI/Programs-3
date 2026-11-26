using System.Collections;
using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    [SerializeField] private float bounceForce = 10f;

    [Header("Speed thresholds")]
    [SerializeField] private float speedThreshold = 2f;
    [SerializeField] private float yellowSpeedThreshold = 5f;

    [Header("Ball colors")]
    [SerializeField] private Color highSpeedColor = Color.green;
    [SerializeField] private Color mediumSpeedColor = Color.yellow;
    [SerializeField] private Color lowSpeedColor = Color.red;

    private Rigidbody rb;
    private Renderer ballRenderer;
    private bool isBelowThreshold = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballRenderer = GetComponent<Renderer>();

        ballRenderer.material.color = highSpeedColor;
    }

    private void FixedUpdate()
    {
        float currentSpeed = rb.linearVelocity.magnitude;

        // Выбор цвета в зависимости от скорости
        if (currentSpeed < speedThreshold)
        {
            ballRenderer.material.color = lowSpeedColor;

            if (!isBelowThreshold)
            {
                StartCoroutine(LowSpeedTracker());
            }
        }
        else if (currentSpeed < yellowSpeedThreshold)
        {
            ballRenderer.material.color = mediumSpeedColor;
        }
        else
        {
            ballRenderer.material.color = highSpeedColor;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = bounceForce;
        rb.linearVelocity = velocity;
    }

    private IEnumerator LowSpeedTracker()
    {
        isBelowThreshold = true;

        float lowSpeedDuration = 0f;

        while (rb.linearVelocity.magnitude < speedThreshold)
        {
            yield return null;
            lowSpeedDuration += Time.deltaTime;
        }

        isBelowThreshold = false;

        Debug.Log(
            $"Мяч находился на низкой скорости: {lowSpeedDuration:F2} сек."
        );
    }
}