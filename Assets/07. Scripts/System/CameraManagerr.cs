using UnityEngine;
using static UnityEditor.PlayerSettings;

public class CameraManager : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    private float smooth = 0.1f;
    private Vector3 adjustCamPos;

    private Camera mainCam;

    private float _minCamLimit;
    private float _maxCamLimit;
    private float _mainCamHeight;
    private float _mainCamWidth;

    private BoxCollider2D leftWall;

    private void Awake()
    {
        mainCam = Camera.main;
        _mainCamHeight = mainCam.orthographicSize * 2f;
        _mainCamWidth = _mainCamHeight * mainCam.aspect;
        leftWall = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        _minCamLimit = 0;
        _maxCamLimit = 100f;

        leftWall.size = new Vector2(_mainCamWidth * 0.05f, _mainCamHeight);
        leftWall.offset = new Vector2(-(_mainCamWidth * 0.5f + leftWall.size.x * 0.5f), 0f);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        if (target.position.x >= transform.position.x)
        {
            transform.position = new Vector3(target.position.x, transform.position.y, -10);
        }
    }
}
