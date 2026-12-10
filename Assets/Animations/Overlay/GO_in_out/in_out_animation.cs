using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class in_out_animation : MonoBehaviour
{
    [SerializeField] GameObject player;
    Interact player_interact;
    [SerializeField] GameObject white_overlay_in;
    [SerializeField] GameObject white_overlay_out;

    void Start()
    {
        player_interact = player.GetComponent<Interact>();
    }

    public void in_out_home(string to)
    {
        if(to == "house")
        {
            changing_house_toggle();
        }
    }

    public void decrease_overlay()
    {
        white_overlay_out.SetActive(true);
    }

    IEnumerator changing_house_toggle()
    {
        if (player_interact.onmap)
        {
            Debug.Log("went out");
            white_overlay_in.SetActive(true);
            player_interact.onmap = false;
            player.GetComponent<FPS>().enabled = false;
            player_interact.enabled = false;
            yield return new WaitForSecondsRealtime(1);
            white_overlay_out.SetActive(true);
            white_overlay_in.SetActive(false);
            player.transform.position = player_interact.inside_loc.position;
            player.GetComponent<FPS>().enabled = true;
            player_interact.enabled = true;
        }
        else
        {
            white_overlay_in.SetActive(true);
            player_interact.onmap = true;
            player.GetComponent<FPS>().enabled = false;
            player_interact.enabled = false;
            yield return new WaitForSecondsRealtime(1);
            player.transform.position = player_interact.outside_loc.position;
            player.GetComponent<FPS>().enabled = true;
            player_interact.enabled = true;
        }
    }
}
