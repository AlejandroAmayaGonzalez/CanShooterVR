using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour{

    [Header("HUD Elements")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Results Elements")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI cansText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI accuracyText;

    [Header("Game Settings")]
    [SerializeField] private int hitPoints = 10;
    [SerializeField] private float showResultsTime = 5f;

    // Objectives list
    private List<GameObject> _cans;
    private ShootBullet shootBullet;
    private int score = 0;
    public int numCans = 0;
    private bool resultsShown = false;

    void Start(){
        shootBullet = FindAnyObjectByType<ShootBullet>();

        _cans = new List<GameObject>(GameObject.FindGameObjectsWithTag("Can"));
        numCans = _cans.Count;

        resultPanel.SetActive(false);

        Debug.Log("Latas encontradas al iniciar: " + _cans.Count);
    }

    void Update(){ ShowResults(); }

    /// <summary>
    /// Called when a target is hit. Updates the score and removes the target from the list of objectives.
    /// </summary>
    public void TargetHit(GameObject obj){
        if (_cans.Contains(obj)){
            Debug.Log("Latas restantes: " + _cans.Count);
            score += hitPoints;
            _cans.Remove(obj);
            scoreText.SetText("Score: " + score);
            Destroy(obj, 5);
        }else{
            Debug.LogWarning("La lata no está en la lista");
        }
    }

    /// <summary>
    /// Show results when there are no more cans left to shoot
    /// </summary>
    private void ShowResults(){
        if (_cans.Count == 0 && !resultsShown){
            resultsShown = true;

            Debug.Log("Comprobando latas: " + _cans.Count);

            hudPanel.SetActive(false);
            resultPanel.SetActive(true);

            cansText.SetText("Number of Cans: " + numCans);
            finalScoreText.SetText("Final Score: " + score);

            float accuracy = shootBullet.shots > 0
                ? (float)numCans / shootBullet.shots * 100f
                : 0f;

            accuracyText.SetText("Accuracy: " + accuracy.ToString("F1") + "%");

            Invoke(nameof(RestartLevel), showResultsTime);
        }
    }

    /// <summary>
    /// Restarts the level
    /// </summary>
    private void RestartLevel(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
