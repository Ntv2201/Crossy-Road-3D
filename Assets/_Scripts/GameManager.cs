using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Game Object")]
    [SerializeField] private Transform character;
    [SerializeField] private Transform characterModel;
    [SerializeField] private Transform terrainHolder;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;

    [Header("Terrain Objects")]
    [SerializeField] private Grass grassPrefab;
    [SerializeField] private Road roadPrefab;

    [Header("Game Parameters")]
    [SerializeField] private float moveDuration = 0.2f;
    [SerializeField] private int spawnDistance = 20;

    enum GameState
    {
        Ready, Moving, Dead
    }
    private GameState gameState;
    private Vector2Int characterPos;
    private int spawnLocation;
    private List<(float terrainHeight, HashSet<int> location)> obstacles = new();
    private int score = 0;

    private void Awake()
    {
        // initialize all the starting state
        NewLevel();

    }
    private void Update()
    {
        if(gameState == GameState.Dead && Keyboard.current.spaceKey.wasPressedThisFrame) NewLevel();

        HandleMove();
        CameraFollow();

    }

    private void NewLevel()
    {
        gameState = GameState.Ready;

        // reset char position
        characterPos = new Vector2Int(0, -1);
        character.position = new Vector3(0, 0.2f, -1);
        character.GetComponent<Character>().Reset();

        // reset the score
        score = 0;
        scoreText.text = "0";

        // Remove all terrain
        obstacles.Clear();
        foreach(Transform child in terrainHolder)
        {
            Destroy(child.gameObject);
        }
        
        // reset level and regenerate
        spawnLocation = 0;
        for(int i = 0; i < spawnDistance; i++)
        {
            SpawnObstacles();
        }
    }

    private bool InStartArea(Vector2Int location)
    {
        // move anywhere in the starting region is allowed
        if((location.y > -5 && location.y < 0) && (location.x > -6 && location.x < 6))
        {
            return true;
        }
        return false;
    }

    private void SpawnObstacles()
    {
        // spawn the road at 50%, the further we get (at 250), the road probability increase
        float roadProbability = Mathf.Lerp(0.5f, 0.9f, spawnLocation / 250f);

        if(Random.value < roadProbability)
        {
            // create grass with terrain height of 0.1 
            Road road = Instantiate(roadPrefab, terrainHolder);
            obstacles.Add((0.1f, road.Init(spawnLocation)));
        }
        else
        {
            // create grass with terrain height of 0.2
            Grass grass = Instantiate(grassPrefab, terrainHolder);
            obstacles.Add((0.2f, grass.Init(spawnLocation)));
        }

        // update the next free location
        spawnLocation++;
    }

    private void HandleMove()
    {
        // detect Arrow key press
        if(gameState == GameState.Ready)
        {
            Vector2Int moveDirection = Vector2Int.zero;
            
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                character.localRotation = Quaternion.identity;
                moveDirection.y = 1;
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                character.localRotation = Quaternion.Euler(0, 180, 0);
                moveDirection.y = -1;
            }
            else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            {
                character.localRotation = Quaternion.Euler(0, -90, 0);
                moveDirection.x = -1;
            }
            else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            {
                character.localRotation = Quaternion.Euler(0, 90, 0);
                moveDirection.x = 1;
            }

            // if the player wants to move
            if(moveDirection != Vector2.zero)
            {
                Vector2Int destination = characterPos + moveDirection;

                // In the Start Area, there are no obstacles so player can move anywhere
                if (InStartArea(destination) || (destination.y >= 0) && !obstacles[destination.y].location.Contains(destination.x))
                {
                    // update player position on the grid map
                    characterPos = destination; 

                    // call the Coroutine to move the player
                    StartCoroutine(MoveCharacterRoutine());

                    // update score if necessary
                    if((destination.y + 1) > score)
                    {
                        score = destination.y + 1;
                        scoreText.text = score.ToString();
                    }
                }

                // spawn new Obstacle if necessary
                while(obstacles.Count < (characterPos.y + spawnDistance))
                {
                    SpawnObstacles();
                }
            }
        }
    }

    private void CameraFollow()
    {
        // camera follow at (+2, 4, -3)
        Vector3 cameraPosition = new Vector3(character.position.x + 2, 4, character.position.z - 3);
        
        // limit camera area, only follow in Y Axis
        cameraPosition.x = Mathf.Clamp(cameraPosition.x, -1, 5);


        Camera.main.transform.position = cameraPosition;
    }

    private IEnumerator MoveCharacterRoutine()
    {
        gameState = GameState.Moving;

        float elapsedTime = 0;

        // the yHeight changes if we're on grass or road
        float yHeight = 0.2f;
        if(characterPos.y >= 0)
        {
            yHeight = obstacles[characterPos.y].terrainHeight;
        }

        Vector3 startPos = character.position;
        Vector3 endPos = new (characterPos.x, yHeight, characterPos.y);

        Quaternion startRotation = characterModel.localRotation;

        while(elapsedTime < moveDuration)
        {
            // update the elapsed time 
            elapsedTime += Time.deltaTime;

            // the animation length
            float percent = elapsedTime / moveDuration;

            // update the player position
            Vector3 newPos = Vector3.Lerp(startPos, endPos, percent);
            //make the character jump in an arc
            newPos.y = yHeight + (0.5f * Mathf.Sin(Mathf.PI * percent));
            character.position = newPos;

            //update model rotation
            Vector3 rotation = characterModel.localRotation.eulerAngles;
            characterModel.localRotation = Quaternion.Euler(-5f * Mathf.PI * Mathf.Cos(Mathf.PI * percent), rotation.y, rotation.z);

            yield return null;
        }
        // ensure the player at the end
        character.position = endPos;
        characterModel.localRotation = startRotation;

        // Need to check we're still moving at the end
        // if dead, we don't want to go back to ready

        if(gameState == GameState.Moving)
        {
            gameState = GameState.Ready;
        }
    }

    public void PlayerCollision()
    {
        // when we collide, we'll simply update the game state
        gameState = GameState.Dead;
    }
    

}
