using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public Animator bossAnim;
    public int health = 100, damageValue = 25;
    public bool isAlive = true, hasPhase2 = false, isPhase2 = false;
    public GameObject fireball;
    public GameObject minionPrefab;
    public HeroPlayer heroPlayer;
    public TextMeshProUGUI bossHealthText;
    public Image bossHealthBar;
    public UIManager uimanager;
    public float randomSecond, minAttackTime = 1f, maxAttackTime = 3f;
    public float minSummonTime = 6f, maxSummonTime = 9f;
    public float fireballOffsetY = -1.2f;

    private int currentMaxHealth;

    void Start()
    {
        currentMaxHealth = health;
        bossHealthText.text = "Boss Health: " + health.ToString();
        if (bossHealthBar != null) bossHealthBar.fillAmount = (float)health / currentMaxHealth;
        StartCoroutine(ThrowFireball());
        StartCoroutine(SummonMinion());
    }

    IEnumerator ThrowFireball()
    {
        randomSecond = Random.Range(minAttackTime, maxAttackTime);
        yield return new WaitForSeconds(randomSecond);

        if (isAlive == true && heroPlayer.isAlive == true)
        {
            bossAnim.SetTrigger("Attack");
            Vector3 spawnPos = transform.position + new Vector3(0f, fireballOffsetY, 0f);
            GameObject newFireball = Instantiate(fireball, spawnPos, Quaternion.identity);
            newFireball.GetComponent<Projectile>().isRight = false;
            newFireball.GetComponent<Projectile>().fromPlayer = false;
            StartCoroutine(ThrowFireball());
        }
        else
        {
            yield return new WaitForSeconds(randomSecond);
            if (transform.childCount > 0 && transform.GetChild(0).GetComponent<ParticleSystem>() != null)
            {
                transform.GetChild(0).GetComponent<ParticleSystem>().Stop();
            }
        }
    }

    IEnumerator SummonMinion()
    {
        float waitTime = Random.Range(minSummonTime, maxSummonTime);
        yield return new WaitForSeconds(waitTime);

        if (isAlive == true && heroPlayer.isAlive == true)
        {
            if (minionPrefab != null && FindObjectsByType<Minion>(FindObjectsSortMode.None).Length < 2)
            {
                Instantiate(minionPrefab, transform.position + new Vector3(-1.5f, 0.5f, 0), Quaternion.identity);
            }
            StartCoroutine(SummonMinion());
        }
    }

    public void Hurt()
    {
        if (isAlive == false) return;

        health = Mathf.Clamp(health - damageValue, 0, currentMaxHealth);
        bossHealthText.text = (isPhase2 ? "Boss Phase 2: " : "Boss Health: ") + health.ToString();
        if (bossHealthBar != null) bossHealthBar.fillAmount = (float)health / currentMaxHealth;

        if (health <= 0)
        {
            if (hasPhase2 == true && isPhase2 == false)
            {
                Phase2();
            }
            else
            {
                Death();
            }
        }
        else
        {
            bossAnim.SetTrigger("Hurt");
        }
    }

    public void Phase2()
    {
        isPhase2 = true;
        currentMaxHealth *= 2;
        health = currentMaxHealth;
        bossHealthText.text = "Boss Phase 2: " + health.ToString();
        if (bossHealthBar != null) bossHealthBar.fillAmount = 1f;
        GetComponent<SpriteRenderer>().color = Color.red;
        minAttackTime = 0.5f;
        maxAttackTime = 1.5f;
        bossAnim.SetTrigger("Hurt");
    }

    public void Death()
    {
        isAlive = false;
        bossAnim.SetBool("Death", true);

        Minion[] minions = FindObjectsByType<Minion>(FindObjectsSortMode.None);
        foreach (Minion m in minions)
        {
            Destroy(m.gameObject);
        }

        uimanager.ShowEndGame("You Win");
    }
}
