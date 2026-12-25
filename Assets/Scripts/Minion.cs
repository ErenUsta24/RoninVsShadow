using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Minion : MonoBehaviour
{
    public int health = 50;
    public float moveSpeed = 2.5f;
    public float attackCooldown = 1.5f;

    private HeroPlayer player;
    private float nextAttackTime = 0f;
    private SpriteRenderer sr;

    void Start()
    {
        player = FindFirstObjectByType<HeroPlayer>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null || player.isAlive == false) return;

        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, moveSpeed * Time.deltaTime);

        if (sr != null)
        {
            sr.flipX = player.transform.position.x < transform.position.x;
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= player.meleeRange)
            {
                TakeDamage(player.damageValue);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
        else if (sr != null)
        {
            StartCoroutine(FlashRed());
        }
    }

    IEnumerator FlashRed()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sr.color = Color.white;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Projectile proj = other.GetComponent<Projectile>();
        if (proj != null && proj.fromPlayer == true && proj.isHit == false)
        {
            proj.isHit = true;
            proj.transform.GetChild(0).gameObject.SetActive(false);
            proj.transform.GetChild(1).gameObject.SetActive(true);
            Destroy(proj.gameObject, 1f);
            TakeDamage(25);
            return;
        }

        HeroPlayer hitPlayer = other.GetComponent<HeroPlayer>();
        if (hitPlayer != null && Time.time >= nextAttackTime)
        {
            hitPlayer.Hurt();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        HeroPlayer hitPlayer = other.GetComponent<HeroPlayer>();
        if (hitPlayer != null && Time.time >= nextAttackTime)
        {
            hitPlayer.Hurt();
            nextAttackTime = Time.time + attackCooldown;
        }
    }
}