using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    enum State { Ready, Playing, Ending, Complete }

    [Header("Level 1 rules")]
    [SerializeField] int flipsNeeded = 2;
    [SerializeField] float levelTime = 30f;
    [SerializeField] int pointsPerFlip = 100;
    [SerializeField] int bonusPerSecond = 10;

    [Header("Scene references")]
    [SerializeField] Camera gameCamera;
    [SerializeField] Target target;
    [SerializeField] Effects effects;
    [SerializeField] Hud hud;
    [SerializeField] StartScreen startScreen;
    [SerializeField] LevelCompleteScreen completeScreen;
    [SerializeField] Sfx sfx;

    State state = State.Ready;
    float timeLeft;
    int flips;
    int score;
    int streak;

    void Start()
    {
        hud.Hide();
        target.Hide();
        startScreen.Show();
    }

    void Update()
    {
        if (state == State.Playing)
        {
            UpdateTimer();
            if (state == State.Playing && Input.GetMouseButtonDown(0)) LandBottle();
        }
        else if (state != State.Ending && StartPressed())
        {
            StartLevel();
        }
    }

    bool StartPressed()
    {
        return Input.GetKeyDown(KeyCode.Space)
            || (Application.isMobilePlatform && Input.GetMouseButtonDown(0));
    }

    void StartLevel()
    {
        timeLeft = levelTime;
        flips = score = streak = 0;

        startScreen.Hide();
        completeScreen.Hide();
        hud.ResetHud(levelTime);
        hud.ShowMessage("GO!");
        target.ResetTarget();
        sfx.PlayStart();
        state = State.Playing;
    }

    void UpdateTimer()
    {
        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        if (hud.SetTime(timeLeft, levelTime)) sfx.PlayTick();
        if (timeLeft <= 0f) StartCoroutine(EndLevel(false));
    }

    void LandBottle()
    {
        Vector2 point = gameCamera.ScreenToWorldPoint(Input.mousePosition);
        if (target.Contains(point)) Hit();
        else Miss(point);
    }

    void Hit()
    {
        flips++;
        streak++;
        score += pointsPerFlip;

        target.PlayHit();
        effects.PlayHit(target.transform.position, "+" + pointsPerFlip);
        hud.FillFlip(flips);
        hud.RollScore(score);
        hud.ShowMessage(streak > 1 ? "DOUBLE STRIKE!" : "STRIKE!");
        sfx.PlayHit();

        if (flips >= flipsNeeded) StartCoroutine(EndLevel(true));
    }

    void Miss(Vector2 point)
    {
        streak = 0;
        effects.PlayMiss(point);
        sfx.PlayMiss();
    }

    IEnumerator EndLevel(bool allFlipsDone)
    {
        state = State.Ending;
        if (!allFlipsDone) hud.ShowMessage("TIME!");
        yield return new WaitForSeconds(1.5f);

        int secondsLeft = allFlipsDone ? Mathf.CeilToInt(timeLeft) : 0;
        hud.Hide();
        target.Hide();
        completeScreen.Show(flips, flipsNeeded, score, secondsLeft, bonusPerSecond);
        sfx.PlayComplete();
        state = State.Complete;
    }
}
