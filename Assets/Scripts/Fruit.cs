using System;
using UnityEngine;

public class Fruit : MonoBehaviour
{

    public event Action<Fruit> FruitEaten;

    private void OnTriggerEnter2D(Collider2D collider)
    {

        print("HELLO IM COLLIDED");


        if (collider.CompareTag("Ant"))
        {
            Ant ant = collider.gameObject.GetComponent<Ant>();
            ant.EatFruit();
            FruitEaten?.Invoke(this);
        }
    }
}
