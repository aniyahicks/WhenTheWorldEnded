using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public abstract class EnemyBase : MonoBehaviour
{
    protected float speed;
    public GameObject shot;
    public Transform e1shotSpawn1;
    public Transform e1shotSpawn2;
    public Transform e1shotSpawn3;
    protected Vector3 playerPosition;
    protected float fireDelay;
    protected float timing;


    public abstract void Move(Transform playerPos);

    public abstract void attack();

}
