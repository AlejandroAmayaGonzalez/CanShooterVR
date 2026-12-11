using UnityEngine;

public class BulletManager : MonoBehaviour{
    void OnCollisionEnter(Collision collision){
        FindAnyObjectByType<GameController>().TargetHit(collision.gameObject);
        Destroy(gameObject, 1f);
    }
}
