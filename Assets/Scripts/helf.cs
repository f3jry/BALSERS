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

    private Color originalBarColor;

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
            originalBarColor = helthBar.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Isdead == true)
        {
            if (deathscreen != null) deathscreen.gameObject.SetActive(true);
        }
        else
        {
            if (deathscreen != null) deathscreen.gameObject.SetActive(false);
        }

        if (helthBar != null)
        {
            helthBar.fillAmount = Helf / fullhelf;

            // Pulsing red alert when health is at or below 25%
            if (Helf / fullhelf <= 0.25f && Helf > 0)
            {
                float pulse = Mathf.PingPong(Time.unscaledTime * 4f, 1f);
                helthBar.color = Color.Lerp(originalBarColor, Color.red, pulse);
            }
            else
            {
                helthBar.color = originalBarColor;
            }
        }

        if (helfText != null)
        {
            helfText.text = Mathf.CeilToInt(Helf) + " / " + Mathf.CeilToInt(fullhelf);
        }

        if (Helf <= 0)
        {
            if (kakat == false)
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
        if (SuperPowerSelect.isvecowned == true)
        {
            Instantiate(defvec, player.transform.position, Quaternion.identity);
        }
        Destroy(playerG, 0.001f);

    }
}
