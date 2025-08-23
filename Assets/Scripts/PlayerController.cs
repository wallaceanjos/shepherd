using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator anim;
    private Vector3 direction;
    private bool isWalking;

    [Header("Config Player")]
    public float movementSpeed = 3f;

    //Input
    private float horizontal;
    private float vertical;

    [Header("Attack Config")]
    public ParticleSystem fxAttack;
    public Transform hitBox;
    [Range(0.1f, 1f)]
    public float hitRange = 0.5f;
    public LayerMask hitMask;
    private bool isAttacking;
    public Collider[] hitInfo;
    public int amountDamage;


    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();  
        anim = GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        InputActions();
        MoveCharacter();
        UpdateAnimator();
    }

    void MoveCharacter()
    {
        //directions
        direction = new Vector3(horizontal, 0f, vertical).normalized;
        if (direction.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, targetAngle, 0f);
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
        controller.Move(direction * movementSpeed * Time.deltaTime);
    }
    
    void InputActions()
    {
        //attack
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        if (Input.GetButtonDown("Fire1") && isAttacking == false)
        {
            Attack();
        }
    }

    void Attack()
    {
        isAttacking = true;
        anim.SetTrigger("Attack");
        fxAttack.Play();

        hitInfo = Physics.OverlapSphere(hitBox.position, hitRange, hitMask);

        foreach (Collider c in hitInfo)
        {
            c.gameObject.SendMessage("GetHit", amountDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    void UpdateAnimator()
    {
        anim.SetBool("isWalking", isWalking);
    }

    void AttackIsDone()
    {
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if(hitBox != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hitBox.position, hitRange);
        }
    }


}
