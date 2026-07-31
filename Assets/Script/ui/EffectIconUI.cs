using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EffectIconUI : MonoBehaviour
{
    public Image effectImage;
    public TextMeshProUGUI durationText;
    public TextMeshProUGUI stackText;
    public BaseEffectSO effect;
    public void InitializeIcon(BaseEffectSO incomeEffect)
    {
        effect = incomeEffect;
        effectImage.sprite = effect.effectTexture;
        durationText.text = effect.GetDurationTimeInString();
        stackText.text = effect.GetStackCountInString();
        if (effect.isPermanent)
        {
            durationText.gameObject.SetActive(false);
        }
        if(!effect.isStackable)
        {
            stackText.gameObject.SetActive(false);
            
        }
    }
    public void UpdateBuffIcon()
    {
        durationText.text = effect.GetDurationTimeInString();
        stackText.text = effect.GetStackCountInString();
    }
    
    public bool IsSameEffect(BaseEffectSO incomeEffect)
    {
        return effect.IsSameEffect(incomeEffect);
    }
}
