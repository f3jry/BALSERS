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

    bool kakat = false;

    public GameObject defvec;
    public static bool Isdead;

    private Color originalBarColor;
    private Color originalTextColor;

    // Start is called before the first frame update
    void Start()
    {
        fullhelf = 15;
        Helf = fullhelf;
        Isdead = false;
        kakat = false;
        SuperPowerSelect.isvecowned = false;

        if (helthBar != null) originalBarColor = helthBar.color;
        if (helfText != null) originalTextColor = helfText.color;
    }

    // Update is called once per frame
    void Update()
    {
        if(Isdead == true)
        {
            deathscreen.gameObject.SetActive(true);
        }
        else
        {
            deathscreen.gameObject.SetActive(false);
        }

        float fill = Helf / fullhelf;
        helthBar.fillAmount = fill;

        helfText.text = Mathf.Max(0, Mathf.CeilToInt(Helf)) + " / " + Mathf.CeilToInt(fullhelf);

        // Low health pulsing alert (below 25%)
        if (fill <= 0.25f && !Isdead)
        {
            float lerp = Mathf.PingPong(Time.unscaledTime * 2f, 1f);
            if (helthBar != null) helthBar.color = Color.Lerp(originalBarColor, Color.red, lerp);
            if (helfText != null) helfText.color = Color.Lerp(originalTextColor, Color.red, lerp);
        }
        else
        {
            if (helthBar != null) helthBar.color = originalBarColor;
            if (helfText != null) helfText.color = originalTextColor;
        }

        if(Helf <= 0)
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
