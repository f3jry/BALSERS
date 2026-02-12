using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UImanager : MonoBehaviour
{
    public Text damgeText;
    public Text ScaleText;


    public Image ammoBar;

    public GameObject Deathscreen;
    public GameObject pauseMenu;
    public GameObject startSelect;

    public GameManager gameManager;

    public static bool GameIsPaused = false;
    Color ammoBarDefaultColor;
    // Start is called before the first frame update
    void Start()
    {
        if (ammoBar != null) ammoBarDefaultColor = ammoBar.color;
        pauseMenu.gameObject.SetActive(false);
        Deathscreen.gameObject.SetActive(false);
        startSelect.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        float targetFill = shooting.Ammo / shooting.FullAmmo;
        ammoBar.fillAmount = Mathf.Lerp(ammoBar.fillAmount, targetFill, Time.unscaledDeltaTime * 10f);

        // Palette: Pulse color when ammo is low
        if (targetFill < 0.25f)
        {
            float pulse = Mathf.PingPong(Time.unscaledTime * 4f, 1f);
            ammoBar.color = Color.Lerp(ammoBarDefaultColor, Color.red, pulse);
        }
        else
        {
            ammoBar.color = ammoBarDefaultColor;
        }

        if (GameIsPaused == true)
        {
            pauseMenu.gameObject.SetActive(true);

        }
        else
        {
            pauseMenu.gameObject.SetActive(false);


        }

        damgeText.text = PlayerMovement.damage.ToString();
        ScaleText.text = collisionDetector.bulletScale.ToString();

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(GameIsPaused == true)
            {
                GameIsPaused = false;
            }
            else
            {
                GameIsPaused = true;
            }

        }

        // Palette: Add 'R' to restart when dead
        if (helf.Isdead && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        

        

    }


    public void resume()
    {
        pauseMenu.gameObject.SetActive(false);
        TimeManager.timeFull();
        GameIsPaused = false;
    }
}
