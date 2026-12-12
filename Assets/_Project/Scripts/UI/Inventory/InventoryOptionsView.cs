using System;
using UnityEngine;
using UnityEngine.UIElements;

internal sealed class InventoryOptionsView
{
    private const string VolumePreference = "Ravenfall.MasterVolume";
    private readonly Label volume;
    private readonly Button backButton;
    private readonly Action back;
    private bool backSelected;

    public InventoryOptionsView(VisualElement root, Action back, Func<bool> ownsInput)
    {
        this.back = back;
        volume = root.Q<Label>("volume");
        backButton = root.Q<Button>("options-back");
        backButton.clicked += () => { if (ownsInput()) back(); };
        root.Q<Button>("quieter").clicked += () => { if (ownsInput()) Adjust(-1); };
        root.Q<Button>("louder").clicked += () => { if (ownsInput()) Adjust(1); };
    }

    public static void RestoreVolume()
    {
        if (PlayerPrefs.HasKey(VolumePreference))
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePreference));
    }

    public void Open()
    {
        backSelected = false;
        Refresh();
    }

    public void Move(Vector2Int direction)
    {
        if (direction.y != 0) backSelected = direction.y < 0;
        else if (!backSelected) { Adjust(direction.x); return; }
        Refresh();
    }

    public void Confirm()
    {
        if (backSelected) back();
    }

    private void Adjust(int step)
    {
        int level = Mathf.Clamp(Mathf.RoundToInt(AudioListener.volume * 10) + step, 0, 10);
        AudioListener.volume = level / 10f;
        PlayerPrefs.SetFloat(VolumePreference, AudioListener.volume);
        Refresh();
    }

    private void Refresh()
    {
        volume.text = $"{Mathf.RoundToInt(AudioListener.volume * 100)}%";
        volume.EnableInClassList("active", !backSelected);
        backButton.EnableInClassList("active", backSelected);
    }
}
