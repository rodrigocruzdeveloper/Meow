using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed;
    [SerializeField] private float leftLimit;
    [SerializeField] private float rightLimit;
    [SerializeField] private float topLimit;
    [SerializeField] private float bottomLimit;

    private void Update()
    {
        if (player == null) return;

        Vector3 target = new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z);

        if(transform.position.x < leftLimit || transform.position.x > rightLimit)
        {
            return;
        }

        transform.position = Vector3.Lerp(transform.position, target, speed * Time.deltaTime);

    }


}
