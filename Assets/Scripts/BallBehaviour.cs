using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class BallBehaviour : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 tip_pos;
    private bool handDetected = false;
    public LeapProvider leapProvider;
    public bool useHands = false;
    public bool useKeys = false;
     float tolerance = 5f;
    bool ballGrabbed = false;
    Vector3 pinch_pos;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        tip_pos = new Vector3(0f, 0f, 0f);
        pinch_pos = Vector3.zero;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (useHands) {
            if (handDetected == true)
            {
                handDetected = false;
                Vector3 diff = tip_pos - rb.position;
                rb.AddForce(diff * 1f);
                /*if (ballGrabbed == true)
                {
                    rb.position = pinch_pos;
                }*/
            }
        }
        if (useKeys)
        {
            float z = Input.GetAxis("Vertical");
            float x = Input.GetAxis("Horizontal");
            Vector3 forces = new Vector3(x, 0, z);
            rb.AddForce(1f * forces);
        }        
    }
    
    private void OnEnable()
    {
        leapProvider.OnUpdateFrame += OnUpdateFrame;
    }
    
    private void OnDisable()
    {
        leapProvider.OnUpdateFrame -= OnUpdateFrame;
    }

    void OnUpdateFrame(Frame frame)
    {
        //Get a list of all the hands in the frame and loop through
        //to find the first hand that matches the Chirality
        foreach (var hand in frame.Hands)
        {
            /*if (hand.IsRight)
            {
                if (hand.PinchStrength > 0.8)
                {
                    Debug.Log("Left hand is pinching!");
                    pinch_pos = hand.GetPinchPosition();
                    Debug.Log(pinch_pos);
                    Debug.Log(rb.position);
                    float dist = Vector3.Distance(pinch_pos, rb.position);
                    if (dist < tolerance)
                    {
                        ballGrabbed = true;
                        Debug.Log("pinching is POSSIBLE!");
                    }
                }
                else
                {
                    ballGrabbed = false;
                }
                // Debug.Log("We found a <left> hand !");
            }*/
            if (hand.IsRight)
            {
                handDetected = true;
                tip_pos = hand.GetFinger(Finger.FingerType.INDEX).TipPosition;
                Debug.Log(tip_pos);
                Debug.Log("We found a <right> hand !");
            }
        }
    }
}
