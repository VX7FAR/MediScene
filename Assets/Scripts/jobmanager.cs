using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class jobmanager : MonoBehaviour
{
    [SerializeField]GameObject player;


    [Header("Pizza Delivery")]     
    [SerializeField]GameObject pizzabox;
    [SerializeField]Transform spawn_pizza_At;
    public bool spawn_pizza_box = false;
    public List<GameObject> spawned_boxes;
    public int totalboxes;
    public List<GameObject> job_colliders;

    void OnEnable()
    {
        foreach(GameObject obj in job_colliders)
        {
            obj.SetActive(false);
        }
    }

    void Update()
    {
        if (spawn_pizza_box)
        {
            spawned_boxes.Clear();
            // int amount = Random.Range(1, 9);
            int amount = 1;
            for(int i=0;i <= amount; i++)
            {
                spawned_boxes.Add(Instantiate(pizzabox, spawn_pizza_At.position, Quaternion.identity));
            }
            totalboxes = spawned_boxes.Count;
            spawn_pizza_box = false;
        }
    }

    void OnDisable()
    {
        foreach(GameObject col in job_colliders)
        {
            col.SetActive(true);
        }
        totalboxes = 0;
    }
}
