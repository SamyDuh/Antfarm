using UnityEngine;

public class Fruit : MonoBehaviour
{

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Ant"))
        {
            Ant ant = collider.gameObject.GetComponent<Ant>();
            ant.EatFruit();
        }
    }
}
