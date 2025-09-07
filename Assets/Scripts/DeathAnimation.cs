using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathAnimation : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite deadSprite ;

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        UpdateSprite();
        DisablePhysics();
        StartCoroutine(Animate()); 
    }

    private void UpdateSprite()
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sortingOrder = 10; //on top

        if (deadSprite != null) { //if there is a deadSprite change the sprite , else keep the older sprite
            spriteRenderer.sprite = deadSprite;
        }
    }

    private void DisablePhysics()
    {
        Collider2D[] colliders = GetComponents<Collider2D>(); //an object can have many colliders

        foreach (Collider2D collider in colliders) {
            collider.enabled = false; //disable all the colliders so the object can fall
        }

        GetComponent<Rigidbody2D>().isKinematic = true; //physics won't affect the object


        //the death script can be applied to an enemy or the player so it will have one movement script(the other will be null)
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        EntityMovement entityMovement = GetComponent<EntityMovement>();

        if (playerMovement != null) {
            playerMovement.enabled = false;
        }

        if (entityMovement != null) {
            entityMovement.enabled = false;
        }
    }

    private IEnumerator Animate()
    {
        float elapsed = 0f; 
        float duration = 3f;

        float jumpVelocity = 10f;
        float gravity = -36f;

        Vector3 velocity = Vector3.up * jumpVelocity;

        while (elapsed < duration)
        {
            transform.position += velocity * Time.deltaTime;
            velocity.y += gravity * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null; //continue animation in the next frames , if it doesn't return null (elapsed>=duration) animation will stop 
        }
    }


}
