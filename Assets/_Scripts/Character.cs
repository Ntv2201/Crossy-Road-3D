using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject character;

    private void OnCollisionEnter(Collision collision)
    {
        // Only collide with vehicle if we're not ready done so
        if (collision.gameObject.CompareTag("Vehicle") && character.activeSelf)
        {
            // hide the character model
            character.SetActive(false);

            // tell the game manager we've collided
            gameManager.PlayerCollision();
        }
    }

    public void Reset()
    {
        // re-enable character
        character.SetActive(true);
    }

}
