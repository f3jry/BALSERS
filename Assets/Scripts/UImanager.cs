using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UImanager : MonoBehaviour
{
    public Text damgeText;
    public Text ScaleText;


    public Image ammoBar;
    private Color _origColor;

    public GameObject Deathscreen;
    public GameObject pauseMenu;
    public GameObject startSelect;

    public GameManager gameManager;

    public static bool GameIsPaused = false;
    // Start is called before the first frame update
    void Start()
    {
        pauseMenu.gameObject.SetActive(false);
        Deathscreen.gameObject.SetActive(false);
        startSelect.gameObject.SetActive(true);

        if (ammoBar != null)
        {
            _origColor = ammoBar.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float i = shooting.Ammo/shooting.FullAmmo;

        if (ammoBar != null)
        {
            ammoBar.fillAmount = i;

            if (ammoBar.fillAmount < 0.25f)
            {
                ammoBar.color = Color.Lerp(_origColor, Color.yellow, Mathf.PingPong(Time.unscaledTime * 2f, 1f));
            }
            else
            {
                ammoBar.color = _origColor;
            }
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

        

        

    }


    public void resume()
    {
        pauseMenu.gameObject.SetActive(false);
        TimeManager.timeFull();
        GameIsPaused = false;
    }
}
