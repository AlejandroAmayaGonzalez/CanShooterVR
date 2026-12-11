using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour{

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int hitPoints = 10;

    // Objectives list
    private List<GameObject> _cans;
    private int score = 0;

    void Start(){
        _cans = new List<GameObject>(GameObject.FindGameObjectsWithTag("Can"));
    }

    // Called when a bullet hits a target
    public void TargetHit(GameObject obj){
        if (_cans.Contains(obj)){
            score += hitPoints;
            _cans.Remove(obj);
            scoreText.SetText("Score: " + score);
            Destroy(obj, 5);
        }
    }
}
