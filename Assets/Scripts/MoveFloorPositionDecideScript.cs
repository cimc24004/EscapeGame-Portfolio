using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
#if UNITY_EDITOR
[ExecuteInEditMode()]
public class MoveFloorPositionDecideScript : MonoBehaviour
{
    //特殊な動きはここで書いていく。
    public Vector3 myPosition;
    MoveFloorScript move_floor_script;
    public bool Move;
    public enum MotionMode
    {
        None,
        Circle, //円
        Triangle //三角形
    }
    [SerializeField]
    public MotionMode motion;


    [System.NonSerialized]

    public float CircleCenter;
    [System.NonSerialized]

    public float speed;
    
    // Start is called before the first frame update
    void Start()
    {
        move_floor_script = this.gameObject.GetComponent<MoveFloorScript>();

    }

    [System.Obsolete]
    private void Awake()
    {
    }
    void OnGUI()
    {

    }
    // Update is called once per frame
    void Update()
    {



        if (Move)
        {

        }
    }

    void MoveObject(MotionMode motion)
    {
        if(motion == MotionMode.Circle)
        {

        }
    }


}

#endif