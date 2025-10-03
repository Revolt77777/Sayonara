using UnityEngine;

public class CameraOutline : MonoBehaviour
{
    public Renderer r;
    public Transform Player;
    private Material outlineMaterial;
    float viewRange = 6.80f;

    private void Start(){
        r = GetComponent<Renderer>();
        outlineMaterial = r.material;
        Player = GameObject.FindGameObjectsWithTag("Player")[0].transform;
    }

    private void Update()
    {
        outlineMaterial.SetVector("_ViewPos", Player.position);
        outlineMaterial.SetFloat("_ViewRange", viewRange);
    }
}
