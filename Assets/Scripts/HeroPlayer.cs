using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HeroPlayer : MonoBehaviour
{
    public Animator heroAnim;
    public int health = 100, damageValue = 25, blockDamageValue = 10;
    public float runSpeed = 5f, jumpForce = 7f, meleeRange = 3f;
    public bool onGround = true, dragonFire = false, blocking = false, isAlive = true, isMelee = false;
    public GameObject fireball;
    public ParticleSystem meleeParticle;
    public Enemy boss;
    public TextMeshProUGUI healthText;
    public Image healthBar;
    public UIManager uimanager;

    private void Start()
    {
        healthText.text = "Health: " + health.ToString();
        if (healthBar != null) healthBar.fillAmount = health / 100f;
    }

    void Update()
    {
        if (isAlive == true)
        {
            // Attacking
            if (dragonFire == true && isMelee == false)
            {
                if (Keyboard.current.qKey.isPressed)
                {
                    Attack();
                }
            }
            else
            {
                if (Keyboard.current.qKey.wasPressedThisFrame)
                {
                    Attack();
                }
            }

            // Melee Attack
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                MeleeAttack();
            }

            // Jumping
            if (Keyboard.current.wKey.wasPressedThisFrame && onGround == true)
            {
                Jump();
            }

            // Run Left & Right
            if (Keyboard.current.aKey.isPressed)
            {
                RunLeft();
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                RunRight();
            }
            else
            {
                heroAnim.SetBool("Run", false);
            }

            // Blocking
            if (Keyboard.current.fKey.isPressed)
            {
                Block();
            }
            else
            {
                heroAnim.SetBool("Block", false);
                blocking = false;
            }
        }
        else if (isAlive == false)
        {
            heroAnim.SetBool("Run", false);
            heroAnim.SetBool("Block", false);
            blocking = false;
        }
    }

    #region Functions
    public void Attack()
    {
        heroAnim.SetTrigger("Attack");

        if (isMelee == true)
        {
            if (meleeParticle != null)
            {
                meleeParticle.Play();
            }
            if (boss != null && boss.isAlive == true)
            {
                if (Vector2.Distance(transform.position, boss.transform.position) <= meleeRange)
                {
                    boss.Hurt();
                }
            }
        }
        else
        {
            if (GetComponent<SpriteRenderer>().flipX == false)
            {
                GameObject newFireball = Instantiate(fireball, transform.position + new Vector3(2, 1, 0), Quaternion.identity);
                newFireball.GetComponent<Projectile>().isRight = true;
                newFireball.GetComponent<Projectile>().fromPlayer = true;
            }
            else
            {
                GameObject newFireball = Instantiate(fireball, transform.position + new Vector3(-2, 1, 0), Quaternion.identity);
                newFireball.GetComponent<Projectile>().isRight = false;
                newFireball.GetComponent<Projectile>().fromPlayer = true;
            }
        }
    }

    public void MeleeAttack()
    {
        heroAnim.SetTrigger("Attack");

        if (meleeParticle != null)
        {
            meleeParticle.Play();
        }
        if (boss != null && boss.isAlive == true)
        {
            if (Vector2.Distance(transform.position, boss.transform.position) <= meleeRange)
            {
                boss.Hurt();
            }
        }
    }

    public void Block()
    {
        heroAnim.SetBool("Block", true);
        blocking = true;
    }

    public void Jump()
    {
        heroAnim.SetTrigger("Jump");
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public void RunRight()
    {
        heroAnim.SetBool("Run", true);
        transform.GetComponent<SpriteRenderer>().flipX = false;
        transform.Translate(Vector2.right * runSpeed * Time.deltaTime);
    }

    public void RunLeft()
    {
        heroAnim.SetBool("Run", true);
        transform.GetComponent<SpriteRenderer>().flipX = true;
        transform.Translate(Vector2.left * runSpeed * Time.deltaTime);
    }

    public void Hurt()
    {
        if (isAlive == false) return;

        if (blocking == false)
        {
            health = Mathf.Clamp(health - damageValue, 0, 100);
            healthText.text = "Health: " + health.ToString();
            if (healthBar != null) healthBar.fillAmount = health / 100f;
            if (health <= 0)
            {
                Death();
            }
            else
            {
                heroAnim.SetTrigger("Hurt");
            }
        }
        else if (blocking == true)
        {
            health = Mathf.Clamp(health - blockDamageValue, 0, 100);
            healthText.text = "Health: " + health.ToString();
            if (healthBar != null) healthBar.fillAmount = health / 100f;
            if (health <= 0)
            {
                Death();
            }
            else
            {
                heroAnim.SetBool("Block", false);
                heroAnim.SetTrigger("BlockHit");
            }
        }
    }

    public void Death()
    {
        isAlive = false;
        heroAnim.SetBool("Death", true);
        uimanager.ShowEndGame("You Lose");
    }
    #endregion

    #region Collision Detections
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            if (isAlive == false)
            {
                GetComponent<Rigidbody2D>().simulated = false;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
    #endregion
}