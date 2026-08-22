using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Menu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI currencyUI;
    [SerializeField] Animator anim;
    [SerializeField] GameObject SongMenu;

    private bool isMenuOpen = false;
    private bool areSongsOpen = false;

    public void ToggleSongChoice()
    {
        areSongsOpen = !areSongsOpen;
        SongMenu.SetActive(areSongsOpen);
    }

    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        anim.SetBool("MenuOpen", isMenuOpen);
    }

    private void OnGUI()
    {
        currencyUI.text = "$" + LevelManager.main.currency.ToString();
    }

    public void SetSelected()
    {
        MenuHovering.main.SetHovering();
    }
}
