using NUnit.Framework;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Collections.Generic;
using UnityEngine;

public class Ant : Agent    
{

    [Tooltip("Rate at which an ant moves")] [SerializeField] float moveSpeed = 5.0f;
    [Tooltip("Rate at which an ant digs through blocked tiles")] [SerializeField] float digSpeed = 1.0f;
    [Tooltip("Range at which an ant can read nearby tile information")][SerializeField] int visionRange = 4;
    [Tooltip("Range at which an ant can detect nearby food")][SerializeField] int smellRange = 10;

    private Vector2 velocity;

    private SpriteRenderer antSprite;
    private Rigidbody2D rb;

    private void Start()
    {
        antSprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        if( antSprite == null || rb == null ) { Debug.Log("One or more assets could not be referenced by" + this.gameObject.name); return; }
    }

    public override void OnEpisodeBegin()
    {
        base.OnEpisodeBegin();
    }

    public override void CollectObservations(VectorSensor sensor)
    {

        //List<Tile> surroundings = CheckSurroundings();

        sensor.AddObservation(transform.position);

        //sensor.AddObservation(surroundings);

        base.CollectObservations(sensor);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {

        float movementX = actions.ContinuousActions[0];
        float movementY = actions.ContinuousActions[1];

        Vector2 movement = new Vector2 (movementX, movementY).normalized * moveSpeed;
        rb.linearVelocity = movement;

    }

    private List<Tile> CheckSurroundings()
    {
        return new List<Tile>();
    }

    // Changes the face direction of ant depending on its current velocity
    private void SetDirection()
    {
        if (velocity == null) return;


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }


}
