using System.Collections;
using System.Collections.Generic;
using System.IO.Compression;
using JetBrains.Rider.Unity.Editor;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PizzaDelivery : MonoBehaviour
{
    [SerializeField] GameObject job_manager;
    public struct mounter_n_obj
    {
        public GameObject obj;
        public Itemdata data;
    }

    public mounter_n_obj inhand;
    public mounter_n_obj looking_At;
    public GameObject cam;
    RaycastHit hit;
    float range = 100.0f;
    [SerializeField] Transform moveto;

    public bool isholding = false;

    PlayerInputManager player_input;
    bool interact;
    bool drop_input;
    bool use_input;

    public GameObject[] deliver_at;     bool all_enabled;
    public int boxes = 0;
    public bool isdelivering;
    bool new_delivery = false;
    int previous_delivery;
    int delivery_index;
    public int total_delivered = 0;

    public string tofind_location_number;
    public string tofind_location_name;

    [SerializeField] InputActionReference interact_action;
    [SerializeField] GameObject interact_labelui;
    [SerializeField] InputActionReference use_action;
    [SerializeField] GameObject use_labelui;
    [SerializeField] InputActionReference drop_Action;
    [SerializeField] GameObject drop_labelui;

    [SerializeField] jobmanager pizzajobmanager;

    void OnTriggerEnter(Collider colliding_to)
    {
        if (colliding_to.tag == "DeliverAt" && use_input)
        {
            DeliverAccomplished(colliding_to.gameObject);
        }
    }

    void OnEnable()
    {
        foreach (GameObject obj in pizzajobmanager.job_colliders)
        {
            obj.SetActive(false);
        }
        all_enabled = false;
        boxes = 0;
    }

    void Start()
    {
        player_input = gameObject.GetComponent<PlayerInputManager>();

        if (gameObject.GetComponent<Interact>().isholding)
        {
            inhand.obj = gameObject.GetComponent<Interact>().inhand.obj;
            inhand.data = gameObject.GetComponent<Interact>().inhand.data;
            isholding = gameObject.GetComponent<Interact>().isholding;
        }

        interact_labelui.SetActive(false);
        use_labelui.SetActive(false);
        drop_labelui.SetActive(false);
    }

    void Update()
    {
        interact = player_input.pick_interact;
        use_input = player_input.use;
        drop_input = player_input.drop;

        interact_labelui.GetComponent<Text>().text = getkey_fromaction(interact_action) + " - INTERACT/PICK";
        use_labelui.GetComponent<Text>().text = getkey_fromaction(use_action) + " - USE";
        drop_labelui.GetComponent<Text>().text = getkey_fromaction(drop_Action) + " - DROP";

        //BASIC INTERACTION
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.GetComponent<mounter>() != null && hit.collider.gameObject != null)
            {
                if (hit.collider.GetComponent<mounter>().itemdata is PizzaItemData)
                {
                    looking_At.obj = hit.collider.gameObject;
                    looking_At.data = hit.collider.GetComponent<mounter>().itemdata;


                    if (!looking_At.data.can_pick && isholding)
                    {
                        interact_labelui.SetActive(true);
                    }
                    else if (looking_At.data.can_pick && !isholding)
                    {
                        interact_labelui.SetActive(true);
                    }
                    else if (!looking_At.data.can_pick)
                    {
                        interact_labelui.SetActive(true);
                    }

                    if (interact && !isholding && looking_At.data.can_pick)
                    {
                        //Pick in hand
                        inhand = looking_At;
                        isholding = true;
                        if (inhand.obj.GetComponent<Rigidbody>() != null)
                        {
                            inhand.obj.GetComponent<Rigidbody>().isKinematic = true;
                        }
                        foreach (Collider col in inhand.obj.GetComponents<Collider>())
                        {
                            col.enabled = false;
                        }
                    }
                    if (interact && !looking_At.data.can_pick)
                    {
                        //Dont pick but interact
                        use(looking_At);
                    }
                }

            }
            else
            {
                interact_labelui.SetActive(false);
            }
        }
        else
        {
            looking_At.data = null;
            looking_At.obj = null;
            interact_labelui.SetActive(false);

        }

        if (isholding)
        {
            inhand.obj.transform.position = moveto.transform.position;
            inhand.obj.transform.rotation = moveto.transform.rotation;
            if (inhand.obj.GetComponent<Rigidbody>() != null)
            {
                inhand.obj.GetComponent<Rigidbody>().isKinematic = true;
            }
            if (inhand.data.can_use_afterpick)
            {
                use_labelui.SetActive(true);
            }
        }
        else
        {
            use_labelui.SetActive(false);
            drop_labelui.SetActive(false);
        }

        if (drop_input && isholding && inhand.obj != null)
        {
            //Drop
            if (inhand.obj.GetComponent<Rigidbody>() != null)
            {
                inhand.obj.GetComponent<Rigidbody>().isKinematic = false;
            }
            foreach (Collider col in inhand.obj.GetComponents<Collider>())
            {
                col.enabled = true;
            }
            inhand.obj = null;
            inhand.data = null;
            isholding = false;

            drop_labelui.SetActive(false);
        }
        else if (isholding)
        {
            drop_labelui.SetActive(true);
        }

        if (use_input && isholding)
        {
            //When using the object in hand
            use(inhand);
        }

        //DELIVERY SYSTEM
        if (boxes > 0 && new_delivery)
        {
            // delivery_index = Random.Range(0, deliver_at.Length);
            // deliver_at[delivery_index].SetActive(true);
            // new_delivery = false;
        
            tofind_location_number = deliver_at[UnityEngine.Random.Range(0, deliver_at.Length)].GetComponent<Deliver_at_checkpoint>().number;
            Debug.Log("Deliver to " + tofind_location_number);
            new_delivery = false;

            if (!all_enabled)
            {
                foreach(GameObject obj in deliver_at)
                {
                    obj.SetActive(true);
                }
                all_enabled = true;
            }
        }

        if (boxes < 1)
        {
            foreach (GameObject obj in deliver_at)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                }
            }
            isdelivering = false;
            new_delivery = false;

            if (all_enabled)
            {
                foreach(GameObject obj in deliver_at)
                {
                    obj.SetActive(false);
                }
                all_enabled = false;
            }
        }
    }

    void use(mounter_n_obj touse)
    {
        if (touse.data is PizzaItemData pizzadata)
        {
            switch (pizzadata.Pizza_Item_Category)
            {
                case PizzaItemData.pizza_category.pizzabox:
                    boxes++;
                    Destroy(touse.obj);
                    inhand.data = null;
                    inhand.obj = null;
                    isholding = false;
                    return;

                case PizzaItemData.pizza_category.scooter:
                    if (boxes == job_manager.GetComponent<jobmanager>().totalboxes)
                    {
                        Debug.Log("Go Deliver");
                        isdelivering = boxes > 0 ? true : false;
                        new_delivery = boxes > 0 ? true : false;
                    }
                    break;

                case PizzaItemData.pizza_category.deliverat:
                    if (isdelivering && boxes != 0)
                    {
                        if (touse.obj.GetComponent<Deliver_at_checkpoint>().number == tofind_location_number)
                        {
                            boxes--;
                            touse.obj.SetActive(false);
                            new_delivery = true;
                            total_delivered++;
                            Debug.Log("Correct house");
                        }
                        else
                        {
                            Debug.Log("Wrong house");
                        }
                    }
                    break;

                case PizzaItemData.pizza_category.SpawnBox:
                    pizzajobmanager.enabled = true;
                    if (boxes == 0 && total_delivered == job_manager.GetComponent<jobmanager>().totalboxes)
                    {
                        job_manager.GetComponent<jobmanager>().spawn_pizza_box = true;
                    }
                    break;

                case PizzaItemData.pizza_category.finishjob:
                    gameObject.GetComponent<Interact>().enabled = true;
                    gameObject.GetComponent<PizzaDelivery>().enabled = false;
                    break;

                default:
                    Debug.Log("Invalid item");
                    break;
            }
        }
        else
        {
            Debug.Log("Not pizza item");
        }
    }

    void DeliverAccomplished(GameObject delivered_At)
    {
        delivered_At.SetActive(false);
        boxes--;
    }

    void OnDisable()
    {
        isdelivering = false;
        boxes = 0;
        foreach (GameObject obj in deliver_at)
        {
            obj.SetActive(false);
        }
        if (inhand.obj != null && inhand.data.obj_type == Itemdata.categories.PizzaDelivery)
        {
            Destroy(inhand.obj);
            inhand.obj = null;
            inhand.data = null;
        }

        foreach (GameObject obj in job_manager.GetComponent<jobmanager>().spawned_boxes)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }
        job_manager.GetComponent<jobmanager>().spawned_boxes.Clear();

        foreach (GameObject obj in pizzajobmanager.job_colliders)
        {
            obj.SetActive(true);
        }
    }

    string getkey_fromaction(InputActionReference act)
    {
        return act.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
    }
}
