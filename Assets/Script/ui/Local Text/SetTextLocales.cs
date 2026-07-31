using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class SetTextLocales : MonoBehaviour
{
    public int languageID = 0;
    public void SwitchLanguage()
    {
        StartCoroutine(SetLocales());
    }

    IEnumerator SetLocales()
    {
        // Set the text of the UI element based on the selected language
        // You can use a localization system or a dictionary to get the appropriate text
        // For example:
        // string localizedText = LocalizationManager.GetLocalizedText(languageID, "YourTextKey");
        // GetComponent<Text>().text = localizedText;

        yield return LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[languageID];
    }
}
