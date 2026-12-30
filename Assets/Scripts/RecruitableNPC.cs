using UnityEngine;

public class RecruitableNPC : MonoBehaviour
{
    public GameObject characterPrefab;
    private bool hasJoined = false;
    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            TryRecruit();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    private void TryRecruit()
    {
        if (!hasJoined)
        {
            bool success = TeamManager.Instance.AddToTeam(characterPrefab);
            if (success)
            {
                hasJoined = true;
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("Team is full");
            }
        }

    }

}
