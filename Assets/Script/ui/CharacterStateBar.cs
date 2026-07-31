using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using Unity.VisualScripting;

public class CharacterStateBar : MonoBehaviour
{
    
    public TextMeshProUGUI NameText;
    public Image HpFillImage;
    public Image HpDelayImage;

    public float delaySpeed= 0.25f;
    public float delayTime = 0.2f;

    public float targetRatio;

    public bool isHealing;
    public bool isDamaging;

    public Color hurtColor;
    public Color healColor;
    private void Awake()
    {
        if (delaySpeed <= 0)
        {
            delaySpeed = 1;
        }

    }
    public void ResetCharacterBar(Character character)
    {
        HpFillImage.fillAmount = 1;
        HpDelayImage.fillAmount = 1;
        NameText.text = character.characterName;
    }
    public void SetCharacterStateBar(Character character, bool isHeal)
    {
        NameText.text = character.characterName;

        targetRatio = character.currentHp / character.maxHp;
        if (targetRatio >= 0.7)
        {
            HpFillImage.color = Color.green;
        }
        else if (targetRatio >= 0.3)
        {
            HpFillImage.color = Color.yellow;
        }
        else
        {
            HpFillImage.color = Color.red;
        }
        if (isHeal == false)
        {
            if (isHealing)
            {
                HpDelayImage.fillAmount = targetRatio;
                return;
            }
            isDamaging = true;
            HpDelayImage.color = hurtColor;
            HpFillImage.fillAmount = targetRatio;
            StartCoroutine(SetBarDamage());
        }
        else
        {
            if (isDamaging)
            {
                HpFillImage.fillAmount = targetRatio;
                return;
            }
            isHealing = true;
            HpDelayImage.color = healColor;
            HpDelayImage.fillAmount = targetRatio;
            StartCoroutine(SetBarHeal());
        }
    }
    public IEnumerator SetBarHeal()
    {
        yield return new WaitForSeconds(delayTime);

        Color color = Color.yellow;

        float startRatio = HpFillImage.fillAmount;
        for (float i = 0;i<delaySpeed; i+=Time.deltaTime)
        {
            HpFillImage.fillAmount = Mathf.Lerp(startRatio, targetRatio, i / delaySpeed);
            yield return null;
        }
        HpFillImage.fillAmount = HpDelayImage.fillAmount;
        isHealing = false;
    }
    public IEnumerator SetBarDamage()
    {
        yield return new WaitForSeconds(delayTime);
        float startRatio = HpDelayImage.fillAmount;
        for (float i = 0; i < delaySpeed; i += Time.deltaTime)
        {
            HpDelayImage.fillAmount = Mathf.Lerp(startRatio, targetRatio, i / delaySpeed);
            yield return null;
        }
        HpDelayImage.fillAmount = HpFillImage.fillAmount;
        isDamaging = false;
    }
}