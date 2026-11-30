using UnityEngine;

[DefaultExecutionOrder(10000)]   // ← después de Cinemachine
public class Parallax : MonoBehaviour
{
    //Ritmo de seguimiento, que tan rapido nos sigue la camara
    [SerializeField] float moveX = 0.5f;
    [SerializeField] float moveY = 1f;

    //Referencia a la camara
    Transform cam;

    //Ultima posicion de la camara
    Vector3 lastCameraPosition;

    void Start()
    {
        cam = Camera.main.transform; //Referencia a la camara, alteranativamente a la cinemachine de Camara2D
        lastCameraPosition = cam.position;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCameraPosition;
        transform.position += new Vector3(delta.x * moveX,
                                          delta.y * moveY, 0f);
        lastCameraPosition = cam.position;
    }

}
