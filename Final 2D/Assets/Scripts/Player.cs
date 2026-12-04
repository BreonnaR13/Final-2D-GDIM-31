using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private Transform leftTransform;
    [SerializeField] private Transform rightTransform;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer. **DONE**
    [SerializeField] private Rigidbody2D _rigidBody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;


    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 

    private void Update()
    {
        Transform playerTransform = gameObject.GetComponent<Transform>();
        leftTransform.position = new Vector3 (playerTransform.position.x - 1, playerTransform.position.y, playerTransform.position.z);
        rightTransform.position = new Vector3 (playerTransform.position.x + 1, playerTransform.position.y, playerTransform.position.z);

        _rigidBody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidBody.linearVelocity.y
        );

        if ((Input.GetKey(KeyCode.UpArrow) || (Input.GetKey(KeyCode.W))) && _isGrounded == true)
        {
            _rigidBody.linearVelocity = new Vector2(
                _rigidBody.linearVelocity.x,
                _jump
            );
             _isGrounded = false;

            _animator.SetTrigger("jump");
            _animator.SetBool("walk", false);
            _animator.SetBool("idle", false);
        }

        if (Input.GetAxis("Horizontal") < 0)
        {
            if (_isGrounded){
                _animator.SetBool("walk", true);
                _animator.SetBool("idle", false);
            }

            if (_facingLeft == false)
            {
                _renderer.flipX = true;
                _facingLeft = true;
            }
        }
        else if (Input.GetAxis("Horizontal") > 0)
        {
            if (_isGrounded){
                _animator.SetBool("walk", true);
                _animator.SetBool("idle", false);
            }

            if (_facingLeft == true)
            {
                _renderer.flipX = false;
                _facingLeft = false;
            }
        }
        else if (Input.GetAxis("Vertical") == 0)
        {
            _animator.SetBool("idle", true);
            _animator.SetBool("walk", false);

        }

        if (Input.GetKey(KeyCode.Space))
        {
            Kick();
        }
       

    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        _animator.SetTrigger("kick");
        _animator.SetBool("walk", false);
        _animator.SetBool("idle", false);

        if (_facingLeft == false){
            _kickRight.SetActive(true);
        }

        if (_facingLeft == true){
            _kickLeft.SetActive(true);
        }


        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag.Equals("Ground"))
        {
            _isGrounded = true;
        }
    }
}
