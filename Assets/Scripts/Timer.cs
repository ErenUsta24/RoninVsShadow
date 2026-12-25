using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText, recordTime;
    public int timer = 0;
    public HeroPlayer heroPlayer;
    public Enemy boss;

    private float elapsedTime = 0f;
    private bool recordChecked = false;

    void Start()
    {
        timerText.text = "Time: 0s";
        int best = PlayerPrefs.GetInt("BestTime", 0);
        recordTime.text = best > 0 ? "Record: " + best + "s" : "Record: --";
    }

    void Update()
    {
        if (heroPlayer == null || boss == null) return;

        if (heroPlayer.isAlive && boss.isAlive)
        {
            elapsedTime += Time.deltaTime;
            timer = Mathf.FloorToInt(elapsedTime);
            timerText.text = "Time: " + timer + "s";
        }
        else if (!recordChecked)
        {
            recordChecked = true;

            if (!boss.isAlive && heroPlayer.isAlive)
            {
                int finalTime = Mathf.Max(1, timer);
                timerText.text = "Time: " + finalTime + "s";

                int best = PlayerPrefs.GetInt("BestTime", 0);
                if (best == 0 || finalTime < best)
                {
                    PlayerPrefs.SetInt("BestTime", finalTime);
                    PlayerPrefs.Save();
                    recordTime.text = "Record: " + finalTime + "s";
                }
            }
        }
    }

    [ContextMenu("Reset Record")]
    public void ResetRecord()
    {
        PlayerPrefs.DeleteKey("BestTime");
        recordTime.text = "Record: --";
    }
}