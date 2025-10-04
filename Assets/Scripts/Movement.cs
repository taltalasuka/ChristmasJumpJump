using UnityEngine;

public class Movement : MonoBehaviour
{
    private Rigidbody _rigidBody;
    public float jumpForce;
    private GamePlay _gamePlay;
    private float _groundCheckRadius;
    public BoxCollider boxCollider;
    private RaycastHit _hit;
    
    bool OnGround()
    {
        return Physics.Raycast(transform.position, -transform.up, out _hit, _groundCheckRadius);
    }

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _gamePlay = GameObject.FindGameObjectWithTag("GamePlay").GetComponent<GamePlay>();
        _groundCheckRadius = boxCollider.size.y / 2 + 0.02f;
    }

    private void Update()
    {
        if (!_gamePlay.isDisabled)
        {
            if (!_gamePlay.isOverPauseButton)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (OnGround())
                    {
                        _gamePlay.backGroundMusic.PlayJumpSound();
                        _rigidBody.AddForce(0f, jumpForce, 0f);
                    }
                }
            }
        }
    }
}
