using UnityEngine;

public class ShootBullet : MonoBehaviour {
    [SerializeField] private GameObject Bullet;
    [SerializeField] private float shootForce;
    [SerializeField] private Transform shootPoint;

    public int shots = 0;

    void Update(){
        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch)){
            shots++;
            
            Instantiate(
                Bullet, 
                shootPoint.position,
                shootPoint.rotation
            ).GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);
        }
    }
}
