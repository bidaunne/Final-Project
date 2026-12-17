using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Fills the time slider. If time runs out you lose (goes to the lose scene),
// if the goal is touched before that you win.
public class LevelFlow : MonoBehaviour
{
    [Header("Timer")]
    public Slider timeSlider;
    public float duration = 30f;

    [Header("Lose")]
    [Tooltip("Scene to load when you lose. Must be added in Build Settings.")]
    public string loseSceneName;

    float timer;
    bool finished;

    void Start()
    {
        Time.timeScale = 1f;

        if (timeSlider != null)
        {
            timeSlider.minValue = 0f;
            timeSlider.maxValue = 1f;
            timeSlider.value = 0f;
        }
    }

    void Update()
    {
        if (finished) return;

        timer += Time.deltaTime;

        if (timeSlider != null)
            timeSlider.value = Mathf.Clamp01(timer / duration);

        if (timer >= duration)
            Lose();
    }

    public void Win()
    {
        if (finished) return;
        finished = true;
    }

    public void Lose()
    {
        if (finished) return;
        finished = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(loseSceneName);
    }

    // Hook this to the restart buttons (OnClick)
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
