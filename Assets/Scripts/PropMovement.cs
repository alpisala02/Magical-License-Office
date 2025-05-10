using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class PropMovement : MonoBehaviour
{
    public float YRatio;
    public float Speed;
    private Vector3 startPos;
    private Vector3 targetPos;
    private RectTransform rectTransform;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.position;
        targetPos = new Vector3(rectTransform.position.x, rectTransform.position.y + YRatio);
    }
    private void Update()
    {
        if (rectTransform.position == targetPos)
        {
            targetPos = startPos;
        }
        if (rectTransform.position == startPos)
        {
            targetPos = new Vector3(rectTransform.position.x, rectTransform.position.y + YRatio);
        }
        rectTransform.SetPositionAndRotation(Vector3.MoveTowards(transform.position, targetPos, Speed * Time.deltaTime), rectTransform.rotation);
    }
}