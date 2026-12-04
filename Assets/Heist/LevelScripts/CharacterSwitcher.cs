
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSwitcher : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private GameObject strong;
    [SerializeField] private GameObject fast;
    [SerializeField] private GameObject small;
    [SerializeField] private CameraFollow cameraFollow;

    private GameObject currentCharacter;

    private void Start()
    {
        currentCharacter = small;

        strong.SetActive(false);
        fast.SetActive(false);
        small.SetActive(true);

        cameraFollow.SetTarget(currentCharacter.transform);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SwitchCharacter(strong);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SwitchCharacter(fast);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SwitchCharacter(small);
    }

    private void SwitchCharacter(GameObject nextCharacter)
    {
        if (nextCharacter == currentCharacter)
            return;

        Vector3 currentPosition = currentCharacter.transform.position;
        Quaternion currentRotation = currentCharacter.transform.rotation;

        currentCharacter.SetActive(false);

        nextCharacter.transform.position = currentPosition;
        nextCharacter.transform.rotation = currentRotation;

        nextCharacter.SetActive(true);
        cameraFollow.SetTarget(nextCharacter.transform);

        currentCharacter = nextCharacter;
    }
}
