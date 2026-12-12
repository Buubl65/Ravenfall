using UnityEngine;

[CreateAssetMenu(menuName = "Game/Document")]
public class DocumentData : ScriptableObject
{
    [System.Serializable]
    public class Page
    {
        [TextArea(3, 10)] public string Text;
        public Sprite Image;
        public string ImageCaption;
        public bool ChangeColor;
        public Color ImageColor = Color.white;
    }

    [SerializeField] private string title;
    public string Title => string.IsNullOrWhiteSpace(title) ? name : title;

    public Sprite Image;
    public bool ShowImageOnRead = true;
    public bool ShowPageCount = true;
    public AudioClip ShowClip;
    public AudioClip PageClip;
    public AudioClip CloseClip;
    public Page[] Pages;
}
