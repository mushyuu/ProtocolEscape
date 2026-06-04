using UnityEngine;

public class NoteObject : MonoBehaviour
{
    [TextArea(3, 10)]
    public string noteContent;
    private NoteUIController noteUIController;

    private void Awake()
    {
        noteUIController = FindFirstObjectByType<NoteUIController>();
    }

    public void ToggleNote()
    {
        noteUIController.OpenNote(noteContent);
    }
}
