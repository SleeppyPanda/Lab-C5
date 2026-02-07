using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public float pushSpeed = 3.0f;
    public Vector3 pushDirection = Vector3.forward;
    private void OnTriggerStay(Collider other)
    {
        CharacterController controller = other.GetComponent<CharacterController>();

        if (controller != null)
        {
            Vector3 move = pushDirection.normalized * pushSpeed * Time.deltaTime;
            controller.Move(move);
        }
    }
}