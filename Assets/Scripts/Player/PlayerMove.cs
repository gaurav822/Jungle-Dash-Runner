using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 10;
    public float leftRightSpeed = 4;
    public float swipeMoveDistance = 2.0f; // Amount to move left or right per swipe
    public bool isJumping = false;
    public bool comingDown = false;
    public GameObject playerObject;

    private Vector2 startTouchPosition, endTouchPosition;
    private float minSwipeDistance = 50f; // Minimum swipe distance to register a gesture

    void Update()
    {
        // Move forward continuously
        transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed, Space.World);

        // Handle inputs
        HandleKeyboardInput();
        HandleSwipe();

        // Jumping logic
        if (isJumping)
        {
            if (!comingDown)
            {
                transform.Translate(Vector3.up * Time.deltaTime * 5, Space.World);
            }
            else
            {
                transform.Translate(Vector3.up * Time.deltaTime * -5, Space.World);
            }
        }
    }

    void HandleKeyboardInput()
    {
        // For PC/keyboard input
        if ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) && this.gameObject.transform.position.x > LevelBoundry.leftSide)
        {
            MoveLeft();
        }

        if ((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) && this.gameObject.transform.position.x < LevelBoundry.rightSide)
        {
            MoveRight();
        }

        if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.Space)) && !isJumping)
        {
            Jump();
        }
    }

    void HandleSwipe()
    {
        // For Android touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    startTouchPosition = touch.position;
                    break;

                case TouchPhase.Ended:
                    endTouchPosition = touch.position;
                    Vector2 swipeDirection = endTouchPosition - startTouchPosition;

                    if (swipeDirection.magnitude >= minSwipeDistance)
                    {
                        float swipeX = Mathf.Abs(swipeDirection.x);
                        float swipeY = Mathf.Abs(swipeDirection.y);

                        // Horizontal swipe
                        if (swipeX > swipeY)
                        {
                            if (swipeDirection.x > 0 && this.gameObject.transform.position.x < LevelBoundry.rightSide)
                            {
                                // Right swipe
                                SwipeRight();
                            }
                            else if (swipeDirection.x < 0 && this.gameObject.transform.position.x > LevelBoundry.leftSide)
                            {
                                // Left swipe
                                SwipeLeft();
                            }
                        }
                        // Vertical swipe
                        else if (swipeDirection.y > 0 && !isJumping)
                        {
                            // Upward swipe (jump)
                            Jump();
                        }
                    }
                    break;
            }
        }
    }

    void MoveLeft()
    {
        transform.Translate(Vector3.left * Time.deltaTime * leftRightSpeed);
    }

    void MoveRight()
    {
        transform.Translate(Vector3.right * Time.deltaTime * leftRightSpeed);
    }

    // Called on left swipe
    void SwipeLeft()
    {
        // Move by a fixed amount per swipe
        Vector3 newPosition = transform.position + Vector3.left * swipeMoveDistance;
        // Clamp to boundaries
        newPosition.x = Mathf.Max(newPosition.x, LevelBoundry.leftSide);
        transform.position = newPosition;
    }

    // Called on right swipe
    void SwipeRight()
    {
        // Move by a fixed amount per swipe
        Vector3 newPosition = transform.position + Vector3.right * swipeMoveDistance;
        // Clamp to boundaries
        newPosition.x = Mathf.Min(newPosition.x, LevelBoundry.rightSide);
        transform.position = newPosition;
    }

    void Jump()
    {
        isJumping = true;
        playerObject.GetComponent<Animator>().Play("jump");
        StartCoroutine(JumpSequence());
    }

    IEnumerator JumpSequence()
    {
        yield return new WaitForSeconds(0.45f);
        comingDown = true;
        yield return new WaitForSeconds(0.45f);
        isJumping = false;
        comingDown = false;
        playerObject.GetComponent<Animator>().Play("run");
    }
}
