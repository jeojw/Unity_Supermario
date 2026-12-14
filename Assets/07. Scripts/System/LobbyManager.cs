using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    [SerializeField]
    private RectTransform Cursor;
    [SerializeField]
    private RectTransform[] SelectList;
    private int _selected;

    void Start()
    {
        Cursor.anchoredPosition = new Vector3(-197f, -84f, 0f);
        _selected = 0;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("scLoading");
    }

    public void SetSettings()
    {

    }

    public void GetRecords()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow))
        {
            _selected = (_selected + 1) % SelectList.Length;
           
        }
        else if (Input.GetKeyDown(KeyCode.W) ||
                 Input.GetKeyDown(KeyCode.UpArrow))
        {
            _selected = (_selected - 1 + SelectList.Length) % SelectList.Length;
        }

        Cursor.anchoredPosition = new Vector2(Cursor.anchoredPosition.x, SelectList[_selected].anchoredPosition.y);

        if (Input.GetKeyDown(KeyCode.Return))
        {
            switch (_selected)
            {
                case 0:
                    StartGame();
                    break;
                case 1:
                    SetSettings();
                    break;
                case 2:
                    GetRecords();
                    break;
            }
        }
    }
}
