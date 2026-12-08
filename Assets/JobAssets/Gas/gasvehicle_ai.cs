using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class gasvehicle_ai : MonoBehaviour
{
    public Transform[] start_At = new Transform[2];

    [SerializeField] float speed;
    float speedhold;
    GameObject at;

    bool move;

    Transform move_to;
    GameObject next;
    Vector3 direction;

    bool takedecision = false;

    Ray frontray;
    RaycastHit hit;

    public bool waitforfuel; public float wait_for; public float waiting_for;
    TextMeshPro timer_text; [SerializeField] GameObject timer_obj; public Transform player;
    public bool is_fueling;
    public Transform fuel_tank_position;
    public float fuel;
    public float fuel_needed;
    float fueling_speed = 2.75f;
    [SerializeField] TextMeshPro fueling_text;

    bool taskcomplete = false;

    public float payout;
    float fuelgap;

    public bool kys;
    bool failed_fueling_attempt;

    public gas_station_manager station_manager;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Waypoint>() != null)
        {
            at = other.gameObject;
            takedecision = true;
            if (other.tag == "gas_fuelwait")
            {
                waitforfuel = true;
            }
            if (other.tag == "dns_car")
            {
                kys = true;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Waypoint>() != null && at == other.gameObject)
        {
            takedecision = false;
        }
    }

    void OnEnable()
    {
        fuel_needed = Random.Range(5f, 10f);
        fuel = Random.Range(1.0f, 3.0f);
        wait_for = UnityEngine.Random.Range(15, 20) + (fuel_needed - fuel);
        timer_text = timer_obj.GetComponent<TextMeshPro>();
        timer_text.enabled = false;
        fuelgap = fuel_needed - fuel;
    }

    void Start()
    {
        speedhold = speed;
    }

    void Update()
    {
        if (waitforfuel && fuel < fuel_needed)
        {
            waiting_for += 1 * Time.deltaTime;
            timer_text.enabled = true;
        }
        else
        {
            if (takedecision)
            {
                List<GameObject> change_to = at.GetComponent<Waypoint>().next_waypoint;
                if (change_to.Count != 0 && change_to != null)
                {
                    next = change_to[UnityEngine.Random.Range(0, change_to.Count)];
                    move_to = next.transform;
                    // Debug.Log("Move to: " + next.name);
                    takedecision = false;
                    move = true;
                }
                else
                {
                    move = false;
                }
            }


            frontray = new Ray(gameObject.transform.position, gameObject.transform.forward);
            if (Physics.Raycast(frontray, out hit, 8f))
            {
                move = hit.collider.tag == "car" && hit.distance < 15f ? false : true;

            }
            else
            {
                move = true;
            }


            if (move && move_to != null)
            {
                Vector3 direction = move_to.transform.position - transform.position;
                Quaternion target_rotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, target_rotation, 5f * Time.deltaTime);

                transform.Translate(Vector3.forward * speed * Time.deltaTime);
            }

        }

        if (is_fueling && fuel < fuel_needed && waitforfuel && !failed_fueling_attempt)
        {
            fuel += fueling_speed * Time.deltaTime;
            is_fueling = false;
            waiting_for -= 0.8f * Time.deltaTime;
            waitforfuel = true;
            // Debug.Log((fuel_needed - fuel)/ fuelgap);
        }

        if (waiting_for >= wait_for)
        {
            takedecision = true;
            waitforfuel = false;
            // fuel = 10000f;
            failed_fueling_attempt = true;
            taskcomplete = true;
        }

        if (fuel_needed <= fuel)
        {
            timer_text.enabled = false;
            taskcomplete = true;
        }

        if ((is_fueling || waitforfuel) && fuel < fuel_needed)
        {
            fueling_text.enabled = true;
        }
        else
        {
            fueling_text.enabled = false;
        }

        timer_text.text = ((int)(wait_for - waiting_for)).ToString();
        timer_obj.transform.LookAt(player);
        fueling_text.text = fuel.ToString("F2") + " / " + fuel_needed.ToString("F2");
    }

    IEnumerator waititngforfuel()
    {
        yield return new WaitForSeconds(3);
        Debug.Log("Waiting");
        speed = speedhold;
    }

    void OnDisable()
    {
        if (taskcomplete)
        {
            if (failed_fueling_attempt && fuel < fuel_needed)
            {
                // Debug.Log("Failure");
            }
            else if (!failed_fueling_attempt && fuel >= fuel_needed)
            {
                // Debug.Log("Good kid");
            }

            payout = (1f - ((fuel_needed - fuel) / fuelgap));
            payout = payout < 0.8f ? -1f : payout;

            station_manager.do_payout += payout;
        }
    }

    public void moveto_nextposition()
    {

    }
}
