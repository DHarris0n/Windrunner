using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UIElements;

public class ProjectileScript : MonoBehaviour
{
    private StormlightBar Stormlight;

    private void Start()
    {
        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            Stormlight = GameObject.FindGameObjectWithTag("Stormlight").GetComponent<StormlightBar>();
        }

        if (Stormlight == null)
        {
            Debug.LogError("Could not find StormlightBar");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Stormlight != null && Stormlight.stormlightBar.value > 0f)
            {
                Stormlight.TakeStormlight(100);
            }
            else
            {
                Stormlight.playerKillEnd();
            }
            

            Destroy(gameObject);
        }
    }
}
