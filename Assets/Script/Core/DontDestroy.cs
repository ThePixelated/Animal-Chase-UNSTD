using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    //[SerializeField] private GameObject m_notDestroyedObj;

    private void Awake()
    {
        //if (m_notDestroyedObj != null)
        //{
        //    Destroy(this.gameObject);
        //}

        DontDestroyOnLoad(this.gameObject);
    }
}
