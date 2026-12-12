using UnityEngine;

public class DisableModels : MonoBehaviour{
    void Awake(){
        var right = transform.Find("TrackingSpace/RightHandAnchor/Controller Tracking Right");
        
        if (right != null){
            foreach (var r in right.GetComponentsInChildren<Renderer>(true))
                r.enabled = false;
        }
    }
}
