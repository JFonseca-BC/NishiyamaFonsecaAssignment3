using System;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MyButton : MonoBehaviour, IPointerClickHandler // Gives access to handle clicks
{
    public Action<string> callback; // Create a callback function
    public TMP_Text text; // Get access to text component of the button
    public void OnPointerClick(PointerEventData eventData)
    {
        // if (callback != null)
        // {
        //     callback.Invoke(text.text);
        // }
        
        // calls callback function and passes back string in the text component of the button IF the callback is not null
        callback?.Invoke(text.text); // This is a shorthand for the above if statement
    }

    public void SetText(string s)
    {
        text.SetText(s);
    }
}
