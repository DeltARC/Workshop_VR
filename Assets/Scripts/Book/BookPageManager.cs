using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BookPageManager : MonoBehaviour
{
    [Header("Page Lists")]
    [SerializeField] private List<GameObject> Left = new List<GameObject>();
    [SerializeField] private List<GameObject> Right = new List<GameObject>();

    [Header("Raycast Origins")]
    [SerializeField] private Transform leftRayOrigin;
    [SerializeField] private Transform rightRayOrigin;

    [Header("Raycast Settings")]
    [SerializeField] private float rayDistance = 5f;
    [SerializeField] private LayerMask pageLayerMask = ~0;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference leftActivate;
    [SerializeField] private InputActionReference rightActivate;

    private bool isMovingPage = false;

    private void Start()
    {
        UpdatePageStates();
    }

    private void OnEnable()
    {
        if (leftActivate != null)
            leftActivate.action.performed += OnLeftActivate;

        if (rightActivate != null)
            rightActivate.action.performed += OnRightActivate;
    }

    private void OnDisable()
    {
        if (leftActivate != null)
            leftActivate.action.performed -= OnLeftActivate;

        if (rightActivate != null)
            rightActivate.action.performed -= OnRightActivate;
    }

    private void OnLeftActivate(InputAction.CallbackContext context)
    {
        TryTurnPage(leftRayOrigin);
    }

    private void OnRightActivate(InputAction.CallbackContext context)
    {
        TryTurnPage(rightRayOrigin);
    }

    private void TryTurnPage(Transform rayOrigin)
    {
        if (isMovingPage || rayOrigin == null)
            return;

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.green, 2f);

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            rayDistance,
            pageLayerMask,
            QueryTriggerInteraction.Collide))
        {
            Debug.Log("Raycast : aucun objet touché.");
            return;
        }

        Debug.Log("Raycast : objet touché = " + hit.collider.name);

        BookPage page = hit.collider.GetComponentInParent<BookPage>();

        if (page == null)
        {
            Debug.Log("L'objet touché ne possède pas de BookPage.");
            return;
        }

        Debug.Log("Page détectée : " + page.name +
                  " | IsTurnable : " + page.IsTurnable);

        if (!page.IsTurnable)
            return;

        StartCoroutine(MovePage(page));
    }

    
private IEnumerator MovePage(BookPage page)
{
    isMovingPage = true;

    GameObject pageObject = page.gameObject;

    // Lance la rotation tant que la page est encore tournable.
    page.TurnPage();
    Debug.Log("Début rotation : " + page.name);

    page.TurnPage();

    Debug.Log("IsRotating après appel : " + page.IsRotating);

    // Désactive immédiatement son interaction.
    page.IsTurnable = false;

    // Attend la fin de la rotation.
    yield return null;

    while (page.IsRotating)
        yield return null;

    // Déplace la page dans la liste opposée.
    if (Right.Contains(pageObject))
    {
        Right.Remove(pageObject);
        Left.Insert(0, pageObject);
    }
    else if (Left.Contains(pageObject))
    {
        Left.Remove(pageObject);
        Right.Insert(0, pageObject);
    }
    Debug.Log("Fin rotation : " + page.name);

    // Actualise les états des pages.
    UpdatePageStates();

    isMovingPage = false;
}

    private void UpdatePageStates()
    {
        foreach (GameObject pageObject in Left)
        {
            BookPage page = pageObject.GetComponent<BookPage>();

            if (page == null)
                continue;

            page.OnTheLeft = true;
            page.IsTurnable = false;
        }

        foreach (GameObject pageObject in Right)
        {
            BookPage page = pageObject.GetComponent<BookPage>();

            if (page == null)
                continue;

            page.OnTheLeft = false;
            page.IsTurnable = false;
        }

        if (Left.Count > 0)
        {
            BookPage page = Left[0].GetComponent<BookPage>();

            if (page != null)
                page.IsTurnable = true;
        }

        if (Right.Count > 0)
        {
            BookPage page = Right[0].GetComponent<BookPage>();

            if (page != null)
                page.IsTurnable = true;
        }
    }
}
