using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor;
using System;
using System.Linq;


public class JointRenderer : MonoBehaviour
{

    public TextMeshPro LK_text;
    public LineRenderer LK_line;
    public LineRenderer LK_arrow;

    public TextMeshPro RK_text;
    public LineRenderer RK_line;
    public LineRenderer RK_arrow;

    public TextMeshPro LE_text;
    public LineRenderer LE_line;
    public LineRenderer LE_arrow;

    public TextMeshPro RE_text;
    public LineRenderer RE_line;
    public LineRenderer RE_arrow;

    public TextMeshPro LS_text;
    public LineRenderer LS_line;
    public LineRenderer LS_arrow;

    public TextMeshPro RS_text;
    public LineRenderer RS_line;
    public LineRenderer RS_arrow;

    
    public int vertices = 10;
    private float offset = 1.1f;
    //public float width = 0.01f; // Not in use


    int[] LK_confidence = new int[3];
    int[] RK_confidence = new int[3];
    int[] LE_confidence = new int[3];
    int[] RE_confidence = new int[3];
    int[] LS_confidence = new int[3];
    int[] RS_confidence = new int[3];
    

    //int LK_source = 0;


    // Start is called before the first frame update
    void Start()
    {
        /*
        LK_line.positionCount = vertices;
        LK_line.startWidth = width;
        LK_line.endWidth = width;
        RK_line.positionCount = vertices;
        RK_line.startWidth = width;
        RK_line.endWidth = width;
        RS_line.positionCount = vertices;
        RS_line.startWidth = width;
        RS_line.endWidth = width;
        RE_line.positionCount = vertices;
        RE_line.startWidth = width;
        RE_line.endWidth = width;
        */
    }

    public void AnglesOn()
    {
        LK_text.gameObject.SetActive(true);
        LK_line.gameObject.SetActive(true);
        LK_arrow.gameObject.SetActive(true);
        RK_text.gameObject.SetActive(true);
        RK_line.gameObject.SetActive(true);
        RK_arrow.gameObject.SetActive(true);
        LE_text.gameObject.SetActive(true);
        LE_line.gameObject.SetActive(true);
        LE_arrow.gameObject.SetActive(true);
        RE_text.gameObject.SetActive(true);
        RE_line.gameObject.SetActive(true);
        RE_arrow.gameObject.SetActive(true);
        LS_text.gameObject.SetActive(true);
        LS_line.gameObject.SetActive(true);
        LS_arrow.gameObject.SetActive(true);
        RS_text.gameObject.SetActive(true);
        RS_line.gameObject.SetActive(true);
        RS_arrow.gameObject.SetActive(true);
    }
    public void AnglesOff()
    {
        LK_text.gameObject.SetActive(false);
        LK_line.gameObject.SetActive(false);
        LK_arrow.gameObject.SetActive(false);
        RK_text.gameObject.SetActive(false);
        RK_line.gameObject.SetActive(false);
        RK_arrow.gameObject.SetActive(false);
        LE_text.gameObject.SetActive(false);
        LE_line.gameObject.SetActive(false);
        LE_arrow.gameObject.SetActive(false);
        RE_text.gameObject.SetActive(false);
        RE_line.gameObject.SetActive(false);
        RE_arrow.gameObject.SetActive(false);
        LS_text.gameObject.SetActive(false);
        LS_line.gameObject.SetActive(false);
        LS_arrow.gameObject.SetActive(false);
        RS_text.gameObject.SetActive(false);
        RS_line.gameObject.SetActive(false);
        RS_arrow.gameObject.SetActive(false);
    }


    public void ToggleLeftKnee()
    {
        LK_text.gameObject.SetActive(!LK_text.gameObject.activeSelf);
        LK_line.gameObject.SetActive(!LK_line.gameObject.activeSelf);
        LK_arrow.gameObject.SetActive(!LK_arrow.gameObject.activeSelf);
    }
    public void ToggleRightKnee()
    {
        RK_text.gameObject.SetActive(!RK_text.gameObject.activeSelf);
        RK_line.gameObject.SetActive(!RK_line.gameObject.activeSelf);
        RK_arrow.gameObject.SetActive(!RK_arrow.gameObject.activeSelf);
    }
    public void ToggleLeftElbow()
    {
        LE_text.gameObject.SetActive(!LE_text.gameObject.activeSelf);
        LE_line.gameObject.SetActive(!LE_line.gameObject.activeSelf);
        LE_arrow.gameObject.SetActive(!LE_arrow.gameObject.activeSelf);
    }
    public void ToggleRightElbow()
    {
        RE_text.gameObject.SetActive(!RE_text.gameObject.activeSelf);
        RE_line.gameObject.SetActive(!RE_line.gameObject.activeSelf);
        RE_arrow.gameObject.SetActive(!RE_arrow.gameObject.activeSelf);
    }
    public void ToggleLeftShoulder()
    {
        LS_text.gameObject.SetActive(!LS_text.gameObject.activeSelf);
        LS_line.gameObject.SetActive(!LS_line.gameObject.activeSelf);
        LS_arrow.gameObject.SetActive(!LS_arrow.gameObject.activeSelf);
    }
    public void ToggleRightShoulder()
    {
        RS_text.gameObject.SetActive(!RS_text.gameObject.activeSelf);
        RS_line.gameObject.SetActive(!RS_line.gameObject.activeSelf);
        RS_arrow.gameObject.SetActive(!RS_arrow.gameObject.activeSelf);
    }

    private Vector3[] CalculateArcArrowArray(float angle, Vector3 center, Vector3 start, Vector3 end, int vertices)
    {
        //vertices is number of vertices on line, not including arrow
        // three extra points are added to create arrow
        Vector3[] arcArray = new Vector3[vertices+3];

        //arcArray[0] = center; // Start at center, and check the "Loop" option to make pizza slice shape instead of open arc
        for (int i = 0; i < vertices; i++)
        {
            float ang = (float)i / (float)vertices * angle * Mathf.Deg2Rad;
            arcArray[i] = center + Vector3.RotateTowards(start, end, ang, 0f);
        }
        arcArray[vertices] = center + (arcArray[vertices - 4] - center) * 0.7f;
        arcArray[vertices + 1] = arcArray[vertices - 1];
        arcArray[vertices+2] = center + (arcArray[vertices - 4] - center) * 1.4f;
        
        return arcArray;
    }
    private Vector3[] CalculateArcArray(float angle, Vector3 center, Vector3 start, Vector3 end, int vertices)
    {
        //vertices is number of vertices on line, not including arrow
        Vector3[] arcArray = new Vector3[vertices];

        for (int i = 0; i < vertices; i++)
        {
            float ang = (float)i / (float)vertices * angle * Mathf.Deg2Rad;
            arcArray[i] = center + Vector3.RotateTowards(start, end, ang, 0f);
        }
        return arcArray;
    }
    private Vector3[] CalculateArrowArray(Vector3 center, Vector3 end, Vector3 intersection)
    {
        // center is 3D position of joint at center of rotation
        // end is vector from center to ending joint
        // intersection is 3D position of a point along the Arc curve

        Vector3[] arrowArray = new Vector3[3];

        arrowArray[0] = center + (intersection - center) * 0.7f;
        arrowArray[1] = end;
        arrowArray[2] = center + (intersection - center) * 1.3f;
        return arrowArray;
    }


    public void UpdateJointLK(int camID, short[] joints, byte[] confidences)
    {
        if (!LK_text.gameObject.activeSelf)
        {
            return;
        }
            
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        LK_confidence[camID] = confidences[18] + confidences[19] + confidences[20];

        int maxValue = LK_confidence.Max();
        int maxPosition = Array.IndexOf(LK_confidence, maxValue);

        if (maxPosition != camID)
        {
            return;
        }
            
        Vector3 HipLeft = new Vector3(joints[54], joints[55], joints[56]) / 1000f;
        Vector3 KneeLeft = new Vector3(joints[57], joints[58], joints[59]) / 1000f;
        Vector3 AnkleLeft = new Vector3(joints[60], joints[61], joints[62]) / 1000f;

        Vector3 HipVec = HipLeft - KneeLeft;
        Vector3 AnkleVec = AnkleLeft - KneeLeft;

        float angleKneeLeft = Mathf.Round(Vector3.Angle(HipVec, AnkleVec));

        LK_text.text = angleKneeLeft.ToString()+ "\u00B0";

        //LK_text.transform.localPosition = KneeLeft;
        float scale = transform.root.localScale.y;
        LK_text.transform.position = transform.parent.position + scale*(Vector3.Cross(Vector3.up, Camera.main.transform.position - transform.parent.position).normalized*offset - Vector3.up*0.2f);
        LK_text.transform.LookAt(Camera.main.transform); // If you use this, set x scale to -1 to reverse text

        
        Vector3[] arc = CalculateArcArray(angleKneeLeft, KneeLeft, HipVec / 2, AnkleVec, vertices);
        LK_line.SetPositions(arc);
        LK_arrow.SetPositions(CalculateArrowArray(KneeLeft, arc[vertices - 1], arc[vertices - 3]));
    }

    

    public void UpdateJointRK(int camID, short[] joints, byte[] confidences)
    {
        if (!RK_text.gameObject.activeSelf)
        {
            return;
        }
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        RK_confidence[camID] = confidences[22] + confidences[23] + confidences[24];

        int maxValue = RK_confidence.Max();
        int maxPosition = Array.IndexOf(RK_confidence, maxValue);

        if (maxPosition != camID)
            return;


        Vector3 HipRight = new Vector3(joints[66], joints[67], joints[68]) / 1000f;
        Vector3 KneeRight = new Vector3(joints[69], joints[70], joints[71]) / 1000f;
        Vector3 AnkleRight = new Vector3(joints[72], joints[73], joints[74]) / 1000f;

        Vector3 HipVec = HipRight - KneeRight;
        Vector3 AnkleVec = AnkleRight - KneeRight;

        float angleKneeRight = Mathf.Round(Vector3.Angle(HipVec, AnkleVec));

        RK_text.text = angleKneeRight.ToString() + "\u00B0";

        RK_text.transform.LookAt(Camera.main.transform);
        //RK_text.transform.localPosition = KneeRight;
        float scale = transform.root.localScale.y;
        RK_text.transform.position = transform.parent.position + scale*(-Vector3.Cross(Vector3.up, Camera.main.transform.position - transform.parent.position).normalized * offset - Vector3.up * 0.2f);

        Vector3[] arc = CalculateArcArray(angleKneeRight, KneeRight, HipVec / 2, AnkleVec, vertices);
        RK_line.SetPositions(arc);
        RK_arrow.SetPositions(CalculateArrowArray(KneeRight, arc[vertices - 1], arc[vertices - 3]));

    }

    public void UpdateJointLE(int camID, short[] joints, byte[] confidences)
    {
        if (!LE_text.gameObject.activeSelf)
        {
            return;
        }
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        LE_confidence[camID] = confidences[5] + confidences[6] + confidences[7];

        int maxValue = LE_confidence.Max();
        int maxPosition = Array.IndexOf(LE_confidence, maxValue);

        if (maxPosition != camID)
            return;


        Vector3 ShoulderLeft = new Vector3(joints[15], joints[16], joints[17]) / 1000f;
        Vector3 ElbowLeft = new Vector3(joints[18], joints[19], joints[20]) / 1000f;
        Vector3 WristLeft = new Vector3(joints[21], joints[22], joints[23]) / 1000f;

        Vector3 ShoulderVec = ShoulderLeft - ElbowLeft;
        Vector3 WristVec = WristLeft - ElbowLeft;

        float angleElbowLeft = Mathf.Round(Vector3.Angle(ShoulderVec, WristVec));

        LE_text.text = angleElbowLeft.ToString() + "\u00B0";

        LE_text.transform.LookAt(Camera.main.transform);
        //RE_text.transform.localPosition = ElbowLeft;
        float scale = transform.root.localScale.y;
        LE_text.transform.position = transform.parent.position + scale*(Vector3.Cross(-Vector3.up, Camera.main.transform.position - transform.parent.position).normalized * offset + Vector3.up * 0.2f);

        Vector3[] arc = CalculateArcArray(angleElbowLeft, ElbowLeft, ShoulderVec*0.7f, WristVec, vertices);
        LE_line.SetPositions(arc);
        LE_arrow.SetPositions(CalculateArrowArray(ElbowLeft, arc[vertices - 1], arc[vertices - 3]));
    }

    public void UpdateJointRE(int camID, short[] joints, byte[] confidences)
    {
        if (!RE_text.gameObject.activeSelf)
        {
            return;
        }
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        RE_confidence[camID] = confidences[12] + confidences[13] + confidences[14];

        int maxValue = RE_confidence.Max();
        int maxPosition = Array.IndexOf(RE_confidence, maxValue);

        if (maxPosition != camID)
            return;


        Vector3 ShoulderRight = new Vector3(joints[36], joints[37], joints[38]) / 1000f;
        Vector3 ElbowRight = new Vector3(joints[39], joints[40], joints[41]) / 1000f;
        Vector3 WristRight = new Vector3(joints[42], joints[43], joints[44]) / 1000f;

        Vector3 ShoulderVec = ShoulderRight - ElbowRight;
        Vector3 WristVec = WristRight - ElbowRight;

        float angleElbowRight = Mathf.Round(Vector3.Angle(ShoulderVec, WristVec));

        RE_text.text = angleElbowRight.ToString() + "\u00B0";

        RE_text.transform.LookAt(Camera.main.transform);
        //RE_text.transform.localPosition = ElbowRight;
        float scale = transform.root.localScale.y;
        RE_text.transform.position = transform.parent.position + scale*(Vector3.Cross(Vector3.up, Camera.main.transform.position - transform.parent.position).normalized * offset + Vector3.up * 0.2f);

        Vector3[] arc = CalculateArcArray(angleElbowRight, ElbowRight, ShoulderVec*0.7f, WristVec, vertices);
        RE_line.SetPositions(arc);
        RE_arrow.SetPositions(CalculateArrowArray(ElbowRight, arc[vertices-1],arc[vertices-3]));
    }




    public void UpdateJointLS(int camID, short[] joints, byte[] confidences)
    {
        if (!LS_text.gameObject.activeSelf)
        {
            return;
        }
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        LS_confidence[camID] = confidences[1] + confidences[6] + confidences[7];

        int maxValue = LS_confidence.Max();
        int maxPosition = Array.IndexOf(LS_confidence, maxValue);

        if (maxPosition != camID)
            return;


        Vector3 SpineNavel = new Vector3(joints[3], joints[4], joints[5]) / 1000f;
        Vector3 ElbowLeft = new Vector3(joints[18], joints[19], joints[20]) / 1000f;
        Vector3 WristLeft = new Vector3(joints[21], joints[22], joints[23]) / 1000f;

        Vector3 SpineVec = SpineNavel - ElbowLeft;
        Vector3 WristVec = WristLeft - ElbowLeft;

        float angleShoulderLeft = Mathf.Round(Vector3.Angle(SpineVec, WristVec));

        LS_text.text = angleShoulderLeft.ToString() + "\u00B0";

        LS_text.transform.LookAt(Camera.main.transform);
        //RK_text.transform.localPosition = ;
        float scale = transform.root.localScale.y;
        LS_text.transform.position = transform.parent.position + scale*(-Vector3.Cross(Vector3.up, Camera.main.transform.position - transform.parent.position).normalized * offset);


        Vector3[] arc = CalculateArcArray(angleShoulderLeft, ElbowLeft, SpineVec, WristVec, vertices);
        LS_line.SetPositions(arc);
        LS_arrow.SetPositions(CalculateArrowArray(ElbowLeft, arc[vertices - 1], arc[vertices - 3]));
    }

    public void UpdateJointRS(int camID, short[] joints, byte[] confidences)
    {
        if (!RS_text.gameObject.activeSelf)
        {
            return;
        }
        // confidence values:
        // 0 - The joint is out of range (too far from depth camera) 
        // 1 - The joint is not observed (likely due to occlusion), predicted joint pose
        // 2 - Medium confidence in joint pose (max value)

        RS_confidence[camID] = confidences[1] + confidences[13] + confidences[14];

        int maxValue = RS_confidence.Max();
        int maxPosition = Array.IndexOf(RS_confidence, maxValue);

        //if (LK_confidence[camID] < maxValue)
        //    return;
        if (maxPosition != camID)
            return;


        Vector3 SpineNavel = new Vector3(joints[3], joints[4], joints[5]) / 1000f;
        Vector3 ElbowRight = new Vector3(joints[39], joints[40], joints[41]) / 1000f;
        Vector3 WristRight = new Vector3(joints[42], joints[43], joints[44]) / 1000f;

        Vector3 SpineVec = SpineNavel - ElbowRight;
        Vector3 WristVec = WristRight - ElbowRight;

        float angleShoulderRight = Mathf.Round(Vector3.Angle(SpineVec, WristVec));

        RS_text.text = angleShoulderRight.ToString() + "\u00B0";

        RS_text.transform.LookAt(Camera.main.transform);
        //RK_text.transform.localPosition = ;
        float scale = transform.root.localScale.y;
        RS_text.transform.position = transform.parent.position + scale*(Vector3.Cross(Vector3.up, Camera.main.transform.position - transform.parent.position).normalized * offset);


        Vector3[] arc = CalculateArcArray(angleShoulderRight, ElbowRight, SpineVec, WristVec, vertices);
        RS_line.SetPositions(arc);
        RS_arrow.SetPositions(CalculateArrowArray(ElbowRight, arc[vertices - 1], arc[vertices - 3]));
    }
}
