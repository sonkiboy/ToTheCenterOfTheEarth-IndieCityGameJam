using UnityEngine;

public class LegStepPosition : MonoBehaviour
{
    public Transform[] StepPositions;


    Vector3 globalPivotPoint;
    [SerializeField]Vector3[] localStepPositions = new Vector3[] {new Vector3(0,4,0), new Vector3(0, 3, 0), new Vector3(0, -3, 0), new Vector3(0, -4, 0) };

    public Vector2 Offset;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(globalPivotPoint.y != Mathf.RoundToInt(this.transform.position.y))
        {
            globalPivotPoint = Vector3Int.RoundToInt(transform.position);
            Vector3 temp = localStepPositions[0];
            localStepPositions[0] = localStepPositions[1];
            localStepPositions[1] = temp;
            temp = localStepPositions[2];
            localStepPositions[2] = localStepPositions[3];
            localStepPositions[3] = temp;
        }

        for (int i = 0; i < StepPositions.Length; i++)
        {
            StepPositions[i].position = globalPivotPoint + localStepPositions[i] + (Vector3)Offset;
        }
    }
}
