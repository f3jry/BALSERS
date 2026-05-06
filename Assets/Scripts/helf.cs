using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class helf : MonoBehaviour
{
    public Collider2D player;
    public GameObject playerG;

    public static float Helf;
    public static float fullhelf;

    public GameObject desthEffect;

    public GameObject deathscreen;

    public Image helthBar;

    public Text helfText;

    private Color originalHealthBarColor;

    bool kakat = false;

    public GameObject defvec;
    public static bool Isdead;
    // Start is called before the first frame update
    void Start()
    {
        fullhelf = 15;
        Helf = fullhelf;
        Isdead = false;
        kakat = false;
        SuperPowerSelect.isvecowned = false;

        if (helthBar != null)
        {
            originalHealthBarColor = helthBar.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (deathscreen != null)
        {
            if (Isdead == true)
            {
                deathscreen.gameObject.SetActive(true);
            }
            else
            {
                deathscreen.gameObject.SetActive(false);
            }
        }

        if (helthBar != null)
        {
            float fillAmount = Helf / fullhelf;
            helthBar.fillAmount = fillAmount;

            if (fillAmount <= 0.25f)
            {
                helthBar.color = Color.Lerp(originalHealthBarColor, Color.red, Mathf.PingPong(Time.unscaledTime * 4f, 1f));
            }
            else
            {
                helthBar.color = originalHealthBarColor;
            }
        }

        if (helfText != null)
        {
            helfText.text = Helf + " / " + fullhelf;
        }

        if (Helf <= 0)
        {
            if(kakat == false)
            {
                kakat = true;
                Die();
            }
        }
    }


    void Die()
    {
        print(kakat);
        Isdead = true;
        Instantiate(desthEffect, player.transform.position, Quaternion.identity);
        if(SuperPowerSelect.isvecowned == true)
        {
            Instantiate(defvec, player.transform.position, Quaternion.identity);
        }
        Destroy(playerG, 0.001f);

    }
}
