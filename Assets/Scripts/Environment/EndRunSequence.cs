using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndRunSequence : MonoBehaviour
{
    // Start is called before the first frame update


    public GameObject liveCoins;
    public GameObject liveDis;
    public GameObject endScreen;


    void Start()
    {
        this.enabled = false;
        
    }

    private void Update()
    {
        StartCoroutine(EndSequence());
    }



    IEnumerator EndSequence()

    {
        yield return new WaitForSeconds(3);
        liveCoins.SetActive(false);
        liveDis.SetActive(false);
        endScreen.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
        
    }
}
