using UnityEngine;
using System.Collections;
public class Player : MonoBehaviour
{
    [Header("Lane Settings")]
    public int currentLane = 0;
    public float laneOffset = 2.5f;
    public float laneChangeSpeed = 10f;

    [Header("Ground Position")]
    public float groundY = -3.5f;

    [Header("Jump")]
    public float jumpHeight = 2f;
    public float jumpSpeed = 10f;

    private bool isJumping;
    private float verticalOffset = 0f;

    Vector3 targetPos;

    private void Start()
    {
        targetPos = transform.position;
    }

    private void Update()
    {
        HandleInput();
        HandleJump();
        MoveToLane();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentLane = Mathf.Clamp(currentLane - 1, -1, 1);
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentLane = Mathf.Clamp(currentLane + 1, -1, 1);
        }

        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            isJumping = true;
        }
    }

    void HandleJump()
    {
        if (!isJumping) return;

        verticalOffset = Mathf.MoveTowards(
            verticalOffset,
            jumpHeight,
            jumpSpeed * Time.deltaTime
        );

        if (verticalOffset >= jumpHeight)
        {
            StartCoroutine(FallDown());
            isJumping = false;
        }
    }

    IEnumerator FallDown()
    {
        while (verticalOffset > 0)
        {
            verticalOffset = Mathf.MoveTowards(
                verticalOffset,
                0,
                jumpSpeed * Time.deltaTime
            );

            yield return null;
        }
    }

    void MoveToLane()
    {
        float targetX = currentLane * laneOffset;

        Vector3 targetPos = new Vector3(
            targetX,
            groundY + verticalOffset,
            0
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            laneChangeSpeed * Time.deltaTime
        );
    }

    public bool IsGrounded()
    {
        return verticalOffset < 0.05f;
    }
}
