using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/*
REQUIREMENTS:
    Gas_station_manager - gas_station_manager script, < npc_prefab, spawn_At>
    npc - attach gasnpc, tag = NPC, rigidbody, capsule collider, navmeshagent, < shelf_itemlist[], hold_At, shelf_location, leave_location, wait_At, place_At, counter >    //
    shelftrigger - box collider w trigger, tag = shopshelf      //
    npc spawn point - empty gameobject      //
    leave point - one or more, bx collider w trigger, tag = dnsnpc      //
    wait point - empty gameobject           //
    cash machine - mounter = cashier, tag = cashmachine     //
    spawn_At - empty gameobject     //
    counter - counter       //
*/

public class gas_station_manager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField]GameObject player;
    public float do_payout;

    [Header("NPC")]
    GameObject[] npc_spawned = new GameObject[2];
    public GameObject npc_prefab;
    public Transform[] spawn_At;
    bool allnpcspawned;

    [Header("Cars")]
    public GameObject[] car_prefab;
    public Transform[] car_spawnat = new Transform[2];
    GameObject[] car_spawned = new GameObject[2];
    bool allcarspawned;

    [SerializeField] List<GameObject> job_colliders;

    void OnEnable()
    {
        foreach (GameObject obj in job_colliders)
        {
            obj.SetActive(false);
        }

        StartCoroutine(init_npc());

        // car_spawned[0] = Instantiate(car_prefab[0], car_spawnat[0].transform.position, Quaternion.identity);
        // car_spawned[1] = Instantiate(car_prefab[1], car_spawnat[1].transform.position, Quaternion.identity);
        StartCoroutine(init_Car());
    }

    void Update()
    {
        for (int i = 0; i < 2; i++)
        {
            if (allnpcspawned)
            {
                GameObject npc = npc_spawned[i];
                if (npc.GetComponent<gasNPC>().kys)
                {
                    Destroy(npc_spawned[i]);
                    npc_spawned[i] = Instantiate(npc_prefab, decide_vector(spawn_At), Quaternion.identity);
                    npc_spawned[i].GetComponent<gasNPC>().player_gasjob = player.GetComponent<GasStationJob>();
                    npc_spawned[i].SetActive(true);

                }
                else if (npc == null)
                {
                    npc_spawned[i] = Instantiate(npc_prefab, decide_vector(spawn_At), Quaternion.identity);
                    npc_spawned[i].GetComponent<gasNPC>().player_gasjob = player.GetComponent<GasStationJob>();
                    npc_spawned[i].SetActive(true);

                }
            }
        }

        if (allcarspawned)
        {
            for (int i = 0; i < 2; i++)
            {
                if (car_spawned[i].GetComponent<gasvehicle_ai>().kys)
                {
                    // do_payout = car_spawned[i].GetComponent<gasvehicle_ai>().payout;
                    // Debug.Log("payout: " + do_payout);
                    Destroy(car_spawned[i]);
                    GameObject carselect = car_prefab[Random.Range(0, car_prefab.Length)];
                    car_spawned[i] = Instantiate(carselect, car_spawnat[i].position, Quaternion.identity);
                    car_spawned[i].GetComponent<gasvehicle_ai>().player = player.transform;
                    car_spawned[i].GetComponent<gasvehicle_ai>().station_manager = gameObject.GetComponent<gas_station_manager>();
                    car_spawned[i].SetActive(true);
                }
            }
        }
    }

    Vector3 decide_vector(Transform[] spawn_pos)
    {
        int at = UnityEngine.Random.Range(0, spawn_pos.Length);
        return spawn_pos[at].position;
    }

    IEnumerator init_npc()
    {
        npc_spawned[0] = Instantiate(npc_prefab, decide_vector(spawn_At), Quaternion.identity);
        npc_spawned[0].SetActive(true);
        npc_spawned[0].GetComponent<gasNPC>().player_gasjob = player.GetComponent<GasStationJob>();
        yield return new WaitForSeconds(2);
        npc_spawned[1] = Instantiate(npc_prefab, decide_vector(spawn_At), Quaternion.identity);
        npc_spawned[1].GetComponent<gasNPC>().player_gasjob = player.GetComponent<GasStationJob>();
        npc_spawned[1].SetActive(true);
        allnpcspawned = true;
    }

    IEnumerator init_Car()
    {
        int spawn = Random.Range(0, car_prefab.Length);
        car_spawned[0] = Instantiate(car_prefab[spawn], car_spawnat[0].transform.position, Quaternion.identity);
        car_spawned[0].GetComponent<gasvehicle_ai>().player = player.transform;
        car_spawned[0].GetComponent<gasvehicle_ai>().station_manager = gameObject.GetComponent<gas_station_manager>();
        car_spawned[0].SetActive(true);
        yield return new WaitForSeconds(2);
        spawn = Random.Range(0, car_prefab.Length);
        car_spawned[1] = Instantiate(car_prefab[spawn], car_spawnat[1].transform.position, Quaternion.identity);
        car_spawned[1].GetComponent<gasvehicle_ai>().player = player.transform;
        car_spawned[1].GetComponent<gasvehicle_ai>().station_manager = gameObject.GetComponent<gas_station_manager>();
        car_spawned[1].SetActive(true);
        allcarspawned = true;
    }

    void OnDisable()
    {
        Destroy(car_spawned[0]);
        car_spawned[0] = null;
        Destroy(car_spawned[1]);
        car_spawned[1] = null;
        Destroy(npc_spawned[0]);
        npc_spawned[0] = null;
        Destroy(npc_spawned[1]);
        npc_spawned[1] = null;

        allcarspawned = false;
        allnpcspawned = false;

        foreach (GameObject obj in job_colliders)
        {
            obj.SetActive(true);
        }

        Debug.Log("Payout is: " + do_payout.ToString("F2"));
        player.GetComponent<FPS>().money += do_payout * 1.5f;
        PlayerPrefs.SetFloat("money", player.GetComponent<FPS>().money);
        do_payout = 0;
    }
}
