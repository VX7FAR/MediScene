using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Interact : MonoBehaviour
{
    public bool capsuletaken;

    [SerializeField]GameObject job_details_ui;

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

    [SerializeField] string[] joblist = { "pizza", "mart", "gas", "cook", "warehouse" };

    PlayerInputManager input_system;

    bool interact;
    bool use_input;
    bool drop_input;

    bool rollerskates;

    public Transform outside_loc;       //Vector3(2.17770386,-5.46380997,3.66063786)
    public bool onmap;
    public Transform inside_loc;        //Vector3(5.80000305,0.369995117,-5.66000366)

    public Transform townhallin;
    public Transform townhallout;
    bool intownhall;

    [SerializeField] Material outline_mat;
    mounter_n_obj previous_looking_at;


    [SerializeField]InputActionReference interact_action;
        [SerializeField]GameObject interact_labelui;
    [SerializeField]InputActionReference use_action;
        [SerializeField]GameObject use_labelui;
    [SerializeField]InputActionReference drop_Action;
        [SerializeField]GameObject drop_labelui;

    [SerializeField]GameObject white_overlay;

    void Start()
    {
        input_system = gameObject.GetComponent<PlayerInputManager>();
        interact_labelui.SetActive(false);
        use_labelui.SetActive(false);
        drop_labelui.SetActive(false);
        // DontDestroyOnLoad(gameObject);
    }

    // void OnTriggerEnter(Collider obj)
    // {
    //     if(obj.tag == "Respawn")
    //     {
    //         onmap = false;
    //     }
    // }
    // void OnTriggerExit(Collider obj)
    // {
    //     if(obj.tag == "Respawn")
    //     {
    //         onmap = true;
    //     }
    // }

    void Update()
    {

        interact = input_system.pick_interact;
        use_input = input_system.use;
        drop_input = input_system.drop;

        interact_labelui.GetComponent<Text>().text = getkey_fromaction(interact_action) + " - INTERACT/PICK";
        use_labelui.GetComponent<Text>().text = getkey_fromaction(use_action) + " - USE";
        drop_labelui.GetComponent<Text>().text = getkey_fromaction(drop_Action) + " - DROP";

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out hit, 4f))
        {
            if (hit.collider.GetComponent<mounter>() != null && hit.collider.gameObject != null)
            {
                if (typeof(Itemdata) == hit.collider.GetComponent<mounter>().itemdata.GetType())
                {
                looking_At.obj = hit.collider.gameObject;
                looking_At.data = hit.collider.GetComponent<mounter>().itemdata;

                if(!looking_At.data.can_pick && isholding)
                {
                    interact_labelui.SetActive(true);
                }
                else if(looking_At.data.can_pick && !isholding)
                {
                    interact_labelui.SetActive(true);
                }
                else if (!looking_At.data.can_pick)
                {
                    interact_labelui.SetActive(true);
                }

                if (interact && !isholding && looking_At.data.can_pick)
                {
                    inhand = looking_At;
                    isholding = true;
                }
                if (interact && !looking_At.data.can_pick)
                {
                    UseItem(looking_At);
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
        }

        if (drop_input && isholding && inhand.obj != null)
        {
            if (inhand.obj.GetComponent<Rigidbody>() != null)
            {
                inhand.obj.GetComponent<Rigidbody>().isKinematic = false;
            }

            inhand.obj = null;
            inhand.data = null;
            isholding = false;

            drop_labelui.SetActive(false);
        }
        else if(isholding)
        {
            drop_labelui.SetActive(true);
        }

        if (use_input && isholding)
        {
            UseItem(inhand);
        }
    }

    string getkey_fromaction(InputActionReference act)
    {
        return act.action.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
    }

    void UseItem(mounter_n_obj to_use)
    {
        switch (to_use.data.obj_type)
        {
            case Itemdata.categories.capsule:
                gameObject.GetComponent<UseCapsule>().enabled = true;
                Destroy(to_use.obj);
                isholding = false;
                inhand.obj = null;
                inhand.data = null;
                capsuletaken = true;
                break;

            case Itemdata.categories.jobtrigger:            //Starts pizza delivery job
                if (to_use.data.obj_name == "Pizzatrigger")
                {
                    gameObject.GetComponent<PizzaDelivery>().enabled = true;
                    gameObject.GetComponent<Interact>().enabled = false;
                    Debug.Log("Pizza Zob Start");
                }
                else if (to_use.data.obj_name == "Gasjob")   //Starts gas station job
                {
                    gameObject.GetComponent<GasStationJob>().enabled = true;
                    to_use.obj.GetComponent<gas_station_manager>().enabled = true;
                    gameObject.GetComponent<Interact>().enabled = false;
                    // to_use.data.obj_type = Itemdata.categories.GasStation;
                    // if(to_use.data is gas_itemdata gasdata)
                    // {
                    //     gasdata.gasitem = gas_itemdata.gasitem_category.jobclose;
                    // }
                }
                break;

            case Itemdata.categories.rollerskates:
                gameObject.GetComponent<FPS>().sprintspeed *= 2.0f;
                gameObject.GetComponent<FPS>().skates = true;
                rollerskates = true;
                Destroy(to_use.obj);
                break;

            case Itemdata.categories.house_door:
                if (!capsuletaken)
                {
                    break;
                }
                if (onmap)
                {
                    gameObject.GetComponent<FPS>().enabled = false;
                    gameObject.transform.position = inside_loc.position;
                    Debug.Log("inside house");
                    onmap = false;
                    gameObject.GetComponent<FPS>().enabled = true;
                    return;
                }
                else if (!onmap)
                {
                    gameObject.GetComponent<FPS>().enabled = false;
                    gameObject.transform.position = outside_loc.position;
                    Debug.Log("outside house");
                    onmap = true;
                    gameObject.GetComponent<FPS>().enabled = true;
                    return;
                }
                
                // white_overlay.SetActive(true);
                // white_overlay.GetComponent<in_out_animation>().in_out_home("house");

                break;

            case Itemdata.categories.townhall_door  :
                if (intownhall)
                {
                    gameObject.GetComponent<FPS>().enabled = false;
                    gameObject.transform.position = townhallout.position;
                    intownhall = false;
                    Debug.Log("outside townhall");
                    gameObject.GetComponent<FPS>().enabled = true;
                }
                else
                {
                    gameObject.GetComponent<FPS>().enabled = false;
                    gameObject.transform.position = townhallin.position;
                    intownhall = true;
                    Debug.Log("inside townhall");
                    gameObject.GetComponent<FPS>().enabled = true;
                }
                break;

            case Itemdata.categories.job_details:
                job_details_ui.SetActive(true);
                gameObject.GetComponent<FPS>().enabled = false;
                Cursor.lockState = CursorLockMode.None;
                break;

            default:
                Debug.Log("Invalid item to use");
                break;
        }
    }
}