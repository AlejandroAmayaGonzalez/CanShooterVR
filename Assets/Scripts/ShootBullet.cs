using UnityEngine;

public class ShootBullet : MonoBehaviour {
    [SerializeField] private GameObject Bullet;
    [SerializeField] private Transform shootPoint;

    [SerializeField] private AudioClip shootSound;

    [SerializeField] private float shootForce;
    [SerializeField] private float shootCooldown = 0.5f;

    private float nextShootTime = 0f;
    public int shots = 0;

    void Update(){
        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch)
            && Time.time >= nextShootTime){

            nextShootTime = Time.time + shootCooldown;

            shots++;

            Instantiate(
                Bullet,
                shootPoint.position,
                shootPoint.rotation
            ).GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);

            AudioSource.PlayClipAtPoint(shootSound, shootPoint.position);
        }
    }
}
