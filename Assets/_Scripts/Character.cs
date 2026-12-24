using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject character;
    [SerializeField] private ParticleSystem deathParticle;

    private void OnCollisionEnter(Collision collision)
    {
        // Only collide with vehicle if we're not ready done so
        if (collision.gameObject.CompareTag("Vehicle") && character.activeSelf)
        {
            // hide the character model
            character.SetActive(false);

            // Orieng the particles relative to the collision
            Vector3 collisionPoint = collision.GetContact(0).point;
            deathParticle.transform.position = collisionPoint;
            deathParticle.transform.LookAt(transform.position + Vector3.up);
            // show the particles
            deathParticle.Play();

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
