using System;
using UnityEngine;

public class Fruit : MonoBehaviour
{

    public event Action<Fruit> FruitEaten;

    private void OnTriggerEnter2D(Collider2D collider)
    {

        if (collider.CompareTag("Ant"))
        {

            Debug.Log("Fruit eaten:" + collider.gameObject.name);

            Ant ant = collider.gameObject.GetComponent<Ant>();
            ant.EatFruit();
            FruitEaten?.Invoke(this);
        }
    }
}
