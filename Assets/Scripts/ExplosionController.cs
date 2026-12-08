using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    void Start()
    {
        Destroy(this.gameObject, 2.4f);
    }

}
