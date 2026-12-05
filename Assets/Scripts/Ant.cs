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

    private int fruitsEaten = 0;

    protected override void Awake()
    {

        antSprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();


        if( antSprite == null || rb == null || !digCollider  || !smellCollider) { Debug.Log("One or more assets could not be referenced by" + this.gameObject.name); return; }


        smellCollider.radius = smellRange;

        base.Awake();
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

        sensor.AddObservation((Vector2)transform.position); // 1-2: Ant position

        Vector2 fruitPos = SmellForFruit();
        if (fruitPos == new Vector2(-999, -999)) // 3: Ant distance from fruit
        {
            AddReward(-.0001f);
            sensor.AddObservation(-1);
            //sensor.AddObservation(0f);
        }
        else
        {
            float distance = Vector2.Distance(fruitPos,transform.position);

            sensor.AddObservation(distance);
            print(distance);
            // sensor.AddObservation(1f); // Fruit detected

            float normalizedDistance = Mathf.Clamp01(distance / smellRange);

            float reward = 0.0001f * (1f - normalizedDistance);

            AddReward(reward);
        }
        
        sensor.AddObservation(CheckWall() == null ? 0 : 1); // 4: If facing a wall (boolean)

        //base.CollectObservations(sensor);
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
        filter.useTriggers = true;

        smellCollider.Overlap(filter, colliders);

        if (colliders.Count <= 0) return new Vector2(-999, -999);
        else { print("Smellin it");  return colliders[0].transform.position; }

    }

    public void EatFruit()
    {
        fruitsEaten++;
        AddReward(1f);
    }

    public void SetFinalScore(int totalFruit, int totalFruitEaten, int totalAnts)
    {
        if (totalFruitEaten / totalFruit >= 1) SetReward(1 - (fruitsEaten / (float)totalFruit < 1 / (float)totalAnts ? 1 : 0)); // Ant is punished if its total contribution is too low even if all food is found
        else SetReward(-1 + (1.5f * (fruitsEaten / (float)totalFruit))); // Ant is rewarded based on its contribution relative to the total amount of food on the map
        EndEpisode();
    }

}
