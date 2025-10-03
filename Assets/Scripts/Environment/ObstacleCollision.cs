using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObastacleCollision : MonoBehaviour
{

    public GameObject thePlayer;
    public GameObject charModel;
    public AudioSource crashThud;
    public GameObject levelControl;

    private void OnTriggerEnter(Collider other)
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        thePlayer.GetComponent<PlayerMove>().enabled = false;
        charModel.GetComponent<Animator>().Play("stumble");
        levelControl.GetComponent<LevelDistance>().enabled = false;
        crashThud.Play();
        levelControl.GetComponent<EndRunSequence>().enabled = true;
    }
}
