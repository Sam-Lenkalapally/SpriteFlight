using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

/* Class: ConformationOfDestructiveAction
 * Original Author: Zev S.
 * Contributers: [Your Name]
 * Created: 11/27/24
 * Last Modified: 12/2/2024
 * 
 * Purpose: Creates a CODA popup
 */

public class ConformationOfDestructiveAction : MonoBehaviour
{
    /// <summary>
    /// Action that happens when user selects yes/comfirm on coda
    /// </summary>
    public Action OnComfirm;

    [Tooltip("Message displayed on popuo")]
    [SerializeField] TextMeshProUGUI MessageDisplay;
    
    /// <summary>
    /// Creates CODA 
    /// </summary>
    /// <param name="message">Message to say in CODA</param>
    /// <param name="onComfirm">Action to take on conformation</param>
    public void Initilize(string message, Action onComfirm)
    {
        MessageDisplay.text = message;
        OnComfirm = onComfirm;
    }

    /// <summary>
    /// Runs action if conform is selected.
    /// </summary>
    public void Yes()
    {
        OnComfirm.Invoke();
    }

    /// <summary>
    /// Closes popup with no action taken
    /// </summary>
    public void No()
    {
        Destroy(gameObject);
    }
}
