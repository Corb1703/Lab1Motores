using UnityEngine;

public class IA : MonoBehaviour
    
{
    [SerializeField] public float _speed = 5F;
    [SerializeField] public float Radio = 5F;
    public float Ataque;
    public Transform Player;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player == null) return;
        float distance = Vector3.Distance(transform.position, Player.position);

        if (distance <= Radio)
        {

        }
    }
}
