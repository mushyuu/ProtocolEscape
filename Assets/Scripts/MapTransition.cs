using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundary;
    [SerializeField] float cameraSize = 3f;
    CinemachineConfiner2D confiner;
    CinemachineCamera vCam;
    [SerializeField] Direction direction;
    [SerializeField] float additivePos = 2f;

    enum Direction { Up, Down, Left, Right }   

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
        vCam = FindFirstObjectByType<CinemachineCamera>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            confiner.BoundingShape2D = mapBoundary;
            vCam.Lens.OrthographicSize = cameraSize;
            UpdatePlayerPosition(collision.gameObject);
        }
    }

    private void UpdatePlayerPosition(GameObject player)
    { 
        Vector3 newPos = player.transform.position;
        
        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivePos;
                break;
            case Direction.Down:
                newPos.y -= additivePos;
                break;
            case Direction.Left:
                newPos.x -= additivePos;
                break;
            case Direction.Right:
                newPos.x += additivePos;
                break;
        }

        player.transform.position = newPos;

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.StopMovement();
        }
    }
}
