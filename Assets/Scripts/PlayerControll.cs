using System.Collections;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;



public class PlayerControll : Singleton<PlayerControll>
{
    [SerializeField] private float speed = 3f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator myAnimator;
    private SpriteRenderer mySpriteRenderer;
    private KnockBack knockBack ;
    private bool isAttacking = false;
    public Transform weaponCollider;
    [SerializeField] private PolygonCollider2D weaponHitBox;
    
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCD = 1f;
    [SerializeField] private TrailRenderer myTrailRenderer;
    private bool isDashing;
    private bool canDash = true;
    
    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        knockBack = GetComponent<KnockBack>();
        if(myTrailRenderer != null)
        {
            myTrailRenderer.emitting = false;
            myTrailRenderer.Clear();
        }
    }

    // Update is called once per frame
    void Update()
    {
        PlayerInput();
    }

    void FixedUpdate()
    {
        Move();
        AdjustPlayer();
    }

    void PlayerInput()
    {
        
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        myAnimator.SetFloat("MoveX", movement.x);
        myAnimator.SetFloat("MoveY", movement.y);
        if(Input.GetMouseButtonDown(0))
        {
            Attack();
        }
        if(Input.GetKeyDown(KeyCode.Space) && canDash && !isDashing)
        {
            StartCoroutine(DashRoutine());
        }
    }

    void Move()
    {
        if (isDashing || knockBack.gettingKnockBack) return;
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    void AdjustPlayer()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 playerScreenPosition = Camera.main.WorldToScreenPoint(transform.position);

        if(mousePosition.x < playerScreenPosition.x)
        {
            mySpriteRenderer.flipX = true;
            weaponCollider.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            mySpriteRenderer.flipX = false;
            weaponCollider.localScale = new Vector3(1, 1, 1);

        }
    }

    void Attack()
    {
        if(isAttacking) return; 
        isAttacking = true;

        myAnimator.SetTrigger("Attack");
        StartCoroutine(AttackRoutine());
    }
    IEnumerator AttackRoutine()
    {
        if(weaponHitBox != null)
        {
            yield return new WaitForSeconds(0.3f);
            weaponHitBox.enabled = true;
        }
            yield return new WaitForSeconds(0.3f);

            if(weaponHitBox != null)
            weaponHitBox.enabled = false; 
            isAttacking = false;
    }


    IEnumerator DashRoutine()
    {

        canDash = false;
        isDashing = true;

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        Vector2 dashDirection = movement.normalized;

        // Nếu không nhấn phím di chuyển thì dash theo hướng đang facing
        if (dashDirection == Vector2.zero)
            dashDirection = mySpriteRenderer.flipX ? Vector2.left : Vector2.right;

        rb.linearVelocity = dashDirection * dashSpeed;
        

        myTrailRenderer.emitting = true;

        yield return new WaitForSeconds(dashTime);

        myTrailRenderer.emitting = false;
        rb.linearVelocity = Vector2.zero;

        rb.gravityScale = originalGravity;
        isDashing = false;

        yield return new WaitForSeconds(dashCD);
        canDash = true;
    }
}

