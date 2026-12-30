using UnityEngine;

public class HoverController : MonoBehaviour
{
    private Character lastHoveredCharacter;
    public static HoverController instance;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        ProcessMouseInput();
    }

    private void ProcessMouseInput()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit2D hitInfo = Physics2D.Raycast(ray.origin, ray.direction);

        if (hitInfo.collider != null && hitInfo.collider.CompareTag("Character"))
        {
            Character character = hitInfo.collider.GetComponent<Character>();

            if (character != lastHoveredCharacter)
            {
                DeselectLastHovered();

                character.ShowHoverIndicator(true);
                lastHoveredCharacter = character;
            }

            if (Input.GetMouseButtonDown(0))
            {
                BattleController.Instance.SelectCharacter(character);

            }

        }
        else
        {
            DeselectLastHovered();
        }
    }

    private void DeselectLastHovered()
    {
        if (lastHoveredCharacter != null)
        {
            lastHoveredCharacter.ShowHoverIndicator(false);
            lastHoveredCharacter = null;

        }
    }

}
