using UnityEngine;
using static UnityEditor.PlayerSettings;

public class CameraUpdate : MonoBehaviour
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
    public float MainCamWidth
    {
        get { return _mainCamWidth; }
    }

    private void Awake()
    {
        mainCam = Camera.main;
        _mainCamHeight = mainCam.orthographicSize * 2f;
        _mainCamWidth = _mainCamHeight * mainCam.aspect;
    }

    void Start()
    {
        _minCamLimit = 0;
        _maxCamLimit = 100f;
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
