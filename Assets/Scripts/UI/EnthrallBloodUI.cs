using UnityEngine;

public class EnthrallBloodUI : BloodUI
{
    protected override void Awake()
    {
        MAX_BLOOD = 75;
    }

    protected override void OnDisable() { }

    public void UpdateBloodNumber(int newBlood)
    {
        targetBloodAmount = newBlood;
        //Play SFX / VFX
        //Display floating text for amount gained / lost

        int bloodChange = targetBloodAmount - displayedBloodAmount;

        Color textColour = Color.softGreen;

        string textPre = "+";

        if (bloodChange < 0)
        {
            textColour = Color.crimson;
            textPre = "";
        }

        TextBarkManager.SpawnBark(
            barkSpawnPoint.position,
            Vector2.down,
            textPre + bloodChange.ToString(),
            textColour,
            TextBarkSize.small
        );
    }
}
