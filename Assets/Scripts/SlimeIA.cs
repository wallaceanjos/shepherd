using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeIA : MonoBehaviour
{
    private Animator anim;
    public int HP;
    
    public enemyState state;
    
    public const float IDLE_TIME = 3f;
    public const float PATROLL_TIME = 5f;
    public const float ALERT_TIME = 10f;
    public const float FOLLOW_TIME = 15f;
    public const float FURY_TIME = 20f;
    
    private bool isDead = false;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        ChangeState(state);
    }

    // Update is called once per frame
    void Update()
    {
        StateManager();
    }
    
    IEnumerator Dead()
    {
        isDead = true;
        yield return new WaitForSeconds(2f);
        Destroy(this.gameObject);
    }
    
    #region Meus Metodos
    
    public void GetHit(int amount)
    {
        if (isDead == true)
        {
            return;
        }
        HP -= amount;
        if (HP > 0)
        {
            anim.SetTrigger("GetHit");
        }
        else
        {
            anim.SetTrigger("Die");
            StartCoroutine("Dead");
        }
    }
    
    void StateManager()
    {
        switch (state)
        {
            case enemyState.IDLE:
                break;
            case enemyState.PATROLL:
                break;
            case enemyState.ALERT:
                break;
            case enemyState.FOLLOW:
                break;
            case enemyState.FURY:
                break;
        }
    }
    
    void ChangeState(enemyState newState)
    {
        StopAllCoroutines();
        
        state = newState;
        print("Mudando para o estado: " + newState);
        switch(state)
        {
            case enemyState.IDLE:
                StartCoroutine(Idle());
                break;
            case enemyState.PATROLL:
                StartCoroutine(Patroll());
                break;
            case enemyState.ALERT:
                break;
            case enemyState.FOLLOW:
                break;
            case enemyState.FURY:
                break;
        }
    }
    
    IEnumerator Idle(){
        yield return new WaitForSeconds(IDLE_TIME);
        if (Rand() < 50)
        {
            ChangeState(enemyState.IDLE);
        }
        else
        {
            ChangeState(enemyState.PATROLL);
        }
    }
    
    IEnumerator Patroll()
    {
        yield return new WaitForSeconds(PATROLL_TIME);
        ChangeState(enemyState.IDLE);
    }
    
    
    
    
    
    
    
    int Rand()
    {
        int rand = Random.Range(0, 100);
        return rand;
    }
    
    #endregion
}
