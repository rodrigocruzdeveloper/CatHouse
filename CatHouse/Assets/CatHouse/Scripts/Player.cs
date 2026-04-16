using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float speed;

    [Header("RayCast Settings")]
    [SerializeField] private Camera _camera;

    private Vector3 target;
    private Ray ray;
    private RaycastHit hit;

    void Update()
    {
        RayCastInput();
        OnMove();
    }

    private void OnMove()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.LookAt(target);
    }

    private void RayCastInput()
    {
        if (Input.GetButton("Fire1"))
        {
            ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject.tag == "Ground")
                {
                    target = hit.point;
                }
            }
        }
        else
        {
            target = transform.position;
        }
    }

}
