using NUnit.Framework;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Ant : Agent    
{

    [Header("Ant Parameters")]
    [Tooltip("Rate at which an ant moves")] [SerializeField] float moveSpeed = 5.0f;
    [Tooltip("Rate at which an ant digs through blocked tiles")] [SerializeField] float digSpeed = 1.0f;
    [Tooltip("Range at which an ant can read nearby tile information")][SerializeField] int visionRange = 4;
    [Tooltip("Range at which an ant can detect nearby food")][SerializeField] int smellRange = 3;


    [Header("Object References")]
    [SerializeField] BoxCollider2D digCollider;
    [SerializeField] CircleCollider2D smellCollider;


    private Vector2 velocity;

    private SpriteRenderer antSprite;
    private Rigidbody2D rb;

    private Vector2 direction;

    private void Start()
    {

        antSprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();


        if( antSprite == null || rb == null || !digCollider  || !smellCollider) { Debug.Log("One or more assets could not be referenced by" + this.gameObject.name); return; }


        smellCollider.radius = smellRange;

    }


    public void Update()
    {
        
        if (direction == null) return;

        Vector2 newDir = direction;

        if (direction.x > 0) newDir.x = 1;
        else if (direction.x < 0) newDir.x = -1;
        else newDir.x = 0;

        if (direction.y > 0) newDir.y = 1;
        else if (direction.y < 0) newDir.y = -1;
        else newDir.y = 0;

        switch((newDir.x,newDir.y))
        {
            case (0, 1):
                transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                break;
            case (0, -1):
                transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            case (1, 0):
                transform.rotation = Quaternion.Euler(0f, 0f, 270f);
                break;
            case (-1,0):
                transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            default:
                break;
        }
    }

    public override void OnEpisodeBegin()
    {
        base.OnEpisodeBegin();
    }

    public override void CollectObservations(VectorSensor sensor)
    {

        //List<Tile> surroundings = CheckSurroundings();

        sensor.AddObservation(transform.position); // 1-3: Ant position

        sensor.AddObservation(SmellForFruit()); // 4-6: Fruit position
        
        sensor.AddObservation(CheckWall() == null ? 0 : 1); // 7: If facing a wall (boolean)

        //sensor.AddObservation(surroundings);

        base.CollectObservations(sensor);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {

        float movementX = actions.ContinuousActions[0];
        float movementY = actions.ContinuousActions[1];

        bool breakButton = actions.DiscreteActions[0] == 1 ? true : false;

        if (Mathf.Abs(movementX) > Mathf.Abs(movementY)) movementY = 0;
        else movementX = 0;

        direction = new Vector2(movementX, movementY).normalized;

        Vector2 movement = direction * moveSpeed;
        rb.linearVelocity = movement;

        if (breakButton) BreakWall();


    }


    private void BreakWall()
    {

        Collider2D hit;
        if ((hit = CheckWall()) == null) return;   

        Tilemap destructableTilemap = hit.gameObject.GetComponent<Tilemap>();

        destructableTilemap.SetTile(destructableTilemap.WorldToCell(digCollider.transform.position), null);

    }

    private Collider2D CheckWall()
    {
        ContactFilter2D filter = new ContactFilter2D();
        List<Collider2D> colliders = new List<Collider2D>();

        filter.SetLayerMask(LayerMask.GetMask("DestructableWall"));


        digCollider.Overlap(filter, colliders);

        if (colliders.Count <= 0) return null;
        else return colliders[0];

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

    private Vector2 SmellForFruit()
    {

        ContactFilter2D filter = new ContactFilter2D();
        List<Collider2D> colliders = new List<Collider2D>();

        filter.SetLayerMask(LayerMask.GetMask("Fruit"));

        smellCollider.Overlap(filter, colliders);

        if (colliders.Count <= 0) return Vector2.zero;
        else return colliders[0].transform.position;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }


}
