using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SuperPowerSelect : MonoBehaviour
{
    public Image icon1;
    public Image icon2;
    public Image icon3;

    public Text desc1;
    public Text desc2;
    public Text desc3;

    public Sprite[] sprite;
    public static int SuperPower;

    public int maxint;

    public static bool isvecowned = false;

    int r;
    int rr;
    int rrr;

    public static bool IsStart;

    // Start is called before the first frame update
    void Start()
    {

    



    }

    // Update is called once per frame
    void Update()
    {

    }

    public void select1()
    {
        SuperPower = r;
        select();
    }

    public void select2()
    {
        SuperPower = rr;
        select();
    }

    public void select3()
    {
        SuperPower = rrr;
        select();
    }

    void select()
    {
        Disable();
        IsStart = false;

        if(SuperPower == 1)
        {
            helf.fullhelf += 6;
            helf.Helf = helf.fullhelf;
        }
        else if(SuperPower == 2)
        {
            PlayerMovement.damage += 7;
        }
        else if (SuperPower == 3)
        {
            PlayerMovement.speed = 0.05f;
        }
        else if (SuperPower == 4)
        {
            isvecowned = true;
        }
        else if (SuperPower == 5)
        {
            shooting.FullAmmo += 40;
            shooting.Ammo = shooting.FullAmmo;
        }
        else if (SuperPower == 6)
        {
            Enemy.scoreAmount += 0.3f;
        }
        else if (SuperPower == 7)
        {
            shooting.selectedWeapon = 4;
        }
        else if (SuperPower == 8)
        {
            PlayerMovement.speed = 0.005f;
            helf.fullhelf += 10;
            helf.Helf = helf.fullhelf;
            shooting.FullAmmo += 30;
            PlayerMovement.damage += 4;
            shooting.Ammo = shooting.FullAmmo;
            helf.Helf = helf.fullhelf;
        }
    }

    string GetDescription(int id)
    {
        switch (id)
        {
            case 1: return "Health +6";
            case 2: return "Damage +7";
            case 3: return "Speed +0.05";
            case 4: return "Unlock Content";
            case 5: return "Max Ammo +40";
            case 6: return "Score Multiplier +0.3";
            case 7: return "Unlock Uzi";
            case 8: return "Ultimate Boost";
            default: return "";
        }
    }

    public void Enable()
    {
        gameObject.SetActive(true);

        r = Random.Range(1, maxint);
        rr = Random.Range(1, maxint);
        rrr = Random.Range(1, maxint);

        while (r == rr)
        {
            r = Random.Range(1, maxint);
            rr = Random.Range(1, maxint);
            rrr = Random.Range(1, maxint);
        }

        while (rr == rrr)
        {
            r = Random.Range(1, maxint);
            rr = Random.Range(1, maxint);
            rrr = Random.Range(1, maxint);
        }

        while (rrr == r)
        {
            r = Random.Range(1, maxint);
            rr = Random.Range(1, maxint);
            rrr = Random.Range(1, maxint);
        }

        if (r >= 1 && r <= 8)
        {
            icon1.sprite = sprite[r - 1];
            if (desc1 != null) desc1.text = GetDescription(r);
        }

        if (rr >= 1 && rr <= 8)
        {
            icon2.sprite = sprite[rr - 1];
            if (desc2 != null) desc2.text = GetDescription(rr);
        }

        if (rrr >= 1 && rrr <= 8)
        {
            icon3.sprite = sprite[rrr - 1];
            if (desc3 != null) desc3.text = GetDescription(rrr);
        }
    }

    public void Disable()
    {
        GameObject Startselect = GameObject.Find("sTARTsELECT");
        Startselect.SetActive(false);
    }
}
