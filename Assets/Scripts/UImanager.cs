using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    private Color originalAmmoColor;

    // Start is called before the first frame update
    void Start()
    {
        if (pauseMenu != null) pauseMenu.gameObject.SetActive(false);
        if (Deathscreen != null) Deathscreen.gameObject.SetActive(false);
        if (startSelect != null) startSelect.gameObject.SetActive(true);
        if (ammoBar != null) originalAmmoColor = ammoBar.color;
    }

    // Update is called once per frame
    void Update()
    {
        if (ammoBar != null)
        {
            float i = shooting.Ammo / shooting.FullAmmo;
            ammoBar.fillAmount = i;

            // Low ammo alert pulse
            if (ammoBar.fillAmount < 0.25f)
            {
                float pulse = Mathf.PingPong(Time.unscaledTime * 4f, 1f);
                ammoBar.color = Color.Lerp(originalAmmoColor, Color.yellow, pulse);
            }
            else
            {
                ammoBar.color = originalAmmoColor;
            }
        }

        if (pauseMenu != null)
        {
            if (GameIsPaused == true)
            {
                pauseMenu.gameObject.SetActive(true);
            }
            else
            {
                pauseMenu.gameObject.SetActive(false);
            }
        }

        if (damgeText != null)
        {
            damgeText.text = Mathf.Max(0, PlayerMovement.damage).ToString();
        }
        if (ScaleText != null)
        {
            ScaleText.text = collisionDetector.bulletScale.ToString("F1");
        }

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

        

        

    }


    public void resume()
    {
        pauseMenu.gameObject.SetActive(false);
        TimeManager.timeFull();
        GameIsPaused = false;
    }
}
