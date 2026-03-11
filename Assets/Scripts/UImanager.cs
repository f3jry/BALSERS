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

    private Color originalAmmoColor;

    public GameManager gameManager;

    public static bool GameIsPaused = false;
    // Start is called before the first frame update
    void Start()
    {
        if (pauseMenu != null) pauseMenu.gameObject.SetActive(false);
        if (Deathscreen != null) Deathscreen.gameObject.SetActive(false);
        if (startSelect != null) startSelect.gameObject.SetActive(true);

        if (ammoBar != null)
        {
            originalAmmoColor = ammoBar.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (ammoBar != null)
        {
            float i = shooting.Ammo / shooting.FullAmmo;
            ammoBar.fillAmount = i;

            if (i <= 0.25f)
            {
                ammoBar.color = Color.Lerp(originalAmmoColor, Color.yellow, Mathf.PingPong(Time.unscaledTime * 2f, 1f));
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

        if (damgeText != null) damgeText.text = PlayerMovement.damage.ToString();
        if (ScaleText != null) ScaleText.text = collisionDetector.bulletScale.ToString();

        if (Input.GetKeyDown(KeyCode.Escape))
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
