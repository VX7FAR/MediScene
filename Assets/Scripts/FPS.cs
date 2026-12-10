using UnityEngine;
using UnityEngine.UI;

// Vector3(-172.080002,-32.75,120.489998)

public class FPS : MonoBehaviour
{
    UnityEngine.Vector3 init_position;

    public float flip = 1.0f;
    public float flipmousey = 1;

    //Mouse Look
    float inputhorizontal;
    float inputvertical;
    float xrotation;
    [SerializeField] GameObject player;
    [SerializeField] CharacterController char_controller;
    [SerializeField] GameObject cam;
    public float mouse_Sen;
    public bool let_mousesen_change = true;

    //Movement
    public float movement_speed;
    public float default_speed;
    float move_z;       //Forward n backward
    float move_x;       //Left n right
    UnityEngine.Vector3 move;

    public bool cansprint;
    public float sprint_multiplier;
    public float sprintspeed;
    public bool skates;
    public float oversteer = 0.0f;
    public bool do_oversteer;

    [SerializeField]GameObject settings;

    //Gravity
    RaycastHit hit;
    Ray ray;
    [SerializeField] float gravity = -9.8f;
    bool onground = false;

    PlayerInputManager player_input;
    Vector2 wasd_target;
    Vector2 wasd_velocity;
    Vector2 smooth_wasd;

    //Fix key effect
    public bool fixkey = false;
    Vector2 fixed_key2;
    [SerializeField] float fixed_key_spd;

    //Locked key effect
    public Vector2 lock_Axis = new Vector2(1.0f,1.0f);

    [Header("Money system")]
    [SerializeField]Text money_text;
    public float money;

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Start()
    {
        settings.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        init_position = gameObject.transform.position;

        player_input = gameObject.GetComponent<PlayerInputManager>();

        foreach(GameObject obj in gameObject.GetComponent<PizzaDelivery>().deliver_at)
        {
            if(obj != null)
            {
                obj.SetActive(false);
            }
        }

        sprintspeed = default_speed * sprint_multiplier;

        if (!PlayerPrefs.HasKey("money"))
        {
            PlayerPrefs.SetFloat("money", 0.0f);
        }
        else
        {
            money = PlayerPrefs.GetFloat("money");
        }
        
        settings.SetActive(false);
    }

    void Update()
    {
        cansprint = player_input.sprint;
        Cursor.lockState = CursorLockMode.Locked;
        mouse_Sen = do_oversteer ? oversteer : mouse_Sen;
        if (cansprint)
        {
            movement_speed = sprintspeed + (sprintspeed * (skates ? 1.0f : 0.0f)) + oversteer;
        }
        else
        {
            movement_speed = default_speed + oversteer;
        }

        ray = new Ray(player.transform.position, -player.transform.up);

        wasd_target = player_input.wasd;
        smooth_wasd = Vector2.SmoothDamp(smooth_wasd, wasd_target, ref wasd_velocity, 0.1f);

        inputhorizontal = Input.GetAxis("Mouse X") * mouse_Sen * flip * flipmousey;
        inputvertical = Input.GetAxis("Mouse Y") * mouse_Sen * flip;

        if (!fixkey)
        {
            move_x = smooth_wasd.x * movement_speed * Time.deltaTime * flip * flipmousey * lock_Axis.x;
            move_z = smooth_wasd.y * movement_speed * Time.deltaTime * flip * lock_Axis.y;
        }
        else
        {
            if (smooth_wasd.x != 0)
            {
                fixed_key2.x = Mathf.Sign(smooth_wasd.x);
            }
            if (smooth_wasd.y != 0)
            {
                fixed_key2.y = Mathf.Sign(smooth_wasd.y);
            }
            move_x = fixed_key2.x * movement_speed * Time.deltaTime * flip * flipmousey;
            move_z = fixed_key2.y * movement_speed * Time.deltaTime * flip * flipmousey;
        }

        move = transform.forward * move_z + transform.right * move_x;
        if (Physics.Raycast(ray, out hit, 50f))
        {
            onground = hit.distance > 1f ? false : true;
        }

        if (onground)
        {
            move.y = gravity;
        }
        else
        {
            move.y += gravity * Time.deltaTime;
        }

        xrotation -= inputvertical;
        xrotation = Mathf.Clamp(xrotation, -90f, 90f);

        gameObject.transform.Rotate(0f, inputhorizontal, 0f);
        cam.transform.localRotation = Quaternion.Euler(xrotation, 0f, 0f);

        char_controller.Move(move);

        // if (Input.GetKeyDown(KeyCode.R))
        // {
        //     gameObject.transform.position = init_position;
        // }

        //Money thingies here
        money_text.text = "$" + money.ToString("F2");
        PlayerPrefs.SetFloat("money", money);
    }
}
