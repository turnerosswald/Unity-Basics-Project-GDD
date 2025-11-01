using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Asteroid")) {
            Collide(collision.gameObject);
        }
    }

    private void Collide(GameObject asteroid) {
        GameObject.FindGameObjectWithTag("UI").GetComponent<UIScript>().IncreaseScore();
        float x = asteroid.transform.position.x + Random.Range(-5f, 5f);
        float y = asteroid.transform.position.y + Random.Range(-5f, 5f);
        float z = asteroid.transform.position.z;
        asteroid.transform.position = new Vector3(x, y, z);
        //Destroy(gameObject);

    }
}
