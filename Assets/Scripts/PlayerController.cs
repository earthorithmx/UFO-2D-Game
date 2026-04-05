using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;  // ✅ New Input System

public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public int count;
    public Text winText;
    public Text countText;

    private Rigidbody2D rBody;
    private Vector2 moveInput;

    void Start()
    {
        count = 0;
        rBody = GetComponent<Rigidbody2D>();

        // Initialize UI
        countText.text = "Count: " + count.ToString();
        winText.text = "";
    }

    void Update()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput.y += 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput.x += 1;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput.x -= 1;
        }
    }

    void FixedUpdate()
    {
        rBody.AddForce(moveInput.normalized * speed);
    }

    void OnTriggerEnter2D(Collider2D target)
    {
        if (target.gameObject.CompareTag("pickUp"))
        {
            Destroy(target.gameObject);
            UpdateCount();
        }
    }

    void UpdateCount()
    {
        count = count + 1;
        countText.text = "Count: " + count.ToString();

        if (count >= 4)
        {
            winText.text = "You Win!";
        }
    }
}
