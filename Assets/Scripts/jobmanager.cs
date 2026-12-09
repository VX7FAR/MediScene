using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class jobmanager : MonoBehaviour
{
    [SerializeField] GameObject player;

    [Header("Job Starter")]
    [SerializeField]GameObject job_Selector_ui;
    [SerializeField] GameObject pizza_job_starter; [SerializeField] GameObject pizza_ui;
    [SerializeField] GameObject gas_job_starter; [SerializeField] GameObject gas_ui;

    [Header("Pizza Delivery")]
    [SerializeField] GameObject pizzabox;
    [SerializeField] Transform spawn_pizza_At;
    public bool spawn_pizza_box = false;
    public List<GameObject> spawned_boxes;
    public int totalboxes;
    public List<GameObject> job_colliders;



    void OnEnable()
    {
        foreach (GameObject obj in job_colliders)
        {
            obj.SetActive(false);
        }
    }

    void Start()
    {
        int first_job = UnityEngine.Random.Range(0, 2);

        if (first_job == 0)
        {
            gas_ui.GetComponent<Button>().interactable = true;
            Debug.Log("Gas job started at begin");
        }
        else
        {
            pizza_ui.GetComponent<Button>().interactable = true;
            Debug.Log("Pizza job started at begin");
        }

        first_job = UnityEngine.Random.Range(0, 20);
        if (first_job < 2)
        {
            pizza_ui.GetComponent<Button>().interactable = true;
            gas_ui.GetComponent<Button>().interactable = true;
            Debug.Log("both job started at later");
        }
    }

    void Update()
    {
        if (spawn_pizza_box)
        {
            spawned_boxes.Clear();
            // int amount = Random.Range(1, 9);
            int amount = 1;
            for (int i = 0; i <= amount; i++)
            {
                spawned_boxes.Add(Instantiate(pizzabox, spawn_pizza_At.position, Quaternion.identity));
            }
            totalboxes = spawned_boxes.Count;
            spawn_pizza_box = false;
        }
    }

    void OnDisable()
    {
        foreach (GameObject col in job_colliders)
        {
            if (col != null) { col.SetActive(true); }
        }
        totalboxes = 0;
    }

    public void start_job(string to_do)
    {
        switch (to_do)
        {
            case "pizza delivery":
                pizza_job_starter.GetComponent<BoxCollider>().enabled = true;
                break;

            case "gas station":
                gas_job_starter.GetComponent<BoxCollider>().enabled = true;
                break;

            default:
                break;
        }

        job_Selector_ui.SetActive(false);
        player.GetComponent<FPS>().enabled = true;
    }
}
