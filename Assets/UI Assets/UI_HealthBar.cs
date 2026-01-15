using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

/* Class: UI_Healthbar
 * Original Author: Zev S.
 * Contributers: [Your Name]
 * Created: 11/27/24
 * Last Modified: 12/5/2025
 * 
 * Purpose: Displays health of a character as zelda style items.
 * Expects to have another script keep track of health values.
 */

public class UI_HealthBar : MonoBehaviour
{
    [SerializeField] RectTransform HealthArea;
    [SerializeField] GameObject HealthPrefab;

    [Tooltip("Color health show when on")]
    [SerializeField] Color OnColor;
    [Tooltip("Color health shows when of, transparent by default.")]
    [SerializeField] Color OffColor;

    /// <summary>
    /// Current health of bar
    /// </summary>
    int health;

    /// <summary>
    /// Internal max health, must start at 0
    /// </summary>
    int maxHealth = 0;
    
    /// <summary>
    /// Initializes health bar with, should be called at start of game before SetHealth
    /// </summary>
    /// <param name="value">Max health</param>
    public void SetMaxHealth(int value)
    {
        //Adds more health
        if(value > maxHealth)
        {
            for(int i = 0; i<value-maxHealth; i++)
            {
                SpawnHealth();
            }
        }
        else if(value<maxHealth)
        {
           for (int i = maxHealth-1;i> value; i--)
            {
                Destroy(HealthArea.GetChild(i));
            }
        }
        maxHealth = value;

    }

    /// <summary>
    /// Creates health notches. Called by SpawnMaxHeatlth
    /// </summary>
    void SpawnHealth()
    {
        Instantiate(HealthPrefab, HealthArea);
        
    }

    /// <summary>
    /// Sets health to value. 
    /// </summary>
    /// <param name="value"></param>
    /// <exception cref="WarningException"></exception>
    public void SetHealth(int value) 
    {
        if(value > maxHealth)
        {
            throw new WarningException("Setting health to value over maximum");
        }
        
        //Heal Code
        if (health < value)
        {
            for (int i = health; i < value; i++)
            {
                HealthArea.GetChild(i).GetComponent<Image>().color = OnColor;
            }
        }
        else
        {
            for (int i = health-1; i >= value; i--)
            {
                HealthArea.GetChild(i).GetComponent<Image>().color = OffColor;

            }
        }
        health = value;
    }
}
