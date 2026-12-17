using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PointAndShoot : MonoBehaviour
{
    private DefaultInputActions controls;
    public RectTransform crosshair;

    // Start is called before the first frame update
    private void Awake()
    {
        controls = new DefaultInputActions();
    }
    void Start()
    {
        Cursor.visible = false;
    }
    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Fire.performed += OnShoot;

    }
    private void OnDisable()
    {
        controls.Player.Disable();
        controls.Player.Fire.performed -= OnShoot;
    }
    // Update is called once per frame
    void Update()
    {
        crosshair.position = Input.mousePosition;
        
        if (Mouse.current != null && crosshair != null)
        {
            crosshair.position = Mouse.current.position.ReadValue();
        }
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        Debug.Log("Bang Bang " + crosshair.position);
    }
}
